using System.Collections.Generic;
using Afterlife.Player;
using UnityEngine;

[DisallowMultipleComponent]
[RequireComponent(typeof(FirstPersonMovement))]
public sealed class PlayerOxygenConsumption : MonoBehaviour
{
    [SerializeField, Min(1f)] private float runningMultiplier = 2f;

    private readonly Dictionary<HazardousArea, float> activeHazards = new();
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
        float hazardMultiplier = GetHighestHazardMultiplier();
        float targetRate =
            gameManager.normalOxygenConsumptionRate * movementMultiplier * hazardMultiplier;

        if (!Mathf.Approximately(targetRate, lastAppliedRate))
        {
            gameManager.SetOxygenConsumptionRate(targetRate);
            lastAppliedRate = targetRate;
        }
    }

    public void EnterHazard(HazardousArea area, float multiplier)
    {
        if (area != null)
        {
            activeHazards[area] = Mathf.Max(1f, multiplier);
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

    private float GetHighestHazardMultiplier()
    {
        float highestMultiplier = 1f;

        foreach (KeyValuePair<HazardousArea, float> hazard in activeHazards)
        {
            if (hazard.Key != null)
            {
                highestMultiplier = Mathf.Max(highestMultiplier, hazard.Value);
            }
        }

        return highestMultiplier;
    }

    private void OnValidate()
    {
        runningMultiplier = Mathf.Max(1f, runningMultiplier);
    }
}
