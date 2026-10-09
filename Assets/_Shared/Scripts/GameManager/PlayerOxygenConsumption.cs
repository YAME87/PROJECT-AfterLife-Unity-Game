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
        GetHazardEffects(out float hazardMultiplier, out float toxicityRate);
        float targetRate =
            gameManager.normalOxygenConsumptionRate * movementMultiplier * hazardMultiplier;

        gameManager.SetToxicityExposureRate(toxicityRate);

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
                toxicityPerSecond = Mathf.Max(0f, toxicityPerSecond)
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

    private void GetHazardEffects(out float highestMultiplier, out float toxicityRate)
    {
        highestMultiplier = 1f;
        toxicityRate = 0f;

        foreach (KeyValuePair<HazardousArea, HazardEffect> hazard in activeHazards)
        {
            if (hazard.Key != null)
            {
                highestMultiplier = Mathf.Max(highestMultiplier, hazard.Value.oxygenMultiplier);
                toxicityRate = Mathf.Max(toxicityRate, hazard.Value.toxicityPerSecond);
            }
        }
    }

    private void OnValidate()
    {
        runningMultiplier = Mathf.Max(1f, runningMultiplier);
    }
}
