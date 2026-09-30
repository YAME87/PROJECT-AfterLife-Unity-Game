using UnityEngine;

public class RaiseTerrain : MonoBehaviour
{
    // 在這裡輸入你想墊高的深度（例如 0.1 代表總高度的 10%）
    [Range(0f, 0.5f)] public float raiseAmount = 0.1f; 

    [ContextMenu("執行抬高地形")]
    void Raise()
    {
        Terrain terrain = GetComponent<Terrain>();
        TerrainData terrainData = terrain.terrainData;
        int resolution = terrainData.heightmapResolution;
        float[,] heights = terrainData.GetHeights(0, 0, resolution, resolution);

        for (int y = 0; y < resolution; y++)
        {
            for (int x = 0; x < resolution; x++)
            {
                // 將所有高度依比例往上推，並壓縮在剩餘的空間中
                heights[x, y] = raiseAmount + (heights[x, y] * (1f - raiseAmount));
            }
        }
        terrainData.SetHeights(0, 0, heights);
        Debug.Log("地形抬高完成！現在可以往下挖了。");
        // 1. 強制物理系統重構 Collider 網格（最關鍵的一行）
        terrain.terrainData.SyncHeightmap(); 

        // 2. 某些 Unity 版本仍有快取 Bug，可透過「開關 Collider」強制刷新
        TerrainCollider terrainCollider = terrain.GetComponent<TerrainCollider>();
        if (terrainCollider != null)
        {
            terrainCollider.enabled = false;
            terrainCollider.enabled = true;
        }

    }
    
    
}
