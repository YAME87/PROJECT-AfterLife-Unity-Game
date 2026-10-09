using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

namespace Kings.UI
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(RectTransform))]
    public sealed class HudPanel : MonoBehaviour
    {
        [Serializable]
        public sealed class ChecklistItem
        {
            public string label = "PRODUCT";
            public bool completed;
        }

        [Header("HUD Data")]
        [SerializeField, Range(0f, 1f)] private float progress = 0.72f;
        [SerializeField, Range(0f, 1f)] private float toxicityProgress;
        [SerializeField, Min(0f)] private float remainingSeconds = 600f;
        [SerializeField] private bool countDown = true;
        [SerializeField] private string information = "INFORMATION";
        [SerializeField] private string informationDetail = "Find the six missing samples";
        [SerializeField] private List<ChecklistItem> checklist = new List<ChecklistItem>
        {
            new ChecklistItem { label = "PRODUCT 1", completed = true },
            new ChecklistItem { label = "PRODUCT 2" },
            new ChecklistItem { label = "PRODUCT 3" },
            new ChecklistItem { label = "PRODUCT 4" },
            new ChecklistItem { label = "PRODUCT 5" },
            new ChecklistItem { label = "PRODUCT 6" }
        };

        [Header("Palette")]
        [SerializeField] private Color textColor = new Color(0.91f, 0.98f, 1f, 1f);
        [SerializeField] private Color trackColor = new Color(0.76f, 0.96f, 0.98f, 0.9f);
        [SerializeField] private Color progressColor = new Color(0.18f, 0.93f, 0.55f, 1f);
        [SerializeField] private Color toxicityColor = new Color(0.83f, 0.25f, 0.41f, 1f);
        [SerializeField] private Color completedColor = new Color(0.18f, 0.93f, 0.55f, 1f);

        [Header("Progress Bar")]
        [SerializeField, Min(0f)] private float progressCornerRadius = 21f;

        [Header("Typography")]
        [FormerlySerializedAs("fontOverride")]
        [SerializeField] private Font sourceFont;
        [SerializeField, HideInInspector] private TMP_FontAsset fontAssetOverride;
        [SerializeField, HideInInspector] private Sprite panelSprite;

        private RectTransform progressFill;
        private Image progressGraphic;
        private RectTransform toxicityFill;
        private Image toxicityGraphic;
        private TextMeshProUGUI timerText;
        private TextMeshProUGUI informationText;
        private RectTransform checklistContent;
        private TMP_FontAsset resolvedFont;
        private bool built;

        public float Progress => progress;
        public float RemainingSeconds => remainingSeconds;
        public Font SourceFont => sourceFont;
        public TMP_FontAsset FontAssetOverride => fontAssetOverride;

        public void SetFont(Font font)
        {
            sourceFont = font;
            fontAssetOverride = null;
            ResolveFont();
            ApplyFontToExistingText();
        }

        public void SetFontAsset(TMP_FontAsset fontAsset)
        {
            fontAssetOverride = fontAsset;
            ResolveFont();
            ApplyFontToExistingText();
        }

        private void Awake()
        {
            if (!built || transform.childCount == 0)
            {
                Build();
            }
            RefreshAll();
        }

        private void OnValidate()
        {
            progressCornerRadius = Mathf.Max(0f, progressCornerRadius);
            ResolveFont();
            ApplyFontToExistingText();
            RefreshAll();
        }

        private void Update()
        {
            if (!Application.isPlaying || !countDown || remainingSeconds <= 0f)
            {
                return;
            }

            remainingSeconds = Mathf.Max(0f, remainingSeconds - Time.unscaledDeltaTime);
            RefreshTimer();
        }

        public void SetProgress(float value)
        {
            progress = Mathf.Clamp01(value);
            RefreshProgress();
        }

        public void SetToxicityProgress(float value)
        {
            toxicityProgress = Mathf.Clamp01(value);
            RefreshProgress();
        }

        public void SetRemainingSeconds(float value)
        {
            remainingSeconds = Mathf.Max(0f, value);
            RefreshTimer();
        }

        public void SetInformation(string title, string detail = "")
        {
            information = title ?? string.Empty;
            informationDetail = detail ?? string.Empty;
            RefreshInformation();
        }

        public void SetChecklistItem(int index, string label, bool completed)
        {
            if (index < 0 || index >= checklist.Count)
            {
                return;
            }

            checklist[index].label = label;
            checklist[index].completed = completed;
            RebuildChecklist();
        }

        [ContextMenu("Rebuild HUD")]
        public void Build()
        {
#if UNITY_EDITOR
            if (panelSprite == null)
            {
                panelSprite = UnityEditor.AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/UISprite.psd");
            }
#endif
            ClearChildren();
            ResolveFont();

            RectTransform root = GetOrAddRectTransform(gameObject);
            root.anchorMin = Vector2.zero;
            root.anchorMax = Vector2.one;
            root.offsetMin = Vector2.zero;
            root.offsetMax = Vector2.zero;

            BuildProgressBar();
            BuildChecklist();
            BuildTimer();
            BuildInformation();
            built = true;
            RefreshAll();
        }

        private void BuildProgressBar()
        {
            RectTransform group = CreateRect("Status", transform, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(34f, -30f), new Vector2(450f, 64f));
            RectTransform track = CreateRect("Progress Track", group, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), Vector2.zero, new Vector2(450f, 42f));
            Image trackGraphic = track.gameObject.AddComponent<Image>();
            ConfigureImage(trackGraphic, trackColor, progressCornerRadius);

            progressFill = CreateRect("Progress Fill", track, new Vector2(0f, 0f), new Vector2(progress, 1f), Vector2.zero, Vector2.zero);
            progressFill.offsetMin = Vector2.zero;
            progressFill.offsetMax = Vector2.zero;
            progressGraphic = progressFill.gameObject.AddComponent<Image>();
            ConfigureImage(progressGraphic, progressColor, progressCornerRadius);

            toxicityFill = CreateRect("Toxicity Fill", track, new Vector2(1f - toxicityProgress, 0f), Vector2.one, Vector2.zero, Vector2.zero);
            toxicityFill.offsetMin = Vector2.zero;
            toxicityFill.offsetMax = Vector2.zero;
            toxicityGraphic = toxicityFill.gameObject.AddComponent<Image>();
            ConfigureImage(toxicityGraphic, toxicityColor, progressCornerRadius);
        }

        private void BuildChecklist()
        {
            float height = 60f + checklist.Count * 44f;
            RectTransform panel = CreateRect("Checklist", transform, new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-20f, -34f), new Vector2(420f, height));

            TextMeshProUGUI heading = CreateText("Heading", panel, "OBJECTIVES", 26f, FontStyles.Bold, TextAlignmentOptions.MidlineLeft);
            SetRect(heading.rectTransform, new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0f, -52f), Vector2.zero);

            checklistContent = CreateRect("Items", panel, new Vector2(0f, 0f), new Vector2(1f, 1f), Vector2.zero, Vector2.zero);
            checklistContent.offsetMin = Vector2.zero;
            checklistContent.offsetMax = new Vector2(0f, -60f);
            RebuildChecklist();
        }

        private void RebuildChecklist()
        {
            if (checklistContent == null)
            {
                return;
            }

            ClearChildren(checklistContent);
            for (int i = 0; i < checklist.Count; i++)
            {
                ChecklistItem item = checklist[i];
                float top = -i * 44f;
                RectTransform row = CreateRect($"Item {i + 1}", checklistContent, new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0f, top), new Vector2(0f, 40f));

                RectTransform box = CreateRect("Check", row, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(12f, 0f), new Vector2(24f, 24f));
                Image boxGraphic = box.gameObject.AddComponent<Image>();
                ConfigureImage(boxGraphic, item.completed ? completedColor : new Color(textColor.r, textColor.g, textColor.b, 0.28f), 4f);

                if (item.completed)
                {
                    TextMeshProUGUI tick = CreateText("Tick", box, "✓", 18f, FontStyles.Bold, TextAlignmentOptions.Center);
                    SetRect(tick.rectTransform, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
                    CreateCheckmark(box);
                }

                TextMeshProUGUI label = CreateText("Label", row, item.label, 22f, FontStyles.Normal, TextAlignmentOptions.MidlineLeft);
                SetRect(label.rectTransform, Vector2.zero, Vector2.one, new Vector2(42f, 0f), Vector2.zero);
                label.color = item.completed ? new Color(textColor.r, textColor.g, textColor.b, 0.62f) : textColor;
            }

        }

        private void CreateCheckmark(RectTransform parent)
        {
            CreateCheckmarkStroke("Check Short", parent, new Vector2(-3.5f, -1f), new Vector2(8f, 2.5f), -45f);
            CreateCheckmarkStroke("Check Long", parent, new Vector2(3f, 1f), new Vector2(14f, 2.5f), 50f);
        }

        private void CreateCheckmarkStroke(
            string objectName,
            RectTransform parent,
            Vector2 position,
            Vector2 size,
            float angle)
        {
            RectTransform stroke = CreateRect(
                objectName,
                parent,
                new Vector2(0.5f, 0.5f),
                new Vector2(0.5f, 0.5f),
                position,
                size);
            stroke.localRotation = Quaternion.Euler(0f, 0f, angle);

            Image graphic = stroke.gameObject.AddComponent<Image>();
            graphic.color = textColor;
            graphic.raycastTarget = false;
        }

        private void BuildTimer()
        {
            RectTransform panel = CreateRect("Timer", transform, new Vector2(0f, 0f), new Vector2(0f, 0f), new Vector2(34f, 30f), new Vector2(220f, 48f));
            timerText = CreateText("Timer Text", panel, string.Empty, 24f, FontStyles.Bold, TextAlignmentOptions.MidlineLeft);
            SetRect(timerText.rectTransform, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
        }

        private void BuildInformation()
        {
            RectTransform panel = CreateRect("Information", transform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 30f), new Vector2(580f, 76f));
            informationText = CreateText("Information Text", panel, string.Empty, 24f, FontStyles.Bold, TextAlignmentOptions.Center);
            SetRect(informationText.rectTransform, Vector2.zero, Vector2.one, new Vector2(0f, 7f), new Vector2(0f, -7f));
        }

        private void RefreshAll()
        {
            RefreshProgress();
            RefreshTimer();
            RefreshInformation();
        }

        private void RefreshProgress()
        {
            if (progressFill == null || progressGraphic == null)
            {
                return;
            }

            progressFill.anchorMax = new Vector2(Mathf.Max(0.018f, progress), 1f);
            progressGraphic.color = progressColor;
            if (toxicityFill != null && toxicityGraphic != null)
            {
                toxicityFill.anchorMin = new Vector2(1f - toxicityProgress, 0f);
                toxicityGraphic.color = toxicityColor;
                toxicityGraphic.enabled = toxicityProgress > 0.001f;
            }
        }

        private void RefreshTimer()
        {
            if (timerText == null)
            {
                return;
            }

            int totalSeconds = Mathf.CeilToInt(remainingSeconds);
            int minutes = totalSeconds / 60;
            int seconds = totalSeconds % 60;
            timerText.text = $"TIME  {minutes:00}:{seconds:00}";
            timerText.color = textColor;
        }

        private void RefreshInformation()
        {
            if (informationText == null)
            {
                return;
            }

            informationText.text = string.IsNullOrWhiteSpace(informationDetail)
                ? information
                : $"{information}\n<size=17>{informationDetail}</size>";
        }

        private TextMeshProUGUI CreateText(string objectName, Transform parent, string value, float fontSize, FontStyles style, TextAlignmentOptions alignment)
        {
            RectTransform rect = CreateRect(objectName, parent, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            TextMeshProUGUI text = rect.gameObject.AddComponent<TextMeshProUGUI>();
            text.font = resolvedFont;
            text.text = value;
            text.fontSize = fontSize;
            text.fontStyle = style;
            text.alignment = alignment;
            text.color = textColor;
            text.richText = true;
            text.textWrappingMode = TextWrappingModes.NoWrap;
            text.overflowMode = TextOverflowModes.Overflow;
            text.raycastTarget = false;
            return text;
        }

        private void ResolveFont()
        {
            if (fontAssetOverride != null)
            {
                resolvedFont = fontAssetOverride;
                return;
            }

            if (sourceFont == null)
            {
                resolvedFont = TMP_Settings.defaultFontAsset;
                return;
            }

            resolvedFont = TMP_FontAsset.CreateFontAsset(sourceFont);
            Font fallback = sourceFont != null
                ? sourceFont
                : Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            resolvedFont = fallback != null ? TMP_FontAsset.CreateFontAsset(fallback) : null;
            if (resolvedFont != null)
            {
                resolvedFont.hideFlags = HideFlags.HideAndDontSave;
            }
        }

        private void ConfigureImage(Image image, Color tint, float cornerRadius)
        {
            image.sprite = panelSprite;
            image.type = panelSprite != null ? Image.Type.Sliced : Image.Type.Simple;
            image.pixelsPerUnitMultiplier = cornerRadius > 0f ? 4f / cornerRadius : 1f;
            image.color = tint;
            image.raycastTarget = false;
        }

        private void ApplyFontToExistingText()
        {
            if (resolvedFont == null)
            {
                return;
            }

            TMP_Text[] labels = GetComponentsInChildren<TMP_Text>(true);
            foreach (TMP_Text label in labels)
            {
                label.font = resolvedFont;
            }
        }

        private static RectTransform CreateRect(string objectName, Transform parent, Vector2 anchorMin, Vector2 anchorMax, Vector2 anchoredPosition, Vector2 size)
        {
            GameObject child = new GameObject(objectName, typeof(RectTransform));
            RectTransform rect = child.GetComponent<RectTransform>();
            rect.SetParent(parent, false);
            rect.anchorMin = anchorMin;
            rect.anchorMax = anchorMax;
            rect.pivot = new Vector2(
                Mathf.Approximately(anchorMin.x, 1f) ? 1f : Mathf.Approximately(anchorMin.x, 0f) ? 0f : 0.5f,
                Mathf.Approximately(anchorMin.y, 1f) ? 1f : Mathf.Approximately(anchorMin.y, 0f) ? 0f : 0.5f);
            rect.anchoredPosition = anchoredPosition;
            rect.sizeDelta = size;
            return rect;
        }

        private static void SetRect(RectTransform rect, Vector2 anchorMin, Vector2 anchorMax, Vector2 offsetMin, Vector2 offsetMax)
        {
            rect.anchorMin = anchorMin;
            rect.anchorMax = anchorMax;
            rect.offsetMin = offsetMin;
            rect.offsetMax = offsetMax;
        }

        private static RectTransform GetOrAddRectTransform(GameObject target)
        {
            RectTransform rect = target.GetComponent<RectTransform>();
            return rect != null ? rect : target.AddComponent<RectTransform>();
        }

        private void ClearChildren()
        {
            ClearChildren(transform);
        }

        private static void ClearChildren(Transform parent)
        {
            for (int i = parent.childCount - 1; i >= 0; i--)
            {
                GameObject child = parent.GetChild(i).gameObject;
                if (Application.isPlaying)
                {
                    Destroy(child);
                }
                else
                {
                    DestroyImmediate(child);
                }
            }
        }
    }
}
