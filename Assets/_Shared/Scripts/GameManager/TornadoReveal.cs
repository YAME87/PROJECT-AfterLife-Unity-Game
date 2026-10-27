using System.Collections;
using Afterlife.Player;
using Charles.Dialogue;
using UnityEngine;
using UnityEngine.SceneManagement;

// Keeps the tornado and Environmental Data hidden until every other sample is in
// hand. Then the "tornado" dialogue plays and, on its cue, the tornado grows, the
// data is swept up out of the ground pulsing blue, the view turns to face it and
// the player is slowed. Adds itself to scene_desert at load, so no scene wiring
// is needed.
public sealed class TornadoReveal : MonoBehaviour
{
    private const string DialogueId = "tornado";
    private const string RevealCue = "tornado.scanner_crackle";
    private const string TornadoShaderName = "Custom/Tornado";

    // The shader divides by _Height, so it can't be exactly zero.
    private const float MinimumHeight = 0.001f;

    [Header("Reveal")]
    [Tooltip("Tornado material float for the mesh height; grown from nearly zero to its material value.")]
    [SerializeField] private string heightProperty = "_Height";
    [SerializeField, Min(0.1f)] private float growDuration = 4f;
    [SerializeField, Min(0.1f)] private float riseDuration = 5f;
    [Tooltip("How far below its placed position Environmental Data starts.")]
    [SerializeField, Min(0f)] private float riseDepth = 20f;

    [Header("Camera")]
    [SerializeField, Min(0.1f)] private float turnDuration = 1.5f;
    [Tooltip("Height above the tornado's base that the view turns to.")]
    [SerializeField] private float lookHeight = 8f;

    [Header("Player Slow")]
    [SerializeField, Range(0.1f, 1f)] private float slowMultiplier = 0.55f;
    [SerializeField, Min(0.1f)] private float slowRampTime = 3f;

    [Header("Blue Glow")]
    [SerializeField] private Color glowColour = new Color(0.25f, 0.55f, 1f, 1f);
    [SerializeField, Min(0f)] private float glowIntensity = 6f;
    [SerializeField, Min(0f)] private float glowRange = 14f;
    [SerializeField, Min(0.1f)] private float glowPulseSpeed = 3f;

    private GameManager gameManager;
    private DialogueSystem dialogue;
    private GameObject tornado;
    private Renderer[] tornadoRenderers;
    private MaterialPropertyBlock heightBlock;
    private float fullHeight;
    private ResourceCollectible data;
    private Transform dataRoot;
    private Vector3 dataTarget;
    private Light glow;
    private readonly System.Collections.Generic.List<Material> glowMaterials =
        new System.Collections.Generic.List<Material>();
    private float glowAmount;
    private bool awaitingCue;
    private bool revealRequested;
    private bool revealStarted;
    private bool slowStarted;

    private static bool hooked;

    // AfterSceneLoad only runs once at startup, so later scene loads (forest cave to
    // desert) are caught through sceneLoaded.
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Hook()
    {
        if (!hooked)
        {
            hooked = true;
            SceneManager.sceneLoaded += (scene, mode) => AttachToDesert(scene);
        }

        AttachToDesert(SceneManager.GetActiveScene());
    }

    private static void AttachToDesert(Scene scene)
    {
        if (scene.name == "scene_desert" && FindFirstObjectByType<TornadoReveal>() == null)
            new GameObject("Tornado Reveal", typeof(TornadoReveal));
    }

