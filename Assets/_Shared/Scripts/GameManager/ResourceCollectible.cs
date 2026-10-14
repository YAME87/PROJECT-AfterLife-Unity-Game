using Afterlife.Interaction;
using Afterlife.Player;
using UnityEngine;

[RequireComponent(typeof(Collider))]
public sealed class ResourceCollectible : MonoBehaviour, IScannable
{
    [SerializeField] private GameManager.ResourceRarity rarity =
        GameManager.ResourceRarity.Common;
    [SerializeField] private GameManager.RequiredResource requiredResource =
        GameManager.RequiredResource.None;
    
    [Header("Scan Completion Visual")]
    [SerializeField] private Renderer resourceRenderer;
    [SerializeField] private Material scannedMaterial;
    [SerializeField] private GameObject scanEffectObject;

    private bool collected;

    public GameManager.ResourceRarity Rarity => rarity;
    public bool IsCollected => collected;

    private void Awake()
    {
        if (resourceRenderer == null)
        {
            resourceRenderer = GetComponent<Renderer>();
        }
    }

    public void Scan(GameObject scanner)
    {
        if (collected)
        {
            return;
        }

        ScanViewToggle scanView = scanner.GetComponent<ScanViewToggle>();
        if (scanView == null || !scanView.IsScanViewActive)
        {
            Debug.Log("Enter scan mode with Q before scanning this resource.", this);
            return;
        }

        Collect();
    }

    public void Collect()
    {
        GameManager manager = GameManager.Instance;
        if (collected || manager == null ||
            manager.currentState != GameManager.GameState.Playing)
        {
            return;
        }

        collected = true;
        manager.CollectResource(rarity, requiredResource);
        CompleteScanVisual();
        if (rarity == GameManager.ResourceRarity.Tutorial) ShowTutorialPlantGlow();

        Debug.Log("Successfully scanned " + rarity + " resource: " + name, this);
    }

    private void CompleteScanVisual()
    {
        if (resourceRenderer != null && scannedMaterial != null)
        {
            resourceRenderer.sharedMaterial = scannedMaterial;
        }

        if (scanEffectObject != null)
        {
            scanEffectObject.SetActive(false);
        }
    }

    private void ShowTutorialPlantGlow()
    {
        foreach (Renderer renderer in GetComponentsInChildren<Renderer>(true))
        {
            foreach (Material material in renderer.materials)
            {
                if (material == null || !material.HasProperty("_EmissionColor")) continue;
                material.EnableKeyword("_EMISSION");
                material.SetColor("_EmissionColor", new Color(0.25f, 1.6f, 0.4f));
            }
        }

        GameObject glow = new GameObject("First Scan Glow");
        glow.transform.SetParent(transform, false);
        glow.transform.localPosition = Vector3.up * 1.2f;
        Light light = glow.AddComponent<Light>();
        light.type = LightType.Point;
        light.color = new Color(0.35f, 1f, 0.45f);
        light.intensity = 3f;
        light.range = 5f;
        light.shadows = LightShadows.None;
    }

    [ContextMenu("Collect For Testing")]
    private void CollectForTesting()
    {
        Collect();
    }
}
