using System.Collections;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(BoxCollider))]
public class ForestToDesert : MonoBehaviour
{
    [SerializeField, Min(0f)] private float fadeDuration = 0.8f;
    [SerializeField] private AudioSource forestMusic;
    private bool loading;

    private void Reset()
    {
        GetComponent<BoxCollider>().isTrigger = true;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (loading || other.GetComponentInParent<PlayerOxygenConsumption>() == null)
            return;

        GameManager manager = GameManager.Instance;
        if (manager == null || manager.currentState != GameManager.GameState.Playing)
            return;

        loading = true;
        StartCoroutine(FadeAndLoad(manager));
    }

    private IEnumerator FadeAndLoad(GameManager manager)
    {
        if (forestMusic == null)
        {
            GameObject musicObject = GameObject.Find("Music");
            if (musicObject != null) forestMusic = musicObject.GetComponent<AudioSource>();
        }

        GameObject canvasObject = new GameObject("Cave Transition Fade", typeof(RectTransform),
            typeof(Canvas), typeof(CanvasGroup));
        Canvas canvas = canvasObject.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 500;
        CanvasGroup group = canvasObject.GetComponent<CanvasGroup>();
        group.alpha = 0f;
        group.blocksRaycasts = true;

        GameObject imageObject = new GameObject("Black Overlay", typeof(RectTransform),
            typeof(CanvasRenderer), typeof(Image));
        RectTransform rect = imageObject.GetComponent<RectTransform>();
        rect.SetParent(canvasObject.transform, false);
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
        Image image = imageObject.GetComponent<Image>();
        image.color = Color.black;
        image.raycastTarget = true;

        float startingVolume = forestMusic != null ? forestMusic.volume : 0f;
        if (fadeDuration > 0f)
        {
            for (float elapsed = 0f; elapsed < fadeDuration; elapsed += Time.unscaledDeltaTime)
            {
                float progress = Mathf.Clamp01(elapsed / fadeDuration);
                group.alpha = progress;
                if (forestMusic != null) forestMusic.volume = startingVolume * (1f - progress);
                yield return null;
            }
        }

        group.alpha = 1f;
        if (forestMusic != null) forestMusic.volume = 0f;
        if (manager.currentState != GameManager.GameState.Playing)
        {
            if (forestMusic != null) forestMusic.volume = startingVolume;
            Destroy(canvasObject);
            loading = false;
            yield break;
        }
        manager.LoadLevel("scene_desert");
    }
}
