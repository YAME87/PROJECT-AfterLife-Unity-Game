using System.Collections.Generic;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class ResourceSceneChecker
{
    private const string ResourceLayerName = "Resource";

    // The six required resources from the GDD: name keyword (lower case, no spaces) and expected rarity.
    private static readonly (string label, string keyword, GameManager.ResourceRarity rarity)[] RequiredResources =
    {
        ("Ancient tech fragment", "ancienttech", GameManager.ResourceRarity.Rare),
        ("Alien flora sample", "alienflora", GameManager.ResourceRarity.Rare),
        ("Mineral deposit", "mineral", GameManager.ResourceRarity.Common),
        ("Fossils", "fossil", GameManager.ResourceRarity.Common),
        ("Energy generator", "energygenerator", GameManager.ResourceRarity.Epic),
        ("Collectable environmental data", "environmentaldata", GameManager.ResourceRarity.Epic),
    };

    private sealed class Entry
    {
        public string scene;
        public string path;
        public string name;
        public GameManager.ResourceRarity rarity;
    }

    [MenuItem("Tools/Check Resources/Open Scenes")]
    private static void CheckOpenScenes()
    {
        List<Scene> scenes = new List<Scene>();
        for (int i = 0; i < SceneManager.sceneCount; i++)
        {
            Scene scene = SceneManager.GetSceneAt(i);
            if (scene.isLoaded)
            {
                scenes.Add(scene);
            }
        }

        Run(scenes, "目前開啟的場景");
    }

    [MenuItem("Tools/Check Resources/All Build Scenes")]
    private static void CheckBuildScenes()
    {
        List<Scene> scenes = new List<Scene>();
        List<Scene> openedHere = new List<Scene>();

        foreach (EditorBuildSettingsScene buildScene in EditorBuildSettings.scenes)
        {
            if (!buildScene.enabled)
            {
                continue;
            }

            Scene scene = SceneManager.GetSceneByPath(buildScene.path);
            if (!scene.isLoaded)
            {
                // Additive, so the scenes the user is working on stay untouched.
                scene = EditorSceneManager.OpenScene(buildScene.path, OpenSceneMode.Additive);
                openedHere.Add(scene);
            }

            scenes.Add(scene);
        }

        Run(scenes, "Build Settings 裡的所有場景");

        foreach (Scene scene in openedHere)
        {
            EditorSceneManager.CloseScene(scene, true);
        }
    }

    private static void Run(List<Scene> scenes, string scopeLabel)
    {
        int resourceLayer = LayerMask.NameToLayer(ResourceLayerName);
        if (resourceLayer < 0)
        {
            Debug.LogError("找不到 \"" + ResourceLayerName + "\" layer，請到 Tags and Layers 確認");
            return;
        }

        List<Entry> entries = new List<Entry>();
        List<string> errors = new List<string>();
        List<string> warnings = new List<string>();
        StringBuilder report = new StringBuilder();
        report.AppendLine("資源檢查: " + scopeLabel);

        int[] requiredTotal = new int[3];
        bool anyGameManager = false;

        foreach (Scene scene in scenes)
        {
            List<Entry> sceneEntries = new List<Entry>();
            GameManager gameManager = null;

            foreach (GameObject root in scene.GetRootGameObjects())
            {
                if (gameManager == null)
                {
                    gameManager = root.GetComponentInChildren<GameManager>(true);
                }

                foreach (ResourceCollectible resource in root.GetComponentsInChildren<ResourceCollectible>(true))
                {
                    GameObject go = resource.gameObject;
                    string path = GetPath(go.transform);
                    sceneEntries.Add(new Entry
                    {
                        scene = scene.name,
                        path = path,
                        name = go.name,
                        rarity = resource.Rarity,
                    });

                    string where = scene.name + " / " + path;

                    if (go.layer != resourceLayer)
                    {
                        errors.Add(where + ": 有 ResourceCollectible 但 layer 是 \"" +
                                   LayerMask.LayerToName(go.layer) + "\"，應該是 \"" + ResourceLayerName + "\"");
                    }

                    if (!go.activeInHierarchy || !resource.enabled)
                    {
                        warnings.Add(where + ": 物件或 ResourceCollectible 被停用，玩家掃描不到");
                    }

                    Collider collider = go.GetComponent<Collider>();
                    if (collider == null || !collider.enabled)
                    {
                        errors.Add(where + ": 沒有啟用的 Collider，玩家掃描不到");
                    }
                }

                // Anything on the Resource layer should belong to a collectible.
                foreach (Transform child in root.GetComponentsInChildren<Transform>(true))
                {
                    if (child.gameObject.layer == resourceLayer &&
                        child.GetComponentInParent<ResourceCollectible>(true) == null)
                    {
                        warnings.Add(scene.name + " / " + GetPath(child) + ": 在 \"" + ResourceLayerName +
                                     "\" layer 上，但自己和上層都沒有 ResourceCollectible");
                    }
                }
            }

            if (gameManager == null && sceneEntries.Count == 0)
            {
                report.AppendLine();
                report.AppendLine("[" + scene.name + "] 沒有 GameManager 也沒有資源，略過");
                continue;
            }

            int[] counts = CountByRarity(sceneEntries);
            report.AppendLine();
            report.AppendLine("[" + scene.name + "] 資源 " + sceneEntries.Count + " 個 (Common " + counts[0] +
                              " / Rare " + counts[1] + " / Epic " + counts[2] + ")");

            foreach (Entry entry in sceneEntries)
            {
                report.AppendLine("  - " + entry.rarity + ": " + entry.path);
            }

            if (gameManager == null)
            {
                if (sceneEntries.Count > 0)
                {
                    errors.Add(scene.name + ": 有資源但沒有 GameManager，收集不會被計算");
                }
            }
            else
            {
                anyGameManager = true;
                report.AppendLine("  GameManager 配額: Common " + gameManager.requiredCommonResourceAmount +
                                  " / Rare " + gameManager.requiredRareResourceAmount +
                                  " / Epic " + gameManager.requiredEpicResourceAmount +
                                  "，maxOxygen " + gameManager.maxOxygen);

                // Every scene's GameManager is expected to describe the same whole-mission quota.
                requiredTotal[0] = Mathf.Max(requiredTotal[0], gameManager.requiredCommonResourceAmount);
                requiredTotal[1] = Mathf.Max(requiredTotal[1], gameManager.requiredRareResourceAmount);
                requiredTotal[2] = Mathf.Max(requiredTotal[2], gameManager.requiredEpicResourceAmount);
            }

            entries.AddRange(sceneEntries);
        }

        int[] total = CountByRarity(entries);
        report.AppendLine();
        report.AppendLine("合計: 資源 " + entries.Count + " 個 (Common " + total[0] + " / Rare " + total[1] +
                          " / Epic " + total[2] + ")");

        if (anyGameManager)
        {
            string[] rarityNames = { "Common", "Rare", "Epic" };
            for (int i = 0; i < 3; i++)
            {
                if (total[i] < requiredTotal[i])
                {
                    errors.Add(rarityNames[i] + " 資源只有 " + total[i] + " 個，配額要 " + requiredTotal[i] +
                               " 個，任務無法完成");
                }
                else if (total[i] > requiredTotal[i])
                {
                    warnings.Add(rarityNames[i] + " 資源有 " + total[i] + " 個，比配額 " + requiredTotal[i] +
                                 " 個多，多的應該改成額外氧氣補給");
                }
            }
        }

        report.AppendLine();
        report.AppendLine("GDD 必要資源:");
        foreach ((string label, string keyword, GameManager.ResourceRarity rarity) in RequiredResources)
        {
            List<Entry> matches = entries.FindAll(e => Normalise(e.name).Contains(keyword));

            if (matches.Count == 0)
            {
                report.AppendLine("  [缺少] " + label);
                errors.Add("找不到必要資源 \"" + label + "\" (物件名稱要包含這個名字)");
                continue;
            }

            report.AppendLine("  [" + (matches.Count == 1 ? "OK" : "重複 x" + matches.Count) + "] " + label +
                              " -> " + matches[0].scene);

            if (matches.Count > 1)
            {
                warnings.Add("必要資源 \"" + label + "\" 有 " + matches.Count + " 個，應該只有 1 個");
            }

            foreach (Entry match in matches)
            {
                if (match.rarity != rarity)
                {
                    warnings.Add(match.scene + " / " + match.path + ": rarity 是 " + match.rarity +
                                 "，GDD 寫的是 " + rarity);
                }
            }
        }

        report.AppendLine();
        report.AppendLine("錯誤 " + errors.Count + " 個，警告 " + warnings.Count + " 個");
        foreach (string error in errors)
        {
            report.AppendLine("  [錯誤] " + error);
        }

        foreach (string warning in warnings)
        {
            report.AppendLine("  [警告] " + warning);
        }

        if (errors.Count > 0)
        {
            Debug.LogError(report.ToString());
        }
        else if (warnings.Count > 0)
        {
            Debug.LogWarning(report.ToString());
        }
        else
        {
            Debug.Log(report.ToString());
        }

        EditorUtility.DisplayDialog(
            "資源檢查",
            "資源 " + entries.Count + " 個 (Common " + total[0] + " / Rare " + total[1] + " / Epic " + total[2] +
            ")\n錯誤 " + errors.Count + " 個，警告 " + warnings.Count + " 個\n\n完整報告在 Console",
            "OK");
    }

    private static int[] CountByRarity(List<Entry> entries)
    {
        int[] counts = new int[3];
        foreach (Entry entry in entries)
        {
            counts[(int)entry.rarity]++;
        }

        return counts;
    }

    private static string Normalise(string value)
    {
        return value.ToLowerInvariant().Replace(" ", string.Empty).Replace("_", string.Empty);
    }

    private static string GetPath(Transform transform)
    {
        string path = transform.name;
        while (transform.parent != null)
        {
            transform = transform.parent;
            path = transform.name + "/" + path;
        }

        return path;
    }
}
