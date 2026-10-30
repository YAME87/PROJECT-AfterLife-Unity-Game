using Charles.UI;
using UnityEngine;

// Drives the oxygen bar in the gameplay HUD. The bar and its icons are laid out in the
// HUD prefab; this feeds the bar the current oxygen and toxicity, and colours the
// toxicity part by the kind of hazard that caused it.
public sealed class KingsHudController : MonoBehaviour
{
    [SerializeField] private HudStatusBarGraphic statusBar;
    [SerializeField] private Color toxicColor = new Color32(64, 212, 64, 255);
    [SerializeField] private Color fireColor = new Color32(255, 106, 42, 255);

    private HazardType shownType = HazardType.Toxic;
    private bool typeApplied;

    private void Start()
    {
        if (statusBar == null)
        {
            Debug.LogError("KingsHudController needs its Status Bar assigned.", this);
            enabled = false;
        }
    }

    private void Update()
    {
        GameManager gameManager = GameManager.Instance;
        if (gameManager == null || gameManager.maxOxygen <= 0f)
        {
            return;
        }

        statusBar.Progress = gameManager.currentOxygen / gameManager.maxOxygen;
        statusBar.Toxicity = gameManager.currentToxicity / gameManager.maxOxygen;

        // Keep the last hazard's colour while its toxicity is still draining away.
        HazardType type = shownType;
        if (gameManager.currentToxicityExposureRate > 0f)
        {
            type = gameManager.currentHazardType;
        }
        else if (gameManager.currentToxicity <= 0f)
        {
            type = HazardType.Toxic;
        }

        if (!typeApplied || type != shownType)
        {
            shownType = type;
            typeApplied = true;
            statusBar.ToxicityColor = type == HazardType.Fire ? fireColor : toxicColor;
        }
    }
}
