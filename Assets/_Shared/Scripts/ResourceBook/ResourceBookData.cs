using System;
using UnityEngine;


[CreateAssetMenu(fileName = "ResourceBookData", menuName = "Kings/Resource Book Data")]
public sealed class ResourceBookData : ScriptableObject
{
    public const string ResourcePath = "ResourceBookData";

    [Serializable]
    public sealed class Entry
    {
        public GameManager.RequiredResource resource;
        public string title;
        [TextArea(2, 6)] public string description;
        [Tooltip("Square (1:1) picture. Leave empty to show the placeholder.")]
        public Sprite picture;
    }

    [Header("Frame")]
    [Tooltip("Background frame. Leave empty to use a plain dark panel.")]
    public Sprite frameSprite;
    public Vector2 panelSize = new Vector2(1760f, 990f);
    [Tooltip("Space between the frame edge and the entries (x = sides, y = top/bottom).")]
    public Vector2 contentPadding = new Vector2(130f, 110f);

    [Header("Animation")]
    [Tooltip("Seconds to fade in and out when the key is pressed / released.")]
    [Min(0.01f)] public float fadeDuration = 0.15f;

    [Header("Entries (shown in 2 columns x 3 rows)")]
    public Entry[] entries = new Entry[0];
}
