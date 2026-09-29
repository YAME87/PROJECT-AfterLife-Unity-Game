using TMPro;
using UnityEngine;

namespace Kings.UI
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(RectTransform))]
    public sealed class StartMenuPanel : MonoBehaviour
    {
        [Header("Copy")]
        [SerializeField] private string welcomeText = "Welcome Aboard, James_\nMission: Project AFTERLIFE_\n© 2100 UECA_\nALL RIGHTS RESERVED_";
        [SerializeField] private string titleText = "PROJECT\nAFTERLIFE";
        [SerializeField] private string menuText = "GAMESTART\nSETTINGS\nEXIT";

        [Header("Figma Palette")]
        [SerializeField] private Color welcomeColor = new Color32(87, 255, 120, 255);
        [SerializeField] private Color titleColor = new Color32(166, 255, 184, 191);
        [SerializeField] private Color menuColor = new Color32(122, 187, 135, 255);

        [Header("Figma Typography")]
        [SerializeField, HideInInspector] private Font cascadiaMonoSource;
        [SerializeField, HideInInspector] private Font ibmPlexMonoSource;
        [SerializeField, HideInInspector] private TMP_FontAsset cascadiaMonoAsset;
        [SerializeField, HideInInspector] private TMP_FontAsset ibmPlexMonoAsset;
        [SerializeField, HideInInspector] private Material wideGlowMaterial;
        [SerializeField, HideInInspector] private Material tightGlowMaterial;

        public Font CascadiaMonoSource => cascadiaMonoSource;
        public Font IbmPlexMonoSource => ibmPlexMonoSource;
        public TMP_FontAsset CascadiaMonoAsset => cascadiaMonoAsset;
        public TMP_FontAsset IbmPlexMonoAsset => ibmPlexMonoAsset;

        private void Awake()
        {
            if (transform.childCount == 0)
            {
                Build();
            }
        }

        public void SetSourceFonts(Font titleFont, Font bodyFont)
        {
            cascadiaMonoSource = titleFont;
            ibmPlexMonoSource = bodyFont;
        }

        public void SetGeneratedAssets(
            TMP_FontAsset titleFont,
            TMP_FontAsset bodyFont,
            Material wideGlow,
            Material tightGlow)
        {
            cascadiaMonoAsset = titleFont;
            ibmPlexMonoAsset = bodyFont;
            wideGlowMaterial = wideGlow;
            tightGlowMaterial = tightGlow;
        }

        [ContextMenu("Rebuild Start Menu")]
        public void Build()
        {
            ClearChildren();

            RectTransform root = GetOrAddRectTransform(gameObject);
            root.anchorMin = Vector2.zero;
            root.anchorMax = Vector2.one;
            root.offsetMin = Vector2.zero;
            root.offsetMax = Vector2.zero;

            BuildWelcome();
            BuildTitle();
            BuildMenu();
        }

        private void BuildWelcome()
        {
            TextMeshProUGUI text = CreateText(
                "System Information",
                transform,
                welcomeText,
                ibmPlexMonoAsset,
                24f,
                welcomeColor,
                TextAlignmentOptions.TopLeft);

            SetTopLeft(text.rectTransform, new Vector2(112f, -36f), new Vector2(1100f, 170f));
            text.lineSpacing = 0f;
        }

        private void BuildTitle()
        {
            RectTransform group = CreateRect("Title", transform);
            SetTopLeft(group, new Vector2(112f, -380f), new Vector2(1000f, 310f));

            TextMeshProUGUI wideGlow = CreateText(
                "Wide Glow",
                group,
                titleText,
                cascadiaMonoAsset,
                128f,
                Color.white,
                TextAlignmentOptions.TopLeft);
            Stretch(wideGlow.rectTransform);
            if (wideGlowMaterial != null)
            {
                wideGlow.fontSharedMaterial = wideGlowMaterial;
            }

            TextMeshProUGUI tightGlow = CreateText(
                "Tight Glow",
                group,
                titleText,
                cascadiaMonoAsset,
                128f,
                Color.white,
                TextAlignmentOptions.TopLeft);
            Stretch(tightGlow.rectTransform);
            if (tightGlowMaterial != null)
            {
                tightGlow.fontSharedMaterial = tightGlowMaterial;
            }

            TextMeshProUGUI face = CreateText(
                "Title Face",
                group,
                titleText,
                cascadiaMonoAsset,
                128f,
                titleColor,
                TextAlignmentOptions.TopLeft);
            Stretch(face.rectTransform);
        }

        private void BuildMenu()
        {
            TextMeshProUGUI text = CreateText(
                "Menu Options",
                transform,
                menuText,
                ibmPlexMonoAsset,
                64f,
                menuColor,
                TextAlignmentOptions.TopLeft);

            SetTopLeft(text.rectTransform, new Vector2(112f, -720f), new Vector2(900f, 250f));
            text.lineSpacing = -4f;
        }

        private static TextMeshProUGUI CreateText(
            string objectName,
            Transform parent,
            string value,
            TMP_FontAsset font,
            float fontSize,
            Color color,
            TextAlignmentOptions alignment)
        {
            RectTransform rect = CreateRect(objectName, parent);
            TextMeshProUGUI text = rect.gameObject.AddComponent<TextMeshProUGUI>();
            text.font = font != null ? font : TMP_Settings.defaultFontAsset;
            text.text = value;
            text.fontSize = fontSize;
            text.fontStyle = FontStyles.Normal;
            text.alignment = alignment;
            text.color = color;
            text.richText = false;
            text.textWrappingMode = TextWrappingModes.NoWrap;
            text.overflowMode = TextOverflowModes.Overflow;
            text.raycastTarget = false;
            return text;
        }

        private static RectTransform CreateRect(string objectName, Transform parent)
        {
            GameObject child = new GameObject(objectName, typeof(RectTransform));
            RectTransform rect = child.GetComponent<RectTransform>();
            rect.SetParent(parent, false);
            return rect;
        }

        private static void SetTopLeft(RectTransform rect, Vector2 anchoredPosition, Vector2 size)
        {
            rect.anchorMin = new Vector2(0f, 1f);
            rect.anchorMax = new Vector2(0f, 1f);
            rect.pivot = new Vector2(0f, 1f);
            rect.anchoredPosition = anchoredPosition;
            rect.sizeDelta = size;
        }

        private static void Stretch(RectTransform rect)
        {
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
        }

        private static RectTransform GetOrAddRectTransform(GameObject target)
        {
            RectTransform rect = target.GetComponent<RectTransform>();
            return rect != null ? rect : target.AddComponent<RectTransform>();
        }

        private void ClearChildren()
        {
            for (int i = transform.childCount - 1; i >= 0; i--)
            {
                GameObject child = transform.GetChild(i).gameObject;
#if UNITY_EDITOR
                if (!Application.isPlaying)
                {
                    DestroyImmediate(child);
                    continue;
                }
#endif
                Destroy(child);
            }
        }
    }
}
