using Kings.UI;
using UnityEngine;

[RequireComponent(typeof(HudPanel))]
public sealed class KingsHudController : MonoBehaviour
{
    private HudPanel hud;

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
    }
}
