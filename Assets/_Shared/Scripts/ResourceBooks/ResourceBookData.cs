using System;
using UnityEngine;


[CreateAssetMenu(fileName = "ResourceBookData", menuName = "Kings/Resource Book Data")]
public sealed class ResourceBookData : ScriptableObject
{
    [Serializable]
    public sealed class Entry
    {
        public GameManager.RequiredResource resource;
        public string title;
        [TextArea(2, 6)] public string description;
        [Tooltip("Square (1:1) picture. Leave empty to show the placeholder.")]
        public Sprite picture;
    }

    [Header("Animation")]
    [Tooltip("Seconds to fade in and out when the key is pressed / released.")]
    [Min(0.01f)] public float fadeDuration = 0.15f;

    [Header("Entries (filled into the matching cells of the ResourceBook UI)")]
    public Entry[] entries = new Entry[0];
}
