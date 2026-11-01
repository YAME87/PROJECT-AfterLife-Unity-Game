using Afterlife.Player;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

// One-click generator for the Configure screen prefab. It only lays out ordinary
// Unity UI and fills in GameSettingsController's references; after it runs the
// prefab is plain UI that can be restyled by hand.
public static class SettingsMenuBuilder
{
    private const string PrefabPath = "Assets/_Shared/Prefabs/UIs/SettingsMenu.prefab";
    private const string FontGuid = "6ccb99c7bdd5b412da840071d21c0a68"; // Cascadia Mono SDF

    private static readonly Color Bright = new Color32(87, 255, 120, 255);
    private static readonly Color Dim = new Color32(122, 187, 135, 255);
    private static readonly Color Hi = new Color32(166, 255, 184, 255);
    private static readonly Color Press = new Color32(51, 153, 71, 255);
    private static readonly Color Backdrop = new Color(0.0196f, 0.0431f, 0.0353f, 0.96f);
    private static readonly Color Track = new Color32(26, 51, 34, 255);

    private static TMP_FontAsset font;

    private static readonly (PlayerInputAction action, string label)[] KeyRows =
    {
        (PlayerInputAction.MoveForward, "FORWARD"),
        (PlayerInputAction.MoveBackward, "BACK"),
        (PlayerInputAction.MoveLeft, "LEFT"),
        (PlayerInputAction.MoveRight, "RIGHT"),
        (PlayerInputAction.Jump, "JUMP"),
        (PlayerInputAction.Run, "RUN"),
        (PlayerInputAction.ScanView, "SCAN MODE"),
        (PlayerInputAction.ResourceBook, "RESOURCE BOOK"),
    };

    [MenuItem("Tools/Kings/Build Settings Menu Prefab")]
    public static void Build()
    {
        if (AssetDatabase.LoadAssetAtPath<GameObject>(PrefabPath) != null &&
            !EditorUtility.DisplayDialog("Settings Menu",
                "SettingsMenu.prefab already exists. Overwrite it?", "Overwrite", "Cancel"))
            return;

        font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(AssetDatabase.GUIDToAssetPath(FontGuid));
        if (font == null)
        {
            Debug.LogError("Cascadia Mono SDF font asset was not found.");
            return;
        }

        var canvasRt = NewRect("SettingsMenu", null);
        var canvas = canvasRt.gameObject.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 250; // above the main menu (100), HUD and dialogue (150), fades (200)
        var scaler = canvasRt.gameObject.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.matchWidthOrHeight = 0.5f;
        canvasRt.gameObject.AddComponent<GraphicRaycaster>();

        var controller = NewRect("SettingsController", canvasRt).gameObject
            .AddComponent<GameSettingsController>();

        var root = NewRect("SettingsRoot", canvasRt);
        Stretch(root);
        AddImage(root, Backdrop, true);

        var title = AddText(root, "Title",
            "<size=30><color=#7ABB87>SYSTEM SETTINGS</color></size>\nCONFIGURE",
            76, Bright, TextAlignmentOptions.Center);
        title.characterSpacing = 8;
        title.raycastTarget = false;
        PlaceCentered(title.rectTransform, new Vector2(0, 430), new Vector2(1600, 200));

        var content = NewRect("Content", root);
        PlaceCentered(content, new Vector2(0, 10), new Vector2(1700, 620));
        var columns = content.gameObject.AddComponent<HorizontalLayoutGroup>();
        columns.spacing = 120;
        columns.childAlignment = TextAnchor.UpperCenter;
        columns.childControlWidth = columns.childControlHeight = true;
        columns.childForceExpandWidth = columns.childForceExpandHeight = false;

        var left = AddColumn(content, "Left Column", 900);
        var right = AddColumn(content, "Right Column", 680);

        var so = new SerializedObject(controller);
        so.FindProperty("root").objectReferenceValue = root.gameObject;

        AddHeader(left, "AUDIO");
        AddSliderRow(so, left, "masterVolume", "MASTER VOLUME");
        AddSliderRow(so, left, "musicVolume", "MUSIC");
        AddSliderRow(so, left, "effectsVolume", "EFFECTS");
        AddSliderRow(so, left, "dialogueVolume", "DIALOGUE");
        AddHeader(left, "PLAYER");
        AddSliderRow(so, left, "fieldOfView", "FIELD OF VIEW");
        AddSliderRow(so, left, "mouseSensitivity", "MOUSE SENSITIVITY");

        AddHeader(right, "CONTROLS");
        var keys = so.FindProperty("keys");
        keys.arraySize = KeyRows.Length;
        for (int i = 0; i < KeyRows.Length; i++)
        {
            var row = AddRow(right, KeyRows[i].label + " Row", 52);
            AddText(row, "Label", KeyRows[i].label, 30, Dim,
                TextAlignmentOptions.MidlineLeft, 320, 44);
            var button = AddButton(row, "Key Button", "KEY", 32, Bright, 280, 44,
                false, new Color(Track.r, Track.g, Track.b, 0.8f), out var keyLabel);

            var element = keys.GetArrayElementAtIndex(i);
            element.FindPropertyRelative("action").intValue = (int)KeyRows[i].action;
            element.FindPropertyRelative("button").objectReferenceValue = button;
            element.FindPropertyRelative("label").objectReferenceValue = keyLabel;
        }

        var buttons = NewRect("Buttons", root);
        PlaceCentered(buttons, new Vector2(0, -440), new Vector2(1200, 80));
        var buttonRow = buttons.gameObject.AddComponent<HorizontalLayoutGroup>();
        buttonRow.spacing = 80;
        buttonRow.childAlignment = TextAnchor.MiddleCenter;
        buttonRow.childControlWidth = buttonRow.childControlHeight = true;
        buttonRow.childForceExpandWidth = buttonRow.childForceExpandHeight = false;

        so.FindProperty("applyButton").objectReferenceValue =
            AddButton(buttons, "Apply Button", "APPLY", 44, Bright, 300, 70, true, Color.clear, out _);
        so.FindProperty("resetButton").objectReferenceValue =
            AddButton(buttons, "Reset Button", "RESET", 44, Dim, 300, 70, true, Color.clear, out _);
        so.FindProperty("cancelButton").objectReferenceValue =
            AddButton(buttons, "Cancel Button", "CANCEL", 44, Dim, 300, 70, true, Color.clear, out _);

        so.ApplyModifiedPropertiesWithoutUndo();

        var prefab = PrefabUtility.SaveAsPrefabAsset(canvasRt.gameObject, PrefabPath);
        Object.DestroyImmediate(canvasRt.gameObject);
        Selection.activeObject = prefab;
        EditorGUIUtility.PingObject(prefab);
        Debug.Log("Built " + PrefabPath);
    }

