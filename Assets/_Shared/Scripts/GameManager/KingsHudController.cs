using Kings.UI;
using UnityEngine;

[RequireComponent(typeof(HudPanel))]
public sealed class KingsHudController : MonoBehaviour
{
    private HudPanel hud;
    private int lastCommonCount = -1;
    private int lastRareCount = -1;
    private int lastEpicCount = -1;
    private GameManager.GameState? lastState;
    private bool lastHazardActive;
    private bool lastTutorialPaused;
    private bool lastTutorialScanned;

    private void Awake()
    {
        hud = GetComponent<HudPanel>();
    }

    private void Update()
    {
        GameManager gameManager = GameManager.Instance;
        if (gameManager == null)
        {
            return;
        }

        float oxygenProgress = gameManager.maxOxygen > 0f
            ? gameManager.currentOxygen / gameManager.maxOxygen
            : 0f;

        hud.SetProgress(oxygenProgress);
        hud.SetToxicityProgress(gameManager.maxOxygen > 0f
            ? gameManager.currentToxicity / gameManager.maxOxygen
            : 0f);
        hud.SetRemainingSeconds(gameManager.currentOxygen);

        if (lastCommonCount != gameManager.currentCommonResourceCount ||
            lastRareCount != gameManager.currentRareResourceCount ||
            lastEpicCount != gameManager.currentEpicResourceCount)
        {
            RefreshResourceChecklist(gameManager);
            lastCommonCount = gameManager.currentCommonResourceCount;
            lastRareCount = gameManager.currentRareResourceCount;
            lastEpicCount = gameManager.currentEpicResourceCount;
        }

        bool hazardActive = gameManager.currentToxicityExposureRate > 0f;
        if (lastState != gameManager.currentState || lastHazardActive != hazardActive ||
            lastTutorialPaused != gameManager.IsTutorialOxygenPaused ||
            lastTutorialScanned != gameManager.HasTutorialPlantBeenScanned)
        {
            RefreshInformation(gameManager.currentState);
            lastState = gameManager.currentState;
            lastHazardActive = hazardActive;
            lastTutorialPaused = gameManager.IsTutorialOxygenPaused;
            lastTutorialScanned = gameManager.HasTutorialPlantBeenScanned;
        }
    }

    private void RefreshResourceChecklist(GameManager gameManager)
    {
        hud.SetChecklistItem(0, "MINERAL DEPOSIT",
            gameManager.HasCollected(GameManager.RequiredResource.MineralDeposit));
        hud.SetChecklistItem(1, "FOSSILS",
            gameManager.HasCollected(GameManager.RequiredResource.Fossils));
        hud.SetChecklistItem(2, "ANCIENT TECH FRAGMENT",
            gameManager.HasCollected(GameManager.RequiredResource.AncientTechFragment));
        hud.SetChecklistItem(3, "ALIEN FLORA SAMPLE",
            gameManager.HasCollected(GameManager.RequiredResource.AlienFloraSample));
        hud.SetChecklistItem(4, "ENERGY GENERATOR",
            gameManager.HasCollected(GameManager.RequiredResource.EnergyGenerator));
        hud.SetChecklistItem(5, "ENVIRONMENTAL DATA",
            gameManager.HasCollected(GameManager.RequiredResource.EnvironmentalData));
    }

    private void RefreshInformation(GameManager.GameState state)
    {
        switch (state)
        {
            case GameManager.GameState.Playing:
                if (GameManager.Instance != null && GameManager.Instance.IsTutorialOxygenPaused)
                    hud.SetInformation("TUTORIAL", GameManager.Instance.HasTutorialPlantBeenScanned
                        ? "Oxygen restored. The timer starts when you leave the valley"
                        : "The valley is safe. Scan the first plant for oxygen; the timer starts when you leave");
                else if (GameManager.Instance != null && GameManager.Instance.currentToxicityExposureRate > 0f)
                    hud.SetInformation("TOXIC REGION", "Toxicity is rising; leave the fog");
                else
                    hud.SetInformation("INFORMATION", "Scan any two Common, two Rare and two Epic samples");
                break;
            case GameManager.GameState.Paused:
                hud.SetInformation("MISSION PAUSED", "Resume when ready");
                break;
            case GameManager.GameState.MissionComplete:
                hud.SetInformation("SURVEY COMPLETE", "Return to the landing site");
                break;
            case GameManager.GameState.Failed:
                hud.SetInformation("OXYGEN DEPLETED", "Mission failed");
                break;
        }
    }
}
