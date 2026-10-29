using System.Collections.Generic;
using Afterlife.Player;
using UnityEngine;

[DisallowMultipleComponent]
[RequireComponent(typeof(FirstPersonMovement))]
public sealed class PlayerOxygenConsumption : MonoBehaviour
{
    [SerializeField, Min(1f)] private float runningMultiplier = 2f;

    private struct HazardEffect
    {
        public float oxygenMultiplier;
        public float toxicityPerSecond;
        public HazardType type;
    }

    private readonly Dictionary<HazardousArea, HazardEffect> activeHazards = new();
    private FirstPersonMovement movement;
    private float lastAppliedRate = -1f;

    private void Awake()
    {
        movement = GetComponent<FirstPersonMovement>();
    }

    private void Update()
    {
        GameManager gameManager = GameManager.Instance;
        if (gameManager == null)
        {
            return;
        }

        if (gameManager.currentState != GameManager.GameState.Playing)
        {
            lastAppliedRate = -1f;
            return;
        }

        float movementMultiplier = movement.IsRunning ? runningMultiplier : 1f;
        GetHazardEffects(out float hazardMultiplier, out float toxicityRate, out HazardType hazardType);
        float targetRate =
            gameManager.normalOxygenConsumptionRate * movementMultiplier * hazardMultiplier;

        gameManager.SetToxicityExposureRate(toxicityRate, hazardType);

        if (!Mathf.Approximately(targetRate, lastAppliedRate))
        {
            gameManager.SetOxygenConsumptionRate(targetRate);
            lastAppliedRate = targetRate;
        }
    }

    public void EnterHazard(HazardousArea area, float multiplier, float toxicityPerSecond)
    {
        if (area != null)
        {
            activeHazards[area] = new HazardEffect
            {
                oxygenMultiplier = Mathf.Max(1f, multiplier),
                toxicityPerSecond = Mathf.Max(0f, toxicityPerSecond),
                type = area.Type
            };
            lastAppliedRate = -1f;
        }
    }

    public void ExitHazard(HazardousArea area)
    {
        if (area != null && activeHazards.Remove(area))
        {
            lastAppliedRate = -1f;
        }
    }

    // The strongest area wins; its type is what the HUD shows.
    private void GetHazardEffects(out float highestMultiplier, out float toxicityRate, out HazardType type)
    {
        highestMultiplier = 1f;
        toxicityRate = 0f;
        type = HazardType.Toxic;

        foreach (KeyValuePair<HazardousArea, HazardEffect> hazard in activeHazards)
        {
            if (hazard.Key != null)
            {
                highestMultiplier = Mathf.Max(highestMultiplier, hazard.Value.oxygenMultiplier);
                if (hazard.Value.toxicityPerSecond > toxicityRate)
                {
                    toxicityRate = hazard.Value.toxicityPerSecond;
                    type = hazard.Value.type;
                }
            }
        }
    }

    private void OnValidate()
    {
        runningMultiplier = Mathf.Max(1f, runningMultiplier);
    }
}
