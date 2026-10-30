using System.IO;
using Kings.UI;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.TextCore.LowLevel;
using UnityEngine.UI;

namespace Kings.Editor.UI
{
    public static class StartMenuPanelEditor
    {
        private const string FontDirectory = "Assets/_Shared/StartMenu/Font";
        private const string CascadiaFontPath = FontDirectory + "/CascadiaMono-Regular.ttf";
        private const string IbmFontPath = FontDirectory + "/IBMPlexMono-Regular.ttf";

        [MenuItem("GameObject/UI/Kings Start Menu", false, 11)]
        private static void CreateStartMenu(MenuCommand menuCommand)
        {
            Canvas canvas = FindOrCreateCanvas();
            GameObject menuObject = new GameObject("Kings Start Menu", typeof(RectTransform), typeof(StartMenuPanel));
            Undo.RegisterCreatedObjectUndo(menuObject, "Create Kings Start Menu");
            GameObjectUtility.SetParentAndAlign(menuObject, canvas.gameObject);

            RectTransform rect = menuObject.GetComponent<RectTransform>();
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;

            StartMenuPanel panel = menuObject.GetComponent<StartMenuPanel>();
            EnsureDesignAssets(panel);
            panel.Build();
            menuObject.transform.SetAsLastSibling();

            Selection.activeGameObject = menuObject;
            EditorUtility.SetDirty(canvas.gameObject);
        }

        [MenuItem("CONTEXT/StartMenuPanel/Rebuild Start Menu")]
        private static void RebuildStartMenu(MenuCommand menuCommand)
        {
            StartMenuPanel panel = (StartMenuPanel)menuCommand.context;
            Undo.RegisterFullObjectHierarchyUndo(panel.gameObject, "Rebuild Kings Start Menu");
            EnsureDesignAssets(panel);
            panel.Build();
            EditorUtility.SetDirty(panel.gameObject);
        }

        [MenuItem("Tools/Kings UI/Show and Rebuild Start Menu")]
        private static void ShowAndRebuildStartMenu()
        {
            StartMenuPanel[] menus = Object.FindObjectsByType<StartMenuPanel>(
                FindObjectsInactive.Include,
                FindObjectsSortMode.None);

            foreach (StartMenuPanel panel in menus)
            {
                Undo.RegisterFullObjectHierarchyUndo(panel.gameObject, "Show Kings Start Menu");
                panel.gameObject.SetActive(true);
                EnsureDesignAssets(panel);
                panel.Build();
                panel.transform.SetAsLastSibling();
                EditorUtility.SetDirty(panel.gameObject);
                Selection.activeGameObject = panel.gameObject;
            }

            KingsHudController[] hudPanels = Object.FindObjectsByType<KingsHudController>(
                FindObjectsInactive.Include,
                FindObjectsSortMode.None);
            foreach (KingsHudController hud in hudPanels)
            {
                if (!hud.gameObject.activeSelf)
                {
                    continue;
                }

                Undo.RecordObject(hud.gameObject, "Hide Kings HUD");
                hud.gameObject.SetActive(false);
                EditorUtility.SetDirty(hud.gameObject);
            }
        }

        private static void EnsureDesignAssets(StartMenuPanel panel)
        {
            Font cascadia = AssetDatabase.LoadAssetAtPath<Font>(CascadiaFontPath);
            Font ibmPlex = AssetDatabase.LoadAssetAtPath<Font>(IbmFontPath);
            panel.SetSourceFonts(cascadia, ibmPlex);

            TMP_FontAsset titleFont = EnsureFontAsset(cascadia, CascadiaFontPath);
            TMP_FontAsset bodyFont = EnsureFontAsset(ibmPlex, IbmFontPath);
            Material wideGlow = EnsureGlowMaterial(
                titleFont,
                FontDirectory + "/CascadiaMono-Regular SDF - Glow Wide.mat",
                new Color32(109, 255, 133, 191),
                0.75f,
                0.20f);
            Material tightGlow = EnsureGlowMaterial(
                titleFont,
                FontDirectory + "/CascadiaMono-Regular SDF - Glow Tight.mat",
                new Color32(53, 255, 99, 125),
                0.28f,
                0.45f);

            panel.SetGeneratedAssets(titleFont, bodyFont, wideGlow, tightGlow);
            EditorUtility.SetDirty(panel);
            AssetDatabase.SaveAssets();
        }

