using Charles.Dialogue;
using Charles.SettingsAudio;
using Kings.Effects;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;

// Repeatable scene wiring for the Milestone 1 integration branch.
public static class Project2DemoInstaller
{
    private const string SceneRoot = "Assets/_Shared/Scenes/";
    private const string DialoguePrefab = "Assets/Charles/Dialogue/Prefabs/DialogueUI.prefab";
    private const string AudioPrefab = "Assets/Charles/SettingsAudio/Prefabs/GameAudio.prefab";
    private const string SettingsPrefab = "Assets/Charles/SettingsAudio/Prefabs/SettingsPanel.prefab";
    private const string ResultPrefab = "Assets/_Shared/UI/ResultController.prefab";
    private const string FogPrefab = "Assets/Charles/SporeFog/Generated/Forest Spore Fog.prefab";

    [MenuItem("Tools/Project 2/Connect Demo Systems")]
    public static void Install()
    {
        InstallMenu(SceneRoot + "StartScene_P.unity");
        EnsureSubmissionEntryPoint();
        InstallMenu("Assets/StartScene.unity");
        InstallGameplay(SceneRoot + "scene_forest.unity", true);
        InstallGameplay(SceneRoot + "scene_desert.unity", false);
        EditorBuildSettings.scenes = new[]
        {
            new EditorBuildSettingsScene("Assets/StartScene.unity", true),
            new EditorBuildSettingsScene(SceneRoot + "scene_forest.unity", true),
            new EditorBuildSettingsScene(SceneRoot + "scene_desert.unity", true)
        };
        AssetDatabase.SaveAssets();
        Debug.Log("Project 2 demo systems connected to menu, forest and desert scenes.");
    }

    [MenuItem("Tools/Project 2/Verify Demo Scenes")]
    public static void Verify()
    {
        VerifyScene("Assets/StartScene.unity", false);
        VerifyScene(SceneRoot + "scene_forest.unity", true);
        VerifyScene(SceneRoot + "scene_desert.unity", true);
    }

    private static void VerifyScene(string path, bool gameplay)
    {
        Scene scene = EditorSceneManager.OpenScene(path, OpenSceneMode.Single);
        Debug.Log("Verify " + path + " roots=" + scene.rootCount +
            " settings=" + FindAllInScene<SettingsPanel>(scene).Length +
            " dialogue=" + FindAllInScene<DialogueSystem>(scene).Length +
            " audio=" + FindAllInScene<GameAudio>(scene).Length +
            " flow=" + FindAllInScene<GameFlowController>(scene).Length +
            " pause=" + FindAllInScene<PauseMenu>(scene).Length +
            " result=" + FindAllInScene<GameResultUI>(scene).Length);
        if (gameplay)
        {
            int resourceCount = 0;
            foreach (GameResultUI result in FindAllInScene<GameResultUI>(scene))
                Debug.Log("Result object " + result.gameObject.name +
                    " scene=" + result.gameObject.scene.path +
                    " prefab=" + AssetDatabase.GetAssetPath(PrefabUtility.GetCorrespondingObjectFromSource(result.gameObject)));
            foreach (ResourceCollectible resource in FindAllInScene<ResourceCollectible>(scene))
            {
                resourceCount++;
                Debug.Log("Resource " + resource.name + " rarity=" + resource.Rarity);
            }
            foreach (DialogueTrigger trigger in FindAllInScene<DialogueTrigger>(scene))
                Debug.Log("Dialogue trigger " + trigger.name);
            HazardousArea[] hazards = FindAllInScene<HazardousArea>(scene);
            Debug.Log("Hazards=" + hazards.Length + " resources=" + resourceCount);
            foreach (HazardousArea hazard in hazards)
                if (hazard.GetComponentInChildren<SporeFog>(true) == null)
                    throw new System.InvalidOperationException("Fog missing on " + hazard.name);
        }
    }

    private static void EnsureSubmissionEntryPoint()
    {
        if (AssetDatabase.LoadAssetAtPath<SceneAsset>("Assets/StartScene.unity") != null)
            return;
        if (!AssetDatabase.CopyAsset(SceneRoot + "StartScene_P.unity", "Assets/StartScene.unity"))
            throw new System.InvalidOperationException("Could not create Assets/StartScene.unity.");
        AssetDatabase.Refresh();
    }

    private static void InstallMenu(string path)
    {
        Scene scene = EditorSceneManager.OpenScene(path, OpenSceneMode.Single);
        SettingsPanel panel = EnsurePrefab<SettingsPanel>(scene, SettingsPrefab);
        EnsureEventSystem(scene);
        MainMenuController menu = FindInScene<MainMenuController>(scene);
        if (menu == null) throw new System.InvalidOperationException("Main menu controller missing.");
        GameSettingsController bridge = EnsureComponent<GameSettingsController>(menu.gameObject);
        SetReference(menu, "gameSettings", bridge);
        SetReference(bridge, "settingsPanel", panel);
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
    }