    private static void AddSliderRow(SerializedObject so, Transform parent, string field, string label)
    {
        var row = AddRow(parent, label + " Row", 52);
        AddText(row, "Label", label, 30, Dim, TextAlignmentOptions.MidlineLeft, 320, 44);
        var slider = AddSlider(row, "Slider", 380);
        var value = AddText(row, "Value", "0", 30, Bright, TextAlignmentOptions.MidlineRight, 130, 44);

        so.FindProperty(field + ".slider").objectReferenceValue = slider;
        so.FindProperty(field + ".valueLabel").objectReferenceValue = value;
    }

    private static RectTransform NewRect(string name, Transform parent)
    {
        var go = new GameObject(name, typeof(RectTransform)) { layer = 5 };
        var rt = (RectTransform)go.transform;
        rt.SetParent(parent, false);
        return rt;
    }

    private static void Stretch(RectTransform rt)
    {
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = rt.offsetMax = Vector2.zero;
    }

    private static void PlaceCentered(RectTransform rt, Vector2 position, Vector2 size)
    {
        rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = position;
        rt.sizeDelta = size;
    }

    private static Image AddImage(RectTransform rt, Color color, bool raycast)
    {
        var image = rt.gameObject.AddComponent<Image>();
        image.color = color;
        image.raycastTarget = raycast;
        return image;
    }

    private static void SetPreferred(GameObject go, float width, float height)
    {
        var element = go.GetComponent<LayoutElement>();
        if (element == null) element = go.AddComponent<LayoutElement>();
        element.preferredWidth = width;
        element.preferredHeight = height;
    }

    private static TextMeshProUGUI AddText(Transform parent, string name, string text, float size,
        Color color, TextAlignmentOptions alignment, float width = -1, float height = -1)
    {
        var rt = NewRect(name, parent);
        var tmp = rt.gameObject.AddComponent<TextMeshProUGUI>();
        tmp.font = font;
        tmp.text = text;
        tmp.fontSize = size;
        tmp.color = color;
        tmp.characterSpacing = 4;
        tmp.alignment = alignment;
        tmp.raycastTarget = false;
        if (width > 0 || height > 0) SetPreferred(rt.gameObject, width, height);
        return tmp;
    }

    private static RectTransform AddColumn(Transform parent, string name, float width)
    {
        var rt = NewRect(name, parent);
        var column = rt.gameObject.AddComponent<VerticalLayoutGroup>();
        column.spacing = 14;
        column.childAlignment = TextAnchor.UpperLeft;
        column.childControlWidth = column.childControlHeight = true;
        column.childForceExpandWidth = true;
        column.childForceExpandHeight = false;
        SetPreferred(rt.gameObject, width, -1);
        return rt;
    }

