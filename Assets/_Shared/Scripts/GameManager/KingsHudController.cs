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
        hud.SetChecklistItem(0, "COMMON SAMPLE 1", gameManager.currentCommonResourceCount >= 1);
        hud.SetChecklistItem(1, "COMMON SAMPLE 2", gameManager.currentCommonResourceCount >= 2);
        hud.SetChecklistItem(2, "RARE SAMPLE 1", gameManager.currentRareResourceCount >= 1);
        hud.SetChecklistItem(3, "RARE SAMPLE 2", gameManager.currentRareResourceCount >= 2);
        hud.SetChecklistItem(4, "EPIC SAMPLE 1", gameManager.currentEpicResourceCount >= 1);
        hud.SetChecklistItem(5, "EPIC SAMPLE 2", gameManager.currentEpicResourceCount >= 2);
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