    private static void InstallGameplay(string path, bool isForest)
    {
        Scene scene = EditorSceneManager.OpenScene(path, OpenSceneMode.Single);
        DialogueSystem dialogue = EnsurePrefab<DialogueSystem>(scene, DialoguePrefab);
        GameAudio audio = EnsurePrefab<GameAudio>(scene, AudioPrefab);
        SettingsPanel settings = EnsurePrefab<SettingsPanel>(scene, SettingsPrefab);
        EnsureEventSystem(scene);

        GameManager manager = FindInScene<GameManager>(scene);
        if (manager == null) throw new System.InvalidOperationException("GameManager missing in " + path);
        if (!isForest) manager.maxOxygen = 60f;
        EditorUtility.SetDirty(manager);

        GameFlowController flow = EnsureComponent<GameFlowController>(manager.gameObject);
        SetReference(flow, "dialogue", dialogue);
        SetReference(flow, "gameAudio", audio);
        // Alison's start scene plays landing before entering the forest.
        SetBool(flow, "playLandingOnStart", false);
        SetBool(flow, "advanceToDesertAfterForestSurvey", isForest);

        if (isForest)
            EnsurePrefab<SceneFadeIn>(scene, "Assets/_Shared/UI/FadeCanvas_FadeIn.prefab");

        GameSettingsController bridge = EnsureComponent<GameSettingsController>(manager.gameObject);
        SetReference(bridge, "settingsPanel", settings);
        SetReference(bridge, "gameAudio", audio);
        SetReference(bridge, "dialogue", dialogue);

        PauseMenu pause = FindInScene<PauseMenu>(scene);
        if (pause == null)
            pause = EnsurePrefab<PauseMenu>(scene, "Assets/_Shared/UI/PauseMenu Canva.prefab");
        if (pause != null)
        {
            SetReference(pause, "gameSettings", bridge);
            SetString(pause, "mainMenuSceneName", "StartScene");
        }
        foreach (GameResultUI result in FindAllInScene<GameResultUI>(scene))
            SetString(result, "mainMenuSceneName", "StartScene");
        if (!isForest)
        {
            EnsurePrefab<GameResultUI>(scene, ResultPrefab);
            if (FindInScene<GameResultUI>(scene) == null)
                throw new System.InvalidOperationException("Result UI was not installed in desert.");
        }

        ConfigureResources(scene, isForest);
        ConfigureDialogueTriggers(scene, isForest);
        ConfigureHazardFog(scene);

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
    }

    private static void ConfigureResources(Scene scene, bool isForest)
    {
        if (isForest)
        {
            EnsureResource(scene, "Ancient tech fragment", GameManager.ResourceRarity.Rare);
            EnsureResource(scene, "AlienFloraSample", GameManager.ResourceRarity.Rare);
        }
        else
        {
            EnsureResource(scene, "Mineral deposit", GameManager.ResourceRarity.Common);
            EnsureResource(scene, "Fossils", GameManager.ResourceRarity.Common);
            EnsureResource(scene, "Energy generator", GameManager.ResourceRarity.Epic);
            EnsureResource(scene, "Collectable environmental data", GameManager.ResourceRarity.Epic);
        }
    }

    private static void EnsureResource(Scene scene, string name, GameManager.ResourceRarity rarity)
    {
        foreach (ResourceCollectible existing in FindAllInScene<ResourceCollectible>(scene))
        {
            if (existing.name != name) continue;
            SetResource(existing, rarity);
            return;
        }
        GameObject target = FindObject(scene, name);
        if (target == null) throw new System.InvalidOperationException("Required resource missing: " + name);
        ResourceCollectible resource = EnsureComponent<ResourceCollectible>(target);
        SetResource(resource, rarity);
    }

    private static void SetResource(ResourceCollectible resource, GameManager.ResourceRarity rarity)
    {
        SerializedObject data = new SerializedObject(resource);
        data.FindProperty("rarity").enumValueIndex = (int)rarity;
        data.ApplyModifiedPropertiesWithoutUndo();
        resource.enabled = true;
        EditorUtility.SetDirty(resource);
    }

    private static void ConfigureHazardFog(Scene scene)
    {
        GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(FogPrefab);
        if (prefab == null) throw new System.InvalidOperationException("Fog prefab missing: " + FogPrefab);

        foreach (HazardousArea hazard in FindAllInScene<HazardousArea>(scene))
        {
            CapsuleCollider collider = hazard.GetComponent<CapsuleCollider>();
            if (collider == null) continue;

            SporeFog fog = hazard.GetComponentInChildren<SporeFog>(true);
            if (fog == null)
            {
                GameObject instance = (GameObject)PrefabUtility.InstantiatePrefab(prefab, scene);
                instance.name = "Toxic Spore Fog";
                instance.transform.SetParent(hazard.transform, true);
                fog = instance.GetComponent<SporeFog>();
            }

            float radiusX = collider.radius * Mathf.Abs(hazard.transform.lossyScale.x);
            float radiusZ = collider.radius * Mathf.Abs(hazard.transform.lossyScale.z);
            float radius = Mathf.Max(0.5f, radiusX, radiusZ);
            fog.transform.position = hazard.transform.position;
            fog.transform.rotation = Quaternion.identity;
            fog.transform.localScale = new Vector3(
                radiusX / radius / Mathf.Abs(hazard.transform.lossyScale.x),
                1f / Mathf.Abs(hazard.transform.lossyScale.y),
                radiusZ / radius / Mathf.Abs(hazard.transform.lossyScale.z));
            fog.radius = radius;
            fog.height = 4f;
            fog.density = 3f;
            fog.ApplySettings();
            EditorUtility.SetDirty(fog);
            PrefabUtility.RecordPrefabInstancePropertyModifications(fog);
            PrefabUtility.RecordPrefabInstancePropertyModifications(fog.transform);
        }
    }

