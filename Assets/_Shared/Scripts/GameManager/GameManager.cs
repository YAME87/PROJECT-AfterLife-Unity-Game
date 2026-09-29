using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    //Oxygen
    public float maxOxygen = 60f;
    public float currentOxygen;
    public float normalOxygenConsumptionRate = 1f;
    public float currentOxygenConsumptionRate;

    [SerializeField] private FilterEffect filterEffect;

    //Resources
    public int currentCommonResourceCount = 0;
    public int currentRareResourceCount = 0;
    public int currentEpicResourceCount = 0;

    public int requiredCommonResourceAmount = 2;
    public int requiredRareResourceAmount = 2;
    public int requiredEpicResourceAmount = 2;

    public float commonOxygenReward = 30f;
    public float rareOxygenReward = 60f;
    public float epicOxygenReward = 90f;

    public enum ResourceRarity
    {
        Common,
        Rare, 
        Epic
    }

    //GameState
    public enum GameState
    {
        Playing,
        Paused,
        MissionComplete,
        Failed
    }

    public GameState currentState;

    private float timeScaleBeforePause = 1f;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        // A previous Pause/Failed/Ending screen may have left the global clock stopped.
        // Every fresh gameplay scene must always begin in a playable state.
        Time.timeScale = 1f;
    }

    private void Start()
    {
        InitialiseGameState();
    }

    private void Update()
    {
        if (currentState != GameState.Playing)
            return;

        currentOxygen = Mathf.Max(
            0f,
            currentOxygen - Time.deltaTime * currentOxygenConsumptionRate
        );

        if (currentOxygen <= 0)
        {
            FailMission();
        }
    }

    private void LateUpdate()
    {
        if (filterEffect == null)
            return;

        filterEffect.SetDead(currentOxygen <= 0f);

        filterEffect.SetState(
            currentOxygen < 10f ? FilterEffect.EffectState.Critical :
            currentOxygen < 15f ? FilterEffect.EffectState.Mild :
            FilterEffect.EffectState.Off
        );
    }

    public void AddOxygen(float amount)
    {
        if (currentState != GameState.Playing)
            return;

        currentOxygen = Mathf.Clamp(currentOxygen + amount, 0f, maxOxygen);

        if (currentOxygen <= 0f)
        {
            FailMission();
        }
    }

    public void CollectResource(ResourceRarity rarity)
    {
        if (currentState != GameState.Playing)
            return;

        float oxygenReward;

        switch (rarity)
        {
            case ResourceRarity.Common:
                currentCommonResourceCount++;
                oxygenReward = commonOxygenReward;
                break;
            case ResourceRarity.Rare:
                currentRareResourceCount++;
                oxygenReward = rareOxygenReward;
                break;
            case ResourceRarity.Epic:
                currentEpicResourceCount++;
                oxygenReward = epicOxygenReward;
                break;
            default:
                Debug.LogWarning("Unknown resource rarity: " + rarity);
                return;
        }

        AddOxygen(oxygenReward);

        Debug.Log("Collected " + rarity + " resource | Oxygen +" + oxygenReward +
                  " | Common: " + currentCommonResourceCount + "/" + requiredCommonResourceAmount +
                  " | Rare: " + currentRareResourceCount + "/" + requiredRareResourceAmount +
                  " | Epic: " + currentEpicResourceCount + "/" + requiredEpicResourceAmount);

        CheckMissionProgress();
    }

    //Hazadrous area
    public void SetOxygenConsumptionRate(float rate)
    {
        if (currentState != GameState.Playing)
            return;
        
        currentOxygenConsumptionRate = Mathf.Max(0f, rate);
        Debug.Log("Oxygen consumption rate changed to: " + currentOxygenConsumptionRate);
    }

    public void ResetOxygenConsumptionRate()
    {
        SetOxygenConsumptionRate(normalOxygenConsumptionRate);
    }

    //Mission Progress Check
    private void CheckMissionProgress()
    {
        bool commonRequirementMet = currentCommonResourceCount >= requiredCommonResourceAmount;
        bool rareRequirementMet = currentRareResourceCount >= requiredRareResourceAmount;
        bool epicRequirementMet = currentEpicResourceCount >= requiredEpicResourceAmount;

        if (commonRequirementMet && rareRequirementMet && epicRequirementMet)
        {
            CompleteMission();
        }
    }

    private void CompleteMission()
    {
        if (currentState != GameState.Playing)
            return;

        currentState = GameState.MissionComplete;

        Debug.Log("Mission Complete!");
    }

    private void FailMission()
    {
        if (currentState != GameState.Playing)
            return;

        currentState = GameState.Failed;

        Debug.Log("Mission Failed: Oxygen depleted.");
    }

    public void PauseGame()
    {
        if (currentState != GameState.Playing)
            return;

        timeScaleBeforePause = Time.timeScale > 0f ? Time.timeScale : 1f;
        currentState = GameState.Paused;
        Time.timeScale = 0f;

        Debug.Log("GAME PAUSED");
    }

    public void ResumeGame()
    {
        if (currentState != GameState.Paused)
            return;

        Time.timeScale = timeScaleBeforePause;
        currentState = GameState.Playing;

        Debug.Log("GAME RESUMED");
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    //Reset game
    public void ResetGame()
    {
        Time.timeScale = 1f;
        InitialiseGameState();

        Debug.Log("GAME RESET");
    }

    private void InitialiseGameState()
    {
        currentOxygen = Mathf.Max(0f, maxOxygen);
        currentOxygenConsumptionRate = Mathf.Max(0f, normalOxygenConsumptionRate);
        currentCommonResourceCount = 0;
        currentRareResourceCount = 0;
        currentEpicResourceCount = 0;
        currentState = GameState.Playing;
        timeScaleBeforePause = 1f;
    }

    private void OnValidate()
    {
        maxOxygen = Mathf.Max(0f, maxOxygen);
        normalOxygenConsumptionRate = Mathf.Max(0f, normalOxygenConsumptionRate);

        requiredCommonResourceAmount = Mathf.Max(0, requiredCommonResourceAmount);
        requiredRareResourceAmount = Mathf.Max(0, requiredRareResourceAmount);
        requiredEpicResourceAmount = Mathf.Max(0, requiredEpicResourceAmount);

        commonOxygenReward = Mathf.Max(0f, commonOxygenReward);
        rareOxygenReward = Mathf.Max(0f, rareOxygenReward);
        epicOxygenReward = Mathf.Max(0f, epicOxygenReward);
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }
}
