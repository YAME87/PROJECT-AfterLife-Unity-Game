using Afterlife.Interaction;
using Afterlife.Player;
using Afterlife.Scanning;
using UnityEngine;

[RequireComponent(typeof(Collider))]
public sealed class ResourceCollectible : MonoBehaviour, IScannable
{
    [SerializeField] private GameManager.ResourceRarity rarity =
        GameManager.ResourceRarity.Common;
    [SerializeField] private GameManager.RequiredResource requiredResource =
        GameManager.RequiredResource.None;

    private bool collected;
    private string sceneKey;

    public GameManager.ResourceRarity Rarity => rarity;
    public GameManager.RequiredResource RequiredResource => requiredResource;
    public bool IsCollected => collected;

    private void Awake()
    {
        sceneKey = GameManager.GetSceneObjectKey(transform);
    }

    // Collected before the last checkpoint: looks collected again, without paying out a second time.
    private void Start()
    {
        if (GameManager.IsObjectRemembered(sceneKey))
        {
            collected = true;
            ShowCollected();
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
            manager.currentState != GameManager.GameState.Playing ||
            !manager.CanCollect(requiredResource))
        {
            return;
        }

        collected = true;
        if (rarity == GameManager.ResourceRarity.OxygenCanister) GameManager.RememberUntilRetry(sceneKey);
        else GameManager.RememberObject(sceneKey);

        manager.CollectResource(rarity, requiredResource);
        ShowCollected();

        Debug.Log("Successfully scanned " + rarity + " resource: " + name, this);
    }

    private void ShowCollected()
    {
        // The scanned material and effect live on ScannerRevealTarget.
        if (TryGetComponent(out ScannerRevealTarget revealTarget))
        {
            revealTarget.MarkScanned();
        }

        if (rarity == GameManager.ResourceRarity.Tutorial) ShowTutorialPlantGlow();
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
