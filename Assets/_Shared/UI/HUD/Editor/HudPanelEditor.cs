using System.IO;
using Kings.UI;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace Kings.Editor.UI
{
    public static class HudPanelEditor
    {
        private const string HudFontPath = "Assets/_Shared/HUD/Font/IBMPlexMono-Medium.ttf";

        [MenuItem("GameObject/UI/Kings HUD Panel", false, 10)]
        private static void CreateHud(MenuCommand menuCommand)
        {
            Canvas canvas = FindOrCreateCanvas();

            GameObject hudObject = new GameObject("Kings HUD", typeof(RectTransform), typeof(HudPanel));
            Undo.RegisterCreatedObjectUndo(hudObject, "Create Kings HUD");
            GameObjectUtility.SetParentAndAlign(hudObject, canvas.gameObject);

            RectTransform rect = hudObject.GetComponent<RectTransform>();
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;

            HudPanel hud = hudObject.GetComponent<HudPanel>();
            EnsureFontAsset(hud);
            hud.Build();
            Selection.activeGameObject = hudObject;
            EditorUtility.SetDirty(canvas.gameObject);
        }

        [MenuItem("CONTEXT/HudPanel/Rebuild HUD")]
        private static void RebuildHud(MenuCommand menuCommand)
        {
            HudPanel hud = (HudPanel)menuCommand.context;
            Undo.RegisterFullObjectHierarchyUndo(hud.gameObject, "Rebuild Kings HUD");
            EnsureFontAsset(hud);
            hud.Build();
            EditorUtility.SetDirty(hud.gameObject);
        }

        private static Canvas FindOrCreateCanvas()
        {
            Canvas canvas = Object.FindFirstObjectByType<Canvas>();
            if (canvas != null && canvas.renderMode != RenderMode.WorldSpace)
            {
                return canvas;
            }

            GameObject canvasObject = new GameObject("HUD Canvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            Undo.RegisterCreatedObjectUndo(canvasObject, "Create HUD Canvas");
            canvas = canvasObject.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 100;

            CanvasScaler scaler = canvasObject.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 0.5f;
            return canvas;
        }

        private static void EnsureFontAsset(HudPanel hud)
        {
            Font source = hud.SourceFont;
            if (source == null)
            {
                source = AssetDatabase.LoadAssetAtPath<Font>(HudFontPath);
                if (source == null)
                {
                    Debug.LogError($"HUD font is missing: {HudFontPath}");
                    return;
                }

                hud.SetFont(source);
            }

            TMP_FontAsset current = hud.FontAssetOverride;
            if (current != null && current.sourceFontFile == source)
            {
                return;
            }

            string sourcePath = AssetDatabase.GetAssetPath(source);
            string directory = Path.GetDirectoryName(sourcePath)?.Replace('\\', '/');
            string assetPath = $"{directory}/{source.name} SDF.asset";
            TMP_FontAsset fontAsset = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(assetPath);

            if (fontAsset == null)
            {
                fontAsset = TMP_FontAsset.CreateFontAsset(source);
                if (fontAsset == null)
                {
                    Debug.LogError($"Could not create a TextMeshPro font asset from {source.name}.", source);
                    return;
                }

                fontAsset.name = $"{source.name} SDF";
                Texture2D[] atlasTextures = fontAsset.atlasTextures;
                Material fontMaterial = fontAsset.material;
                AssetDatabase.CreateAsset(fontAsset, assetPath);

                foreach (Texture2D texture in atlasTextures)
                {
                    if (texture == null)
                    {
                        continue;
                    }

                    texture.name = $"{source.name} Atlas";
                    texture.hideFlags = HideFlags.None;
                    AssetDatabase.AddObjectToAsset(texture, fontAsset);
                }

                if (fontMaterial != null)
                {
                    fontMaterial.name = $"{source.name} Atlas Material";
                    fontMaterial.hideFlags = HideFlags.None;
                    AssetDatabase.AddObjectToAsset(fontMaterial, fontAsset);
                }

                EditorUtility.SetDirty(fontAsset);
                AssetDatabase.SaveAssets();
            }

            hud.SetFontAsset(fontAsset);
        }
    }
}
