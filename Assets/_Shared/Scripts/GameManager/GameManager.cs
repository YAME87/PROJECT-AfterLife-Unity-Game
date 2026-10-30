using System;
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
    public float currentToxicity;
    public float toxicityRecoveryRate = 2f;
    public float currentToxicityExposureRate;
    public HazardType currentHazardType;

    [Header("Retry")]
    [SerializeField, Min(0f)] private float retryMinimumOxygen = 20f;

    [Header("Forest Tutorial")]
    [SerializeField, Min(0f)] private float tutorialStartingOxygen = 15f;
    [SerializeField, Min(0f)] private float tutorialPlantOxygenReward = 30f;
    public bool IsTutorialOxygenPaused { get; private set; }
    public bool HasTutorialPlantBeenScanned { get; private set; }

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
    private const float OxygenCanisterReward = 15f;

    // The six named resources the GDD requires. None = any other pickup.
    public enum RequiredResource
    {
        None,
        AncientTechFragment,
        AlienFloraSample,
        MineralDeposit,
        Fossils,
        EnergyGenerator,
        EnvironmentalData
    }

    private int collectedResourceMask;

    // Every named resource except Environmental Data. Collecting all of these
    // reveals the tornado; Environmental Data, found at its centre, ends the mission.
    private const int SurveySampleMask =
        (1 << (int)RequiredResource.AncientTechFragment) |
        (1 << (int)RequiredResource.AlienFloraSample) |
        (1 << (int)RequiredResource.MineralDeposit) |
        (1 << (int)RequiredResource.Fossils) |
        (1 << (int)RequiredResource.EnergyGenerator);

    public bool AllSamplesReady { get; private set; }
    public event Action AllSamplesCollected;

    public bool HasCollected(RequiredResource resource)
    {
        return resource != RequiredResource.None &&
               (collectedResourceMask & (1 << (int)resource)) != 0;
    }

    // Environmental Data can only be taken once the other samples are in.
    public bool CanCollect(RequiredResource resource)
    {
        return resource != RequiredResource.EnvironmentalData || AllSamplesReady;
    }
    
    public enum ResourceRarity
    {
        Common,
        Rare, 
        Epic,
        Tutorial,
        OxygenCanister
    }

    //GameState
    public enum GameState
    {
        Playing,
        Paused,
        MissionComplete,
        Failed,
        Dialogue,
        Ending
    }

    public GameState currentState;
    public event Action MissionSurveyCompleted;

    private float timeScaleBeforePause = 1f;
    private bool deathEffectRequested;
    private int oxygenHoldCount;
    private static MissionProgress? pendingProgress;
    // Progress this scene was entered with; null when it began as a fresh run.
    private static MissionProgress? sceneEntryProgress;

    private struct MissionProgress
    {
        public float oxygen;
        public float toxicity;
        public int common;
        public int rare;
        public int epic;
        public int collectedMask;
    }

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
        if (filterEffect == null)
        {
            filterEffect = FindFirstObjectByType<FilterEffect>();
        }

        if (pendingProgress.HasValue)
        {
            MissionProgress progress = pendingProgress.Value;
            pendingProgress = null;
            // Remember what this scene started with, so Retry can replay it.
            sceneEntryProgress = progress;
            currentOxygen = Mathf.Clamp(progress.oxygen, 0f, maxOxygen);
            currentToxicity = Mathf.Clamp(progress.toxicity, 0f, maxOxygen - currentOxygen);
            currentCommonResourceCount = progress.common;
            currentRareResourceCount = progress.rare;
            currentEpicResourceCount = progress.epic;
            collectedResourceMask = progress.collectedMask;
            AllSamplesReady = (collectedResourceMask & SurveySampleMask) == SurveySampleMask;
        }
        else
        {
            // A fresh run: nothing carried over, so Retry also starts fresh.
            sceneEntryProgress = null;
            if (SceneManager.GetActiveScene().name == "scene_forest")
            {
                currentOxygen = Mathf.Clamp(tutorialStartingOxygen, 0f, maxOxygen);
                IsTutorialOxygenPaused = true;
            }
        }
    }

    private void Update()
    {
        if (currentState != GameState.Playing)
            return;

        if (IsTutorialOxygenPaused || oxygenHoldCount > 0)
            return;

        // Nothing drains while a conversation is on screen, however it was started.
        GameFlowController flow = GameFlowController.Instance;
        if (flow != null && flow.IsDialoguePlaying)
            return;

        float toxicityChange = (currentToxicityExposureRate > 0f
            ? currentToxicityExposureRate
            : -toxicityRecoveryRate) * Time.deltaTime;
        currentToxicity = Mathf.Clamp(currentToxicity + toxicityChange, 0f, maxOxygen);
        currentOxygen = Mathf.Min(currentOxygen, maxOxygen - currentToxicity);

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

        filterEffect.SetDead(deathEffectRequested || currentState == GameState.MissionComplete || currentOxygen <= 0f);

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

        if (amount > 0f)
        {
            // The first part fills empty space. Any overlap clears toxicity but
            // leaves that part of the bar empty, as described in the GDD.
            float freeSpace = Mathf.Max(0f, maxOxygen - currentOxygen - currentToxicity);
            float restoredOxygen = Mathf.Min(amount, freeSpace);
            currentOxygen += restoredOxygen;
            currentToxicity = Mathf.Max(0f, currentToxicity - (amount - restoredOxygen));
        }
        else
        {
            currentOxygen = Mathf.Max(0f, currentOxygen + amount);
        }

        if (currentOxygen <= 0f)
        {
            FailMission();
        }
    }

    public void CollectResource(ResourceRarity rarity, RequiredResource resource = RequiredResource.None)
    {
        if (currentState != GameState.Playing || !CanCollect(resource))
            return;
        if (resource != RequiredResource.None)
            collectedResourceMask |= 1 << (int)resource;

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
            case ResourceRarity.Tutorial:
                HasTutorialPlantBeenScanned = true;
                oxygenReward = tutorialPlantOxygenReward;
                break;
            case ResourceRarity.OxygenCanister:
                oxygenReward = OxygenCanisterReward;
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

        CheckSurveyProgress(resource);
    }

    // Freezes oxygen and toxicity while a system takes over the screen (e.g. a
    // caution prompt). Every HoldOxygen must be paired with ReleaseOxygen.
    public void HoldOxygen()
    {
        oxygenHoldCount++;
    }

    public void ReleaseOxygen()
    {
        oxygenHoldCount = Mathf.Max(0, oxygenHoldCount - 1);
    }

    public void LeaveTutorialZone()
    {
        if (!IsTutorialOxygenPaused) return;
        IsTutorialOxygenPaused = false;
        Debug.Log("Left the tutorial valley; oxygen consumption has started.", this);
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

    public void SetToxicityExposureRate(float rate, HazardType type = HazardType.Toxic)
    {
        currentToxicityExposureRate = Mathf.Max(0f, rate);
        currentHazardType = type;
    }

    public void LoadLevel(string sceneName)
    {
        if (currentState != GameState.Playing ||
            !Application.CanStreamedLevelBeLoaded(sceneName))
        {
            Debug.LogWarning("Cannot load gameplay scene: " + sceneName, this);
            return;
        }

        pendingProgress = new MissionProgress
        {
            oxygen = currentOxygen,
            toxicity = currentToxicity,
            common = currentCommonResourceCount,
            rare = currentRareResourceCount,
            epic = currentEpicResourceCount,
            collectedMask = collectedResourceMask
        };
        SceneManager.LoadScene(sceneName);
    }

    public static void ClearSavedProgress()
    {
        pendingProgress = null;
    }

    //Mission Progress Check
    private void CheckSurveyProgress(RequiredResource collected)
    {
        if (collected != RequiredResource.None && !AllSamplesReady)
        {
            string missing = "";
            foreach (RequiredResource sample in Enum.GetValues(typeof(RequiredResource)))
            {
                int bit = 1 << (int)sample;
                if ((SurveySampleMask & bit) != 0 && (collectedResourceMask & bit) == 0)
                    missing += sample + " ";
            }
            Debug.Log("Collected " + collected + " | Still missing before the tornado: " +
                      (missing.Length > 0 ? missing : "nothing"), this);
        }

        if (!AllSamplesReady && (collectedResourceMask & SurveySampleMask) == SurveySampleMask)
        {
            AllSamplesReady = true;
            AllSamplesCollected?.Invoke();
        }

        if (collected == RequiredResource.EnvironmentalData)
        {
            CompleteMission();
        }
    }

    private void CompleteMission()
    {
        if (currentState != GameState.Playing)
            return;

        currentState = GameState.Ending;
        Time.timeScale = 0f;
        if (MissionSurveyCompleted != null)
        {
            MissionSurveyCompleted.Invoke();
        }
        else
        {
            CompleteEnding();
        }
    }

    public void CompleteEnding()
    {
        if (currentState != GameState.Ending)
            return;

        currentState = GameState.MissionComplete;
        Debug.Log("Mission Complete!");
    }

    public void ShowDeathEffect()
    {
        deathEffectRequested = true;
    }

    public bool BeginDialogue()
    {
        if (currentState != GameState.Playing)
            return false;

        currentState = GameState.Dialogue;
        Time.timeScale = 0f;
        return true;
    }

    public void EndDialogue()
    {
        if (currentState != GameState.Dialogue)
            return;

        Time.timeScale = 1f;
        currentState = GameState.Playing;
    }

    // Instant death (falling out of the map, etc.), independent of the oxygen level.
    public void KillPlayer()
    {
        ShowDeathEffect();
        FailMission();
    }

    private void FailMission()
    {
        if (currentState != GameState.Playing)
            return;

        currentState = GameState.Failed;

        Debug.Log("Mission Failed.");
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

    // Retry after dying: reload this scene and restore the status it was entered
    // with (forest: tutorial start; desert: as it was at the cave entrance).
    // The desert restart never starts below retryMinimumOxygen, so a player who
    // entered almost out of air is not stuck in a death loop.
    public void RetryCurrentScene()
    {
        pendingProgress = sceneEntryProgress;
        if (pendingProgress.HasValue)
        {
            MissionProgress progress = pendingProgress.Value;
            progress.oxygen = Mathf.Max(progress.oxygen, retryMinimumOxygen);
            pendingProgress = progress;
        }

        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void RestartGame()
    {
        ClearSavedProgress();
        Time.timeScale = 1f;
        SceneManager.LoadScene("scene_forest");
    }

    //Reset game
    public void ResetGame()
    {
        RestartGame();
    }

    private void InitialiseGameState()
    {
        currentOxygen = Mathf.Max(0f, maxOxygen);
        currentToxicity = 0f;
        currentToxicityExposureRate = 0f;
        deathEffectRequested = false;
        currentOxygenConsumptionRate = Mathf.Max(0f, normalOxygenConsumptionRate);
        currentCommonResourceCount = 0;
        currentRareResourceCount = 0;
        currentEpicResourceCount = 0;
        collectedResourceMask = 0;
        AllSamplesReady = false;
        IsTutorialOxygenPaused = false;
        HasTutorialPlantBeenScanned = false;
        currentState = GameState.Playing;
        timeScaleBeforePause = 1f;
    }

    private void OnValidate()
    {
        maxOxygen = Mathf.Max(0f, maxOxygen);
        normalOxygenConsumptionRate = Mathf.Max(0f, normalOxygenConsumptionRate);
        toxicityRecoveryRate = Mathf.Max(0f, toxicityRecoveryRate);
        tutorialStartingOxygen = Mathf.Clamp(tutorialStartingOxygen, 0f, maxOxygen);
        tutorialPlantOxygenReward = Mathf.Max(0f, tutorialPlantOxygenReward);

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