    private static void ConfigureDialogueTriggers(Scene scene, bool isForest)
    {
        if (isForest)
        {
            GameObject body = FindObject(scene, "DeathBody1");
            if (body != null)
            {
                DialogueTrigger trigger = EnsureComponent<DialogueTrigger>(body);
                trigger.Configure("dead_body_1", false, true);
                EditorUtility.SetDirty(trigger);
            }

            GameObject artifact = FindObject(scene, "Ancient tech fragment");
            if (artifact != null)
                EnsureDialogueZone(artifact.transform, "Shining Device Dialogue", "shining_device", 3f);
        }
        else
        {
            GameObject body = FindObject(scene, "Death Body 2");
            if (body != null)
            {
                DialogueTrigger trigger = EnsureComponent<DialogueTrigger>(body);
                trigger.Configure("dead_body_2", false, true);
                EditorUtility.SetDirty(trigger);
            }

            GameObject tornado = FindObject(scene, "Tornado");
            if (tornado != null)
                EnsureDialogueZone(tornado.transform, "Tornado Dialogue", "tornado", 12f);
        }
    }

    private static void EnsureDialogueZone(Transform parent, string name, string id, float radius)
    {
        Transform existing = parent.Find(name);
        GameObject zone = existing != null ? existing.gameObject : new GameObject(name);
        if (existing == null)
        {
            zone.transform.SetParent(parent, false);
            zone.transform.localPosition = Vector3.zero;
        }
        SphereCollider collider = EnsureComponent<SphereCollider>(zone);
        collider.isTrigger = true;
        collider.radius = radius;
        DialogueTrigger trigger = EnsureComponent<DialogueTrigger>(zone);
        trigger.Configure(id, true, false);
        EditorUtility.SetDirty(zone);
        EditorUtility.SetDirty(trigger);
    }

    private static T EnsurePrefab<T>(Scene scene, string path) where T : Component
    {
        T existing = FindInScene<T>(scene);
        if (existing != null) return existing;
        GameObject asset = AssetDatabase.LoadAssetAtPath<GameObject>(path);
        if (asset == null) throw new System.InvalidOperationException("Prefab missing: " + path);
        GameObject instance = (GameObject)PrefabUtility.InstantiatePrefab(asset, scene);
        T component = instance.GetComponentInChildren<T>(true);
        if (component == null) throw new System.InvalidOperationException("Component missing in prefab: " + path);
        return component;
    }

    private static void EnsureEventSystem(Scene scene)
    {
        if (FindInScene<EventSystem>(scene) != null) return;
        GameObject go = new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));
        SceneManager.MoveGameObjectToScene(go, scene);
    }

    private static T EnsureComponent<T>(GameObject go) where T : Component
    {
        T existing = go.GetComponent<T>();
        return existing != null ? existing : go.AddComponent<T>();
    }

    private static T FindInScene<T>(Scene scene) where T : Component
    {
        foreach (GameObject root in scene.GetRootGameObjects())
        {
            T component = root.GetComponentInChildren<T>(true);
            if (component != null) return component;
        }
        return null;
    }

    private static T[] FindAllInScene<T>(Scene scene) where T : Component
    {
        var found = new System.Collections.Generic.List<T>();
        foreach (GameObject root in scene.GetRootGameObjects())
            found.AddRange(root.GetComponentsInChildren<T>(true));
        return found.ToArray();
    }

    private static GameObject FindObject(Scene scene, string name)
    {
        foreach (GameObject root in scene.GetRootGameObjects())
        {
            foreach (Transform child in root.GetComponentsInChildren<Transform>(true))
                if (child.name == name) return child.gameObject;
        }
        return null;
    }

    private static void SetReference(Object owner, string property, Object value)
    {
        SerializedObject data = new SerializedObject(owner);
        SerializedProperty field = data.FindProperty(property);
        if (field == null) throw new System.InvalidOperationException("Missing field " + property);
        field.objectReferenceValue = value;
        data.ApplyModifiedPropertiesWithoutUndo();
        EditorUtility.SetDirty(owner);
    }

    private static void SetBool(Object owner, string property, bool value)
    {
        SerializedObject data = new SerializedObject(owner);
        data.FindProperty(property).boolValue = value;
        data.ApplyModifiedPropertiesWithoutUndo();
        EditorUtility.SetDirty(owner);
    }

    private static void SetString(Object owner, string property, string value)
    {
        SerializedObject data = new SerializedObject(owner);
        data.FindProperty(property).stringValue = value;
        data.ApplyModifiedPropertiesWithoutUndo();
        EditorUtility.SetDirty(owner);
    }
}
