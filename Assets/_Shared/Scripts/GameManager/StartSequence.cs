using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public sealed class StartSequence : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private CanvasGroup menuGroup;
    [SerializeField] private CanvasGroup fadeOverlay;
    [SerializeField] private Light redLight;
    [SerializeField] private Transform cameraTransform;
    [SerializeField] private TMP_Text dialogueText;

    [Header("Dialogue")]
    [SerializeField] private string[] dialogueLines;
    [SerializeField] private float lineDuration = 2.5f;
    [SerializeField] private float charsPerSecond = 40f;
    [SerializeField] private float pauseBeforeDialogue = 0.5f;

    [Header("Timing")]
    [SerializeField] private float menuFadeTime = 1f;
    [SerializeField] private float blackFadeTime = 1.5f;

    [Header("Light Flicker")]
    [SerializeField] private Vector2 flickerMultiplier = new Vector2(0.1f, 1.2f);
    [SerializeField] private Vector2 flickerInterval = new Vector2(0.04f, 0.15f);

    [Header("Camera Shake")]
    [SerializeField] private float shakeStart = 0.01f;
    [SerializeField] private float shakeEnd = 0.05f;

    [Header("Scene")]
    [SerializeField] private string nextScene = "scene_forest";

    private bool playing;
    private float elapsed;
    private float totalDuration;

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

        if (dialogueText != null)
        {
            dialogueText.text = "";
        }

        totalDuration = menuFadeTime + pauseBeforeDialogue + blackFadeTime;
        if (dialogueLines != null)
        {
            totalDuration += dialogueLines.Length * lineDuration;
        }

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

        if (dialogueText != null && dialogueLines != null)
        {
            foreach (string line in dialogueLines)
            {
                yield return TypeLine(line);
                yield return new WaitForSeconds(lineDuration);
            }
            dialogueText.text = "";
        }

        if (fadeOverlay != null)
        {
            yield return Fade(fadeOverlay, 0f, 1f, blackFadeTime);
        }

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

    private IEnumerator TypeLine(string line)
    {
        float typeTime = charsPerSecond > 0f ? line.Length / charsPerSecond : 0f;
        if (typeTime <= 0f)
        {
            dialogueText.text = line;
            yield break;
        }

        for (float t = 0f; t < typeTime; t += Time.deltaTime)
        {
            int count = Mathf.Clamp(Mathf.FloorToInt(t / typeTime * line.Length), 0, line.Length);
            dialogueText.text = line.Substring(0, count);
            yield return null;
        }
        dialogueText.text = line;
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
            redLight.intensity = baseIntensity * Random.Range(flickerMultiplier.x, flickerMultiplier.y);
            yield return new WaitForSeconds(Random.Range(flickerInterval.x, flickerInterval.y));
        }
    }

    private IEnumerator ShakeCamera()
    {
        Vector3 origin = cameraTransform.localPosition;
        while (true)
        {
            float progress = totalDuration > 0f ? Mathf.Clamp01(elapsed / totalDuration) : 1f;
            float strength = Mathf.Lerp(shakeStart, shakeEnd, progress);
            cameraTransform.localPosition = origin + Random.insideUnitSphere * strength;
            yield return null;
        }
    }
}
