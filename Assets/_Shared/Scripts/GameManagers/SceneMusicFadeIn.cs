using System.Collections;
using UnityEngine;

// Starts scene music quietly and restores the volume chosen in Settings.
[RequireComponent(typeof(AudioSource))]
public sealed class SceneMusicFadeIn : MonoBehaviour
{
    [SerializeField, Min(0f)] private float duration = 1.5f;

    private IEnumerator Start()
    {
        AudioSource music = GetComponent<AudioSource>();
        float targetVolume = music.volume;
        music.volume = 0f;
        music.Play();

        if (duration > 0f)
        {
            for (float elapsed = 0f; elapsed < duration; elapsed += Time.unscaledDeltaTime)
            {
                music.volume = Mathf.Lerp(0f, targetVolume, Mathf.Clamp01(elapsed / duration));
                yield return null;
            }
        }

        music.volume = targetVolume;
    }
}