    private static RectTransform AddRow(Transform parent, string name, float height)
    {
        var rt = NewRect(name, parent);
        var row = rt.gameObject.AddComponent<HorizontalLayoutGroup>();
        row.spacing = 20;
        row.childAlignment = TextAnchor.MiddleLeft;
        row.childControlWidth = row.childControlHeight = true;
        row.childForceExpandWidth = row.childForceExpandHeight = false;
        SetPreferred(rt.gameObject, -1, height);
        return rt;
    }

    private static void AddHeader(Transform parent, string title)
    {
        AddText(parent, title + " Header", "[ " + title + " ]", 34, Bright,
            TextAlignmentOptions.MidlineLeft, -1, 60);
    }

    private static Slider AddSlider(Transform parent, string name, float width)
    {
        var root = NewRect(name, parent);
        SetPreferred(root.gameObject, width, 40);

        var background = NewRect("Background", root);
        background.anchorMin = new Vector2(0, 0.5f);
        background.anchorMax = new Vector2(1, 0.5f);
        background.offsetMin = new Vector2(0, -4);
        background.offsetMax = new Vector2(0, 4);
        AddImage(background, Track, true);

        var fillArea = NewRect("Fill Area", root);
        fillArea.anchorMin = new Vector2(0, 0.5f);
        fillArea.anchorMax = new Vector2(1, 0.5f);
        fillArea.offsetMin = new Vector2(7, -4);
        fillArea.offsetMax = new Vector2(-7, 4);

        var fill = NewRect("Fill", fillArea);
        fill.anchorMin = new Vector2(0, 0);
        fill.anchorMax = new Vector2(0, 1);
        fill.sizeDelta = new Vector2(10, 0);
        AddImage(fill, Bright, false);

        var slideArea = NewRect("Handle Slide Area", root);
        slideArea.anchorMin = Vector2.zero;
        slideArea.anchorMax = Vector2.one;
        slideArea.offsetMin = new Vector2(7, 0);
        slideArea.offsetMax = new Vector2(-7, 0);

        var handle = NewRect("Handle", slideArea);
        handle.anchorMin = new Vector2(0, 0);
        handle.anchorMax = new Vector2(0, 1);
        handle.sizeDelta = new Vector2(14, 0);
        var handleImage = AddImage(handle, Bright, true);

        var slider = root.gameObject.AddComponent<Slider>();
        slider.fillRect = fill;
        slider.handleRect = handle;
        slider.targetGraphic = handleImage;
        slider.direction = Slider.Direction.LeftToRight;
        slider.minValue = 0;
        slider.maxValue = 1;
        slider.value = 0.5f;
        slider.colors = TintColors(Color.white);
        return slider;
    }

    private static Button AddButton(Transform parent, string name, string text, float size,
        Color normal, float width, float height, bool withMarker, Color box, out TextMeshProUGUI label)
    {
        var rt = NewRect(name, parent);
        SetPreferred(rt.gameObject, width, height);
        AddImage(rt, box, true);

        label = AddText(rt, "Text (TMP)", text, size, Color.white, TextAlignmentOptions.Center);
        Stretch(label.rectTransform);

        var button = rt.gameObject.AddComponent<Button>();
        button.targetGraphic = label;
        button.transition = Selectable.Transition.ColorTint;
        button.colors = TintColors(normal);

        if (withMarker)
        {
            var marker = AddText(rt, "Marker", ">", size, Bright,
                TextAlignmentOptions.MidlineRight, -1, -1);
            marker.rectTransform.anchorMin = marker.rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
            marker.rectTransform.pivot = new Vector2(1, 0.5f);
            marker.rectTransform.anchoredPosition = new Vector2(-120, 0);
            marker.rectTransform.sizeDelta = new Vector2(60, height);
            marker.gameObject.SetActive(false);

            var component = rt.gameObject.AddComponent<MenuButtonMarker>();
            var so = new SerializedObject(component);
            so.FindProperty("label").objectReferenceValue = label;
            so.FindProperty("markerLabel").objectReferenceValue = marker;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        return button;
    }

    private static ColorBlock TintColors(Color normal)
    {
        var colors = ColorBlock.defaultColorBlock;
        colors.normalColor = normal;
        colors.highlightedColor = Hi;
        colors.pressedColor = Press;
        colors.selectedColor = Hi;
        colors.disabledColor = new Color(Dim.r, Dim.g, Dim.b, 0.4f);
        colors.colorMultiplier = 1f;
        colors.fadeDuration = 0.1f;
        return colors;
    }
}