    // More than one object is named "Tornado" (GameAudio has an audio source with that
    // name), so find the one actually drawn with the tornado shader instead.
    private static GameObject FindTornado()
    {
        foreach (Renderer renderer in FindObjectsByType<Renderer>(
                     FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            foreach (Material material in renderer.sharedMaterials)
            {
                if (material == null || material.shader == null ||
                    material.shader.name != TornadoShaderName)
                    continue;

                Transform top = renderer.transform;
                for (Transform node = renderer.transform; node != null; node = node.parent)
                {
                    if (node.name == "Tornado")
                        top = node;
                }

                return top.gameObject;
            }
        }

        return null;
    }

    private void Start()
    {
        gameManager = GameManager.Instance;
        tornado = FindTornado();
        foreach (ResourceCollectible collectible in FindObjectsByType<ResourceCollectible>(
                     FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            if (collectible.RequiredResource == GameManager.RequiredResource.EnvironmentalData)
            {
                data = collectible;
                break;
            }
        }

        if (gameManager == null || tornado == null || data == null)
        {
            Debug.LogWarning("Tornado reveal needs a GameManager, a 'Tornado' object and an " +
                             "Environmental Data collectible.", this);
            enabled = false;
            return;
        }

        // The collectible may sit on a child of the prefab root; move the whole model.
        dataRoot = data.transform;
        GameObject namedRoot = GameObject.Find("Environmental Data");
        if (namedRoot != null && data.transform.IsChildOf(namedRoot.transform))
            dataRoot = namedRoot.transform;

        // The tornado keeps its scale; the shader's mesh height is what grows.
        tornadoRenderers = tornado.GetComponentsInChildren<Renderer>(true);
        heightBlock = new MaterialPropertyBlock();
        foreach (Renderer renderer in tornadoRenderers)
        {
            foreach (Material material in renderer.sharedMaterials)
            {
                if (material != null && material.HasProperty(heightProperty))
                {
                    fullHeight = material.GetFloat(heightProperty);
                    break;
                }
            }

            if (fullHeight > 0f)
                break;
        }

        if (fullHeight <= 0f)
            Debug.LogWarning("The tornado material has no '" + heightProperty +
                             "' float, so it will appear without growing. Renderers found: " +
                             tornadoRenderers.Length, this);

        dataTarget = dataRoot.position;

        // The reveal replaces the walk-up dialogue zone under the tornado.
        foreach (DialogueTrigger zone in tornado.GetComponentsInChildren<DialogueTrigger>(true))
            zone.enabled = false;

        if (gameManager.AllSamplesReady)
        {
            Debug.Log("Tornado shown from the start: every sample was already collected.", this);
            revealRequested = true;
            ShowRevealed();
            return;
        }

        tornado.SetActive(false);
        dataRoot.gameObject.SetActive(false);

        gameManager.AllSamplesCollected += OnAllSamplesCollected;
        dialogue = FindFirstObjectByType<DialogueSystem>();
        if (dialogue != null)
        {
            dialogue.cueRequested.AddListener(OnDialogueCue);
            dialogue.completed.AddListener(OnDialogueEnded);
            dialogue.cancelled.AddListener(OnDialogueEnded);
        }
    }

    private void Update()
    {
        if (!revealStarted)
            KeepHiddenUntilReveal();

        if (glow == null)
            return;

        if (data.IsCollected)
        {
            Destroy(glow.gameObject);
            glow = null;
            return;
        }

        // Unscaled time so it keeps pulsing under the frozen dialogue.
        float pulse = 0.65f + 0.35f * Mathf.Sin(Time.unscaledTime * glowPulseSpeed);
        SetGlow(glowAmount, pulse);
    }

    // Until the reveal, nothing else is allowed to leave the tornado or the data showing.
    private void KeepHiddenUntilReveal()
    {
        // GameManager may restore saved progress after this script's Start, with no event.
        if (!revealRequested && gameManager.AllSamplesReady)
        {
            Debug.Log("Tornado shown: every sample was already collected.", this);
            revealRequested = true;
            ShowRevealed();
            return;
        }

        if (tornado.activeSelf || dataRoot.gameObject.activeSelf)
        {
            Debug.LogWarning("The tornado or Environmental Data was switched on before the " +
                             "reveal; hiding it again.", this);
            tornado.SetActive(false);
            dataRoot.gameObject.SetActive(false);
        }
    }

    private void OnAllSamplesCollected()
    {
        revealRequested = true;
        StartCoroutine(PlayRevealDialogue());
    }

    private IEnumerator PlayRevealDialogue()
    {
        // Let the scan that completed the set finish before taking over the screen.
        yield return null;

        // Wait out any other conversation or pause before taking the screen over.
        while (gameManager.currentState != GameManager.GameState.Playing)
        {
            if (gameManager.currentState == GameManager.GameState.Failed ||
                gameManager.currentState == GameManager.GameState.Ending ||
                gameManager.currentState == GameManager.GameState.MissionComplete)
                yield break;
            yield return null;
        }

        // The cue fires from inside Play, so be ready for it before calling.
        awaitingCue = true;
        GameFlowController flow = GameFlowController.Instance;
        if (flow == null || !flow.PlayDialogue(DialogueId))
        {
            awaitingCue = false;
            StartReveal();
            StartCoroutine(SlowPlayer());
        }
    }

    private void OnDialogueCue(string cue)
    {
        if (awaitingCue && cue == RevealCue)
        {
            awaitingCue = false;
            StartReveal();
        }
    }

    private void OnDialogueEnded(string id)
    {
        if (id != DialogueId)
            return;

        // Covers a dialogue that ended before its cue fired.
        awaitingCue = false;
        StartReveal();
        StartCoroutine(SlowPlayer());
    }

    private void StartReveal()
    {
        if (revealStarted)
            return;
        revealStarted = true;

        // Covers the case where the dialogue could not play and the state never changed.
        ScanViewToggle scanView = FindFirstObjectByType<ScanViewToggle>();
        if (scanView != null)
            scanView.SetScanView(false);

        StartCoroutine(RevealSequence());
        StartCoroutine(TurnToTornado());
    }

    // Everything here runs on unscaled time: the dialogue holds Time.timeScale at 0.
    private IEnumerator RevealSequence()
    {
        Vector3 hiddenPosition = dataTarget + Vector3.down * riseDepth;
        SetTornadoHeight(MinimumHeight);
        tornado.SetActive(true);
        dataRoot.position = hiddenPosition;
        dataRoot.gameObject.SetActive(true);
        CreateGlow();

        float duration = Mathf.Max(growDuration, riseDuration);
        for (float elapsed = 0f; elapsed < duration; elapsed += Time.unscaledDeltaTime)
        {
            float growTime = Mathf.Clamp01(elapsed / growDuration);
            float grow = growTime * growTime; // ease in
            float rise = Mathf.SmoothStep(0f, 1f, elapsed / riseDuration);
            SetTornadoHeight(Mathf.Lerp(MinimumHeight, fullHeight, grow));
            dataRoot.position = Vector3.Lerp(hiddenPosition, dataTarget, rise);
            glowAmount = rise;
            yield return null;
        }

        SetTornadoHeight(fullHeight);
        dataRoot.position = dataTarget;
        glowAmount = 1f;
    }

    private void SetTornadoHeight(float height)
    {
        if (fullHeight <= 0f)
            return;

        foreach (Renderer renderer in tornadoRenderers)
        {
            renderer.GetPropertyBlock(heightBlock);
            heightBlock.SetFloat(heightProperty, height);
            renderer.SetPropertyBlock(heightBlock);
        }
    }

    private IEnumerator TurnToTornado()
    {
        FirstPersonLook look = FindFirstObjectByType<FirstPersonLook>();
        Camera view = Camera.main;
        if (look == null || view == null)
            yield break;

        Vector3 focus = tornado.transform.position + Vector3.up * lookHeight;
        Vector3 direction = focus - view.transform.position;
        float targetYaw = Mathf.Atan2(direction.x, direction.z) * Mathf.Rad2Deg;
        float flat = new Vector2(direction.x, direction.z).magnitude;
        float targetPitch = -Mathf.Atan2(direction.y, flat) * Mathf.Rad2Deg;
        float startYaw = look.Yaw;
        float startPitch = look.Pitch;

        for (float elapsed = 0f; elapsed < turnDuration; elapsed += Time.unscaledDeltaTime)
        {
            float t = Mathf.SmoothStep(0f, 1f, elapsed / turnDuration);
            look.SetLookAngles(Mathf.LerpAngle(startYaw, targetYaw, t),
                Mathf.Lerp(startPitch, targetPitch, t));
            yield return null;
        }

        look.SetLookAngles(targetYaw, targetPitch);
    }

    // Slows the player once the dialogue ends and keeps them slow until the scene
    // reloads (the mission ends at the tornado, and a retry restores normal speed).
    private IEnumerator SlowPlayer()
    {
        if (slowStarted)
            yield break;
        slowStarted = true;

        FirstPersonMovement movement = FindFirstObjectByType<FirstPersonMovement>();
        if (movement == null)
            yield break;

        float walk = movement.WalkSpeed;
        float run = movement.RunSpeed;
        for (float elapsed = 0f; elapsed < slowRampTime; elapsed += Time.deltaTime)
        {
            ApplySlow(movement, walk, run, Mathf.Lerp(1f, slowMultiplier, elapsed / slowRampTime));
            yield return null;
        }

        ApplySlow(movement, walk, run, slowMultiplier);
    }

    // Walk goes down first so the run speed is never clamped above the new walk speed.
    private static void ApplySlow(FirstPersonMovement movement, float walk, float run, float multiplier)
    {
        movement.SetWalkSpeed(walk * multiplier);
        movement.SetRunSpeed(run * multiplier);
    }

    // Used when the scene starts with every sample already collected.
    private void ShowRevealed()
    {
        tornado.SetActive(true);
        dataRoot.gameObject.SetActive(true);
        revealStarted = true;
        slowStarted = true;
        CreateGlow();
        glowAmount = 1f;
    }

    private void CreateGlow()
    {
        if (glow != null)
            return;

        GameObject lightObject = new GameObject("Environmental Data Glow");
        lightObject.transform.SetParent(dataRoot, false);
        glow = lightObject.AddComponent<Light>();
        glow.type = LightType.Point;
        glow.color = glowColour;
        glow.range = glowRange;
        glow.shadows = LightShadows.None;
        glow.intensity = 0f;

        // Reading renderer.materials makes per-object copies, so do it once.
        foreach (Renderer renderer in dataRoot.GetComponentsInChildren<Renderer>(true))
        {
            foreach (Material material in renderer.materials)
            {
                if (material != null && material.HasProperty("_EmissionColor"))
                {
                    material.EnableKeyword("_EMISSION");
                    glowMaterials.Add(material);
                }
            }
        }
    }

    private void SetGlow(float amount, float pulse)
    {
        glow.intensity = glowIntensity * amount * pulse;
        Color emission = glowColour * (2f * amount * pulse);
        foreach (Material material in glowMaterials)
        {
            if (material != null)
                material.SetColor("_EmissionColor", emission);
        }
    }

    private void OnDestroy()
    {
        if (gameManager != null)
            gameManager.AllSamplesCollected -= OnAllSamplesCollected;
        if (dialogue != null)
        {
            dialogue.cueRequested.RemoveListener(OnDialogueCue);
            dialogue.completed.RemoveListener(OnDialogueEnded);
            dialogue.cancelled.RemoveListener(OnDialogueEnded);
        }
    }
}
