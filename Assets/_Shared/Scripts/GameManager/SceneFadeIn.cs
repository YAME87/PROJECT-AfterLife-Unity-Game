using System.Collections;
using UnityEngine;

// Put on a full-screen black CanvasGroup in the next scene so the cut from the
// start sequence fades in instead of popping.
[RequireComponent(typeof(CanvasGroup))]
public sealed class SceneFadeIn : MonoBehaviour
{
    [SerializeField] private float duration = 1.5f;

    private IEnumerator Start()
    {
        CanvasGroup group = GetComponent<CanvasGroup>();
        group.alpha = 1f;
        group.blocksRaycasts = false;

        // Unscaled: the arrival dialogue pauses time as soon as the scene loads.
        for (float t = 0f; t < duration; t += Time.unscaledDeltaTime)
        {
            group.alpha = 1f - t / duration;
            yield return null;
        }
        group.alpha = 0f;
    }
}