        private static TMP_FontAsset EnsureFontAsset(Font source, string sourcePath)
        {
            if (source == null)
            {
                Debug.LogError($"Start menu font is missing: {sourcePath}");
                return null;
            }

            string directory = Path.GetDirectoryName(sourcePath)?.Replace('\\', '/');
            string assetPath = $"{directory}/{Path.GetFileNameWithoutExtension(sourcePath)} SDF.asset";
            TMP_FontAsset fontAsset = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(assetPath);
            if (fontAsset != null)
            if (HasValidAtlas(fontAsset))
            {
                return fontAsset;
            }

            // A TMP font asset is not usable unless its generated atlas texture and
            // material are stored as sub-assets. Recreate incomplete assets left by
            // an interrupted or older generation pass.
            if (fontAsset != null)
            {
                AssetDatabase.DeleteAsset(assetPath);
            }

            fontAsset = TMP_FontAsset.CreateFontAsset(
                source,
                90,
                9,
                GlyphRenderMode.SDFAA,
                1024,
                1024,
                AtlasPopulationMode.Dynamic,
                true);

            if (fontAsset == null)
            {
                Debug.LogError($"Could not create a TextMeshPro font asset from {source.name}.", source);
                return null;
            }

            fontAsset.name = $"{Path.GetFileNameWithoutExtension(sourcePath)} SDF";
            Texture2D[] atlasTextures = fontAsset.atlasTextures;
            Material fontMaterial = fontAsset.material;
            AssetDatabase.CreateAsset(fontAsset, assetPath);

            foreach (Texture2D atlasTexture in atlasTextures)
            {
                if (atlasTexture == null)
                {
                    continue;
                }

                atlasTexture.name = $"{Path.GetFileNameWithoutExtension(sourcePath)} Atlas";
                atlasTexture.hideFlags = HideFlags.None;
                AssetDatabase.AddObjectToAsset(atlasTexture, fontAsset);
            }

            if (fontMaterial != null)
            {
                fontMaterial.name = $"{Path.GetFileNameWithoutExtension(sourcePath)} Atlas Material";
                fontMaterial.hideFlags = HideFlags.None;
                AssetDatabase.AddObjectToAsset(fontMaterial, fontAsset);
            }

            EditorUtility.SetDirty(fontAsset);
            AssetDatabase.SaveAssets();
            return fontAsset;
        }

        private static bool HasValidAtlas(TMP_FontAsset fontAsset)
        {
            return fontAsset != null &&
                   fontAsset.material != null &&
                   fontAsset.atlasTextures != null &&
                   fontAsset.atlasTextures.Length > 0 &&
                   fontAsset.atlasTextures[0] != null;
        }

        private static Material EnsureGlowMaterial(
            TMP_FontAsset fontAsset,
            string assetPath,
            Color glowColor,
            float glowOuter,
            float glowPower)
        {
            if (fontAsset == null || fontAsset.material == null)
            {
                return null;
            }

            Material material = AssetDatabase.LoadAssetAtPath<Material>(assetPath);
            if (material == null)
            {
                material = new Material(fontAsset.material)
                {
                    name = Path.GetFileNameWithoutExtension(assetPath)
                };
                AssetDatabase.CreateAsset(material, assetPath);
            }
            else
            {
                // Refresh the atlas reference after an invalid font asset is rebuilt.
                material.CopyPropertiesFromMaterial(fontAsset.material);
            }

            material.EnableKeyword("GLOW_ON");
            SetColorIfPresent(material, ShaderUtilities.ID_FaceColor, new Color(1f, 1f, 1f, 0f));
            SetColorIfPresent(material, ShaderUtilities.ID_GlowColor, glowColor);
            SetFloatIfPresent(material, ShaderUtilities.ID_GlowOffset, 0f);
            SetFloatIfPresent(material, ShaderUtilities.ID_GlowInner, 0.02f);
            SetFloatIfPresent(material, ShaderUtilities.ID_GlowOuter, glowOuter);
            SetFloatIfPresent(material, ShaderUtilities.ID_GlowPower, glowPower);
            EditorUtility.SetDirty(material);
            return material;
        }

        private static void SetColorIfPresent(Material material, int property, Color value)
        {
            if (material.HasProperty(property))
            {
                material.SetColor(property, value);
            }
        }

        private static void SetFloatIfPresent(Material material, int property, float value)
        {
            if (material.HasProperty(property))
            {
                material.SetFloat(property, value);
            }
        }

        private static Canvas FindOrCreateCanvas()
        {
            Canvas canvas = Object.FindFirstObjectByType<Canvas>();
            if (canvas != null && canvas.renderMode != RenderMode.WorldSpace)
            {
                return canvas;
            }

            GameObject canvasObject = new GameObject(
                "HUD Canvas",
                typeof(RectTransform),
                typeof(Canvas),
                typeof(CanvasScaler),
                typeof(GraphicRaycaster));
            Undo.RegisterCreatedObjectUndo(canvasObject, "Create UI Canvas");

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
    }
}
