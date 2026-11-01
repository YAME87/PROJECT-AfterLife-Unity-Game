using System.Collections;
using Charles.Dialogue;
using UnityEngine;
using UnityEngine.SceneManagement;

public sealed class StartSequence : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private CanvasGroup menuGroup;
    [SerializeField] private CanvasGroup fadeOverlay;
    [SerializeField] private Light redLight;
    [SerializeField] private Light greenLight;
    [SerializeField] private Transform cameraTransform;
    [SerializeField] private DialogueSystem dialogue;

    [Header("Dialogue")]
    [SerializeField] private string dialogueId = "landing";
    [SerializeField] private float pauseBeforeDialogue = 0.5f;

    [Header("Timing")]
    [SerializeField] private float menuFadeTime = 1f;
    [SerializeField] private float blackFadeTime = 1.5f;

    [Header("Light Flicker")]
    [SerializeField] private Vector2 flickerMultiplier = new Vector2(0.1f, 1.2f);
    [SerializeField] private Vector2 flickerInterval = new Vector2(0.04f, 0.15f);

    [Header("Crash (after the last line, before the scene change)")]
    [SerializeField] private AudioClip crashSound;
    [SerializeField, Range(0f, 1f)] private float crashVolume = 1f;
    [SerializeField] private string arrivalDialogueId = "landing_arrival";

    [Header("Red/Green Alarm (starts on the crash)")]
    [SerializeField] private float alarmInterval = 0.25f;
    [SerializeField] private float alarmOffIntensity = 0.05f;

    [Header("Camera Shake")]
    [SerializeField] private float shakeStart = 0.01f;
    [SerializeField] private float shakeEnd = 0.05f;
    [SerializeField] private float crashShakeMultiplier = 4f;
    [SerializeField] private float crashShakeTime = 1.2f;

    [Header("Scene")]
    [SerializeField] private string nextScene = "scene_forest";

    [Header("Epilogue (after the ending, the next recruit wakes up here)")]
    [SerializeField] private string epilogueDialogueId = "ending_cabin";
    [SerializeField] private float epilogueHoldTime = 1f;

    private static bool epilogueQueued;

    // Called by the gameplay scene right before it cuts back to the cabin.
    public static void QueueEpilogue()
    {
        epilogueQueued = true;
    }

    private void Start()
    {
        if (!epilogueQueued)
        {
            return;
        }

        epilogueQueued = false;
        playing = true;
        StartCoroutine(Epilogue());
    }

    private IEnumerator Epilogue()
    {
        if (menuGroup != null)
        {
            menuGroup.alpha = 0f;
            menuGroup.interactable = false;
            menuGroup.blocksRaycasts = false;
        }

        if (fadeOverlay != null)
        {
            fadeOverlay.alpha = 1f;
            yield return new WaitForSeconds(epilogueHoldTime);
            yield return Fade(fadeOverlay, 1f, 0f, blackFadeTime);
        }

        yield return new WaitForSeconds(pauseBeforeDialogue);

        if (dialogue != null)
        {
            dialogueDone = false;
            dialogue.completed.AddListener(OnDialogueEnded);
            dialogue.cancelled.AddListener(OnDialogueEnded);

            if (dialogue.Play(epilogueDialogueId))
            {
                yield return new WaitUntil(() => dialogueDone);
            }
            else
            {
                Debug.LogWarning("Could not play dialogue: " + epilogueDialogueId, this);
            }

            dialogue.completed.RemoveListener(OnDialogueEnded);
            dialogue.cancelled.RemoveListener(OnDialogueEnded);
        }

        if (fadeOverlay != null)
        {
            yield return Fade(fadeOverlay, 0f, 1f, blackFadeTime);
        }
        yield return new WaitForSeconds(epilogueHoldTime);

        // Reload the cabin as the normal main menu.
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    private bool playing;
    private float elapsed;
    private float totalDuration;
    private float crashUntil;
    private bool dialogueDone;
    private bool alarmActive;

    // Hook this up to the GAMESTART button's OnClick.
    public void Play()
    {
        if (playing)
        {
            return;
        }

        if (!Application.CanStreamedLevelBeLoaded(nextScene))
        {
            Debug.LogWarning("Scene is not in the Scene List: " + nextScene, this);
            return;
        }

        GameManager.ClearSavedProgress();
        Time.timeScale = 1f;
        playing = true;
        StartCoroutine(Run());
    }

    private IEnumerator Run()
    {
        if (menuGroup != null)
        {
            menuGroup.interactable = false;
            menuGroup.blocksRaycasts = false;
        }

        // Dialogue length is player-paced, so the shake ramps over a fixed estimate.
        totalDuration = menuFadeTime + pauseBeforeDialogue + 20f + blackFadeTime;

        StartCoroutine(Timer());
        if (redLight != null)
        {
            StartCoroutine(FlickerLight());
        }
        if (cameraTransform != null)
        {
            StartCoroutine(ShakeCamera());
        }

        if (menuGroup != null)
        {
            yield return Fade(menuGroup, menuGroup.alpha, 0f, menuFadeTime);
        }

        yield return new WaitForSeconds(pauseBeforeDialogue);

        if (dialogue != null)
        {
            dialogue.completed.AddListener(OnDialogueEnded);
            dialogue.cancelled.AddListener(OnDialogueEnded);

            if (dialogue.Play(dialogueId))
            {
                yield return new WaitUntil(() => dialogueDone);
            }
            else
            {
                Debug.LogWarning("Could not play dialogue: " + dialogueId, this);
            }

            dialogue.completed.RemoveListener(OnDialogueEnded);
            dialogue.cancelled.RemoveListener(OnDialogueEnded);
        }

        // Touchdown: bang, hard shake and alarm lights, then cut to the surface.
        Crash();
        yield return new WaitForSeconds(crashShakeTime);

        if (fadeOverlay != null)
        {
            yield return Fade(fadeOverlay, 0f, 1f, blackFadeTime);
        }

        // The gameplay scene picks the conversation back up from here.
        GameFlowController.QueueStartDialogue(arrivalDialogueId);
        SceneManager.LoadScene(nextScene);
    }

    private IEnumerator Timer()
    {
        while (true)
        {
            elapsed += Time.deltaTime;
            yield return null;
        }
    }

    private void OnDialogueEnded(string id)
    {
        dialogueDone = true;
    }

    private void Crash()
    {
        crashUntil = Time.time + crashShakeTime;
        if (!alarmActive && redLight != null && greenLight != null)
        {
            alarmActive = true;
            StartCoroutine(AlarmLights());
        }

        if (crashSound != null)
        {
            // Own object so the bang is not cut off by the scene change.
            GameObject go = new GameObject("CrashSound");
            DontDestroyOnLoad(go);
            AudioSource source = go.AddComponent<AudioSource>();
            source.spatialBlend = 0f;
            source.PlayOneShot(crashSound, crashVolume);
            Destroy(go, crashSound.length + 0.1f);
        }
    }

    private static IEnumerator Fade(CanvasGroup group, float from, float to, float time)
    {
        if (time <= 0f)
        {
            group.alpha = to;
            yield break;
        }

        for (float t = 0f; t < time; t += Time.deltaTime)
        {
            group.alpha = Mathf.Lerp(from, to, t / time);
            yield return null;
        }
        group.alpha = to;
    }

    private IEnumerator FlickerLight()
    {
        float baseIntensity = redLight.intensity;
        while (true)
        {
            if (!alarmActive)
            {
                redLight.intensity = baseIntensity * Random.Range(flickerMultiplier.x, flickerMultiplier.y);
            }
            yield return new WaitForSeconds(Random.Range(flickerInterval.x, flickerInterval.y));
        }
    }

    private IEnumerator AlarmLights()
    {
        float redOn = redLight.intensity;
        float greenOn = greenLight.intensity;
        bool redTurn = true;
        while (true)
        {
            redLight.intensity = redTurn ? redOn : alarmOffIntensity;
            greenLight.intensity = redTurn ? alarmOffIntensity : greenOn;
            redTurn = !redTurn;
            yield return new WaitForSeconds(alarmInterval);
        }
    }

    private IEnumerator ShakeCamera()
    {
        Vector3 origin = cameraTransform.localPosition;
        while (true)
        {
            float progress = totalDuration > 0f ? Mathf.Clamp01(elapsed / totalDuration) : 1f;
            float strength = Mathf.Lerp(shakeStart, shakeEnd, progress);
            if (Time.time < crashUntil)
            {
                strength *= crashShakeMultiplier;
            }
            cameraTransform.localPosition = origin + Random.insideUnitSphere * strength;
            yield return null;
        }
    }
}
