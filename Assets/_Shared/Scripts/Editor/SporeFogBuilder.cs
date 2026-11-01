using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using Kings.Effects;

namespace Kings.Effects.Editor
{
    [InitializeOnLoad]
    public static class SporeFogBuilder
    {
        private const string Root = "Assets/_Shared";
        private const string PrefabPath = Root + "/Prefabs/SporeFogs/Forest Spore Fog.prefab";
        static SporeFogBuilder() { EditorApplication.delayCall += FirstImport; }

        private static void FirstImport()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode) return;
            if (File.Exists(Root + "/Docs/SporeFogs/DenseBounds-v4.txt")) return;
            if (Shader.Find("Kings/Spore Cloud") == null) return;
            BuildAssets();
        }

        [MenuItem("Tools/Kings/Spore Fog/Build Assets and Preview")]
        public static void BuildAssets()
        {
            foreach (string folder in new[] { "Docs/SporeFogs", "Textures/SporeFogs", "Materials/SporeFogs", "Prefabs/SporeFogs", "Scenes/Demos" })
                Directory.CreateDirectory(Root + "/" + folder);
            AssetDatabase.Refresh();
            var cloud = MakeTexture("Cloud", false);
            var spore = MakeTexture("Spore", true);
            var cloudMaterial = MakeMaterial("Cloud Material", cloud, false);
            var sporeMaterial = MakeMaterial("Spore Material", spore, true);
            var go = new GameObject("Forest Spore Fog");
            var fog = go.AddComponent<SporeFog>();
            fog.cloudMaterial = cloudMaterial;
            fog.sporeMaterial = sporeMaterial;
            fog.ApplySettings();
            PrefabUtility.SaveAsPrefabAsset(go, PrefabPath);
            Object.DestroyImmediate(go);
            BuildPreview();
            AssetDatabase.SaveAssets();
            File.WriteAllText(Root + "/Docs/SporeFogs/DenseBounds-v4.txt", "Fixed spatial bounds with animated particles inside; shader clips complete billboards.");
            Debug.Log("[SporeFog] Built prefab, materials, textures, demo scene and Preview.png successfully.");
        }

        [MenuItem("GameObject/Effects/Kings Forest Spore Fog", false, 10)]
        public static void PlaceFog()
        {
            if (!File.Exists(PrefabPath)) BuildAssets();
            var go = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(PrefabPath));
            Undo.RegisterCreatedObjectUndo(go, "Place Spore Fog");
            if (SceneView.lastActiveSceneView != null) go.transform.position = SceneView.lastActiveSceneView.pivot;
            Selection.activeGameObject = go;
            EditorSceneManager.MarkSceneDirty(go.scene);
        }

        private static Texture2D MakeTexture(string name, bool glowing)
        {
            const int size = 256;
            var texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
            for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
            {
                float u = (x + 0.5f) / size, v = (y + 0.5f) / size;
                float r = new Vector2(u * 2 - 1, v * 2 - 1).magnitude;
                float noise = 0, amplitude = 0.55f, frequency = 3.8f;
                for (int octave = 0; octave < 5; octave++)
                {
                    noise += amplitude * Mathf.PerlinNoise(u * frequency + 17.3f, v * frequency + 31.8f);
                    frequency *= 2f;
                    amplitude *= 0.5f;
                }
                float edge = 1f - Mathf.SmoothStep(0.38f, 0.98f, r);
                float alpha = glowing ? Mathf.Exp(-r * r * 8f) * (1f - Mathf.SmoothStep(0.6f, 1, r))
                    : edge * Mathf.SmoothStep(0.18f, 0.78f, noise);
                float shade = glowing ? 1f : Mathf.Lerp(0.45f, 1.12f, noise);
                texture.SetPixel(x, y, new Color(shade, shade, shade, alpha));
            }
            texture.Apply();
            string path = Root + "/Textures/SporeFogs/" + name + ".png";
            File.WriteAllBytes(path, texture.EncodeToPNG());
            Object.DestroyImmediate(texture);
            AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceSynchronousImport);
            var importer = (TextureImporter)AssetImporter.GetAtPath(path);
            importer.alphaSource = TextureImporterAlphaSource.FromInput;
            importer.alphaIsTransparency = true;
            importer.wrapMode = TextureWrapMode.Clamp;
            importer.mipmapEnabled = true;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.SaveAndReimport();
            return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        }

        private static Material MakeMaterial(string name, Texture2D texture, bool additive)
        {
            string path = Root + "/Materials/SporeFogs/" + name + ".mat";
            var material = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (material == null)
            {
                material = new Material(Shader.Find("Kings/Spore Cloud"));
                AssetDatabase.CreateAsset(material, path);
            }
            material.mainTexture = texture;
            material.SetFloat("_Opacity", additive ? 1f : 3f);
            material.SetFloat("_DstBlend", additive ? 1f : 10f);
            material.SetFloat("_SoftDistance", 0.8f);
            EditorUtility.SetDirty(material);
            return material;
        }

        private static void BuildPreview()
        {
            // An already open demo inherits the updated prefab and shader without replacing the scene.
            Scene openDemo = SceneManager.GetSceneByPath(Root + "/Scenes/Demos/Spore Fog Demo.unity");
            if (openDemo.IsValid() && openDemo.isLoaded) return;
            Scene previous = SceneManager.GetActiveScene();
            Scene demo = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Additive);
            try
            {
                var fog = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(PrefabPath), demo);
                var floor = GameObject.CreatePrimitive(PrimitiveType.Cube);
                floor.name = "Demo ground";
                SceneManager.MoveGameObjectToScene(floor, demo);
                floor.transform.position = new Vector3(0, -0.2f, 0);
                floor.transform.localScale = new Vector3(28, 0.3f, 28);
                var groundMaterial = new Material(Shader.Find("Standard"));
                groundMaterial.color = new Color(0.085f, 0.12f, 0.065f);
                string groundPath = Root + "/Materials/SporeFogs/Demo Ground.mat";
                var existing = AssetDatabase.LoadAssetAtPath<Material>(groundPath);
                if (existing == null) AssetDatabase.CreateAsset(groundMaterial, groundPath);
                else { Object.DestroyImmediate(groundMaterial); groundMaterial = existing; }
                floor.GetComponent<Renderer>().sharedMaterial = groundMaterial;
                var lightObject = new GameObject("Demo sun", typeof(Light));
                SceneManager.MoveGameObjectToScene(lightObject, demo);
                lightObject.GetComponent<Light>().type = LightType.Directional;
                lightObject.GetComponent<Light>().intensity = 1.1f;
                lightObject.transform.rotation = Quaternion.Euler(45, -30, 0);
                var cameraObject = new GameObject("Demo camera", typeof(Camera));
                SceneManager.MoveGameObjectToScene(cameraObject, demo);
                var camera = cameraObject.GetComponent<Camera>();
                camera.transform.position = new Vector3(9, 5, -12);
                camera.transform.LookAt(new Vector3(0, 2, 0));
                camera.clearFlags = CameraClearFlags.SolidColor;
                camera.backgroundColor = new Color(0.035f, 0.045f, 0.05f);
                camera.fieldOfView = 42;
                // Dedicated layer keeps the preview independent of other open scenes.
                foreach (var root in demo.GetRootGameObjects())
                    foreach (var t in root.GetComponentsInChildren<Transform>(true)) t.gameObject.layer = 30;
                camera.cullingMask = 1 << 30;
                lightObject.GetComponent<Light>().cullingMask = 1 << 30;
                foreach (var ps in fog.GetComponentsInChildren<ParticleSystem>()) ps.Simulate(12, false, true, true);
                EditorSceneManager.SaveScene(demo, Root + "/Scenes/Demos/Spore Fog Demo.unity");
                var target = new RenderTexture(960, 720, 24);
                var oldTarget = RenderTexture.active;
                try
                {
                    camera.targetTexture = target;
                    camera.Render();
                    RenderTexture.active = target;
                    var screenshot = new Texture2D(960, 720, TextureFormat.RGB24, false);
                    screenshot.ReadPixels(new Rect(0, 0, 960, 720), 0, 0);
                    screenshot.Apply();
                    File.WriteAllBytes(Root + "/Docs/SporeFogs/Preview.png", screenshot.EncodeToPNG());
                    Object.DestroyImmediate(screenshot);
                }
                finally
                {
                    camera.targetTexture = null;
                    RenderTexture.active = oldTarget;
                    target.Release();
                    Object.DestroyImmediate(target);
                }
                AssetDatabase.ImportAsset(Root + "/Docs/SporeFogs/Preview.png");
            }
            finally
            {
                EditorSceneManager.CloseScene(demo, true);
                if (previous.IsValid() && previous.isLoaded) SceneManager.SetActiveScene(previous);
            }
        }
    }

    [CustomEditor(typeof(SporeFog))]
    public sealed class SporeFogInspector : UnityEditor.Editor
    {
        public override void OnInspectorGUI()
        {
            DrawDefaultInspector();
            EditorGUILayout.HelpBox("Root position is the bottom of the patch. Adjust settings, then Apply. Scale the root to stretch the whole effect.", MessageType.Info);
            if (GUILayout.Button("Apply Fog Settings"))
            {
                var fog = (SporeFog)target;
                Undo.RegisterFullObjectHierarchyUndo(fog.gameObject, "Adjust Spore Fog");
                fog.ApplySettings();
                EditorUtility.SetDirty(fog);
                if (!Application.isPlaying) EditorSceneManager.MarkSceneDirty(fog.gameObject.scene);
            }
        }
    }
}
