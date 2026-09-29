using Afterlife.Interaction;
using Afterlife.Player;
using UnityEngine;

[RequireComponent(typeof(Collider))]
public sealed class ResourceCollectible : MonoBehaviour, IScannable
{
    [SerializeField] private GameManager.ResourceRarity rarity =
        GameManager.ResourceRarity.Common;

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
        if (collected || GameManager.Instance == null)
        {
            return;
        }

        collected = true;
        GameManager.Instance.CollectResource(rarity);
        CompleteScanVisual();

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

    [ContextMenu("Collect For Testing")]
    private void CollectForTesting()
    {
        Collect();
    }
}
