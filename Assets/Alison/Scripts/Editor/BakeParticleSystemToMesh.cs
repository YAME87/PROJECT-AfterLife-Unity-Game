using UnityEditor;
using UnityEngine;

public class ParticleMeshBaker
{
    [MenuItem("Tools/Bake Selected Particle System To Mesh")]
    static void BakeSelected()
    {
        GameObject selected = Selection.activeGameObject;
        if (selected == null)
        {
            Debug.LogError("請先在 Hierarchy 選取有 Particle System 的物件");
            return;
        }

        ParticleSystemRenderer renderer = selected.GetComponent<ParticleSystemRenderer>();
        if (renderer == null)
        {
            Debug.LogError("選取的物件上沒有 ParticleSystemRenderer");
            return;
        }

        Mesh bakedMesh = new Mesh();
        Camera cam = SceneView.lastActiveSceneView != null ? SceneView.lastActiveSceneView.camera : Camera.main;
        renderer.BakeMesh(bakedMesh, cam, ParticleSystemBakeMeshOptions.Default);

        string path = EditorUtility.SaveFilePanelInProject("儲存烤好的葉片 Mesh", "LeafMesh", "asset", "選擇儲存位置");
        if (string.IsNullOrEmpty(path)) return;

        AssetDatabase.CreateAsset(bakedMesh, path);
        AssetDatabase.SaveAssets();
        Debug.Log("烤 Mesh 完成: " + path);
    }
}