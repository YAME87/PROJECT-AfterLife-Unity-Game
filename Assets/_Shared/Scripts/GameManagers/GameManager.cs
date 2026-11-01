using System;
using System.Collections.Generic;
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
    [SerializeField, Min(0f)] private float retryMinimumOxygen = 30f;

    [Header("Forest Tutorial")]
    [SerializeField, Min(0f)] private float tutorialStartingOxygen = 15f;
    [SerializeField, Min(0f)] private float tutorialPlantOxygenReward = 30f;
    public bool IsTutorialOxygenPaused { get; private set; }
    public bool HasTutorialPlantBeenScanned { get; private set; }
    // True when this scene continues a run (a retry or a level change) rather than starting one.
    public bool HasCarriedProgress { get; private set; }

    // The one definition of low oxygen, shared by the camera filter, blur and warning sounds.
    private const float LowOxygenLevel = 15f;
    private const float CriticalOxygenLevel = 10f;
    public bool IsOxygenLow => currentOxygen < LowOxygenLevel;
    public bool IsOxygenCritical => currentOxygen < CriticalOxygenLevel;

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
    // Scene objects already used this run (pickups, one-time dialogue), so a retry can skip them.
    private static readonly HashSet<string> rememberedObjects = new HashSet<string>();
    // The part of rememberedObjects a retry undoes: oxygen canisters used since the last checkpoint.
    private static readonly HashSet<string> objectsSinceCheckpoint = new HashSet<string>();
    // What a retry returns to: the last scanned resource, or how this level was entered.
    private MissionProgress checkpoint;
    private CharacterController playerBody;
    private Vector3 lastGroundedPosition;

    private struct MissionProgress
    {
        public float oxygen;
        public float toxicity;
        public int common;
        public int rare;
        public int epic;
        public int collectedMask;
        public bool tutorialPlantScanned;
        public bool hasRespawnPoint;
        public Vector3 respawnPosition;
        public float respawnYaw;
    }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        HasCarriedProgress = pendingProgress.HasValue;
        if (!HasCarriedProgress)
        {
            rememberedObjects.Clear();
            objectsSinceCheckpoint.Clear();
        }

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

        playerBody = FindFirstObjectByType<CharacterController>();

        if (pendingProgress.HasValue)
        {
            MissionProgress progress = pendingProgress.Value;
            pendingProgress = null;
            currentOxygen = Mathf.Clamp(progress.oxygen, 0f, maxOxygen);
            currentToxicity = Mathf.Clamp(progress.toxicity, 0f, maxOxygen - currentOxygen);
            currentCommonResourceCount = progress.common;
            currentRareResourceCount = progress.rare;
            currentEpicResourceCount = progress.epic;
            collectedResourceMask = progress.collectedMask;
            AllSamplesReady = (collectedResourceMask & SurveySampleMask) == SurveySampleMask;
            HasTutorialPlantBeenScanned = progress.tutorialPlantScanned;
            checkpoint = progress;
            if (progress.hasRespawnPoint)
            {
                MovePlayerToRespawnPoint(progress);
            }
        }
        else
        {
            if (SceneManager.GetActiveScene().name == "scene_forest")
            {
                currentOxygen = Mathf.Clamp(tutorialStartingOxygen, 0f, maxOxygen);
                IsTutorialOxygenPaused = true;
            }

            checkpoint = CaptureProgress();
        }

        if (playerBody != null)
        {
            lastGroundedPosition = playerBody.transform.position;
        }
    }

    private void MovePlayerToRespawnPoint(MissionProgress progress)
    {
        if (playerBody == null)
            return;

        // A CharacterController ignores direct position changes while enabled.
        playerBody.enabled = false;
        playerBody.transform.SetPositionAndRotation(
            progress.respawnPosition,
            Quaternion.Euler(0f, progress.respawnYaw, 0f));
        playerBody.enabled = true;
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
        // A scan can happen mid-jump, so checkpoints use the last solid ground instead.
        if (playerBody != null && playerBody.isGrounded)
        {
            lastGroundedPosition = playerBody.transform.position;
        }

        if (filterEffect == null)
            return;

        filterEffect.SetDead(deathEffectRequested || currentState == GameState.MissionComplete || currentOxygen <= 0f);

        filterEffect.SetState(
            IsOxygenCritical ? FilterEffect.EffectState.Critical :
            IsOxygenLow ? FilterEffect.EffectState.Mild :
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

        // Canisters only add a little air, so saving on one could lock in a nearly empty bar.
        if (rarity != ResourceRarity.OxygenCanister)
        {
            SaveCheckpoint();
        }
    }

    private void SaveCheckpoint()
    {
        checkpoint = CaptureProgress();
        if (playerBody != null)
        {
            checkpoint.hasRespawnPoint = true;
            checkpoint.respawnPosition = lastGroundedPosition;
            checkpoint.respawnYaw = playerBody.transform.eulerAngles.y;
        }

        objectsSinceCheckpoint.Clear();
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

        pendingProgress = CaptureProgress();
        SceneManager.LoadScene(sceneName);
    }

    public static void ClearSavedProgress()
    {
        pendingProgress = null;
        rememberedObjects.Clear();
        objectsSinceCheckpoint.Clear();
    }

    public static void RememberObject(string key)
    {
        rememberedObjects.Add(key);
    }

    // Remembered like any other object, but comes back if the player dies before the next checkpoint.
    public static void RememberUntilRetry(string key)
    {
        rememberedObjects.Add(key);
        objectsSinceCheckpoint.Add(key);
    }

    public static bool IsObjectRemembered(string key)
    {
        return rememberedObjects.Contains(key);
    }

    // Identifies a scene object across reloads of the same scene. Sibling indexes
    // keep same-named objects apart.
    public static string GetSceneObjectKey(Transform target)
    {
        string path = target.GetSiblingIndex() + ":" + target.name;
        for (Transform parent = target.parent; parent != null; parent = parent.parent)
        {
            path = parent.GetSiblingIndex() + ":" + parent.name + "/" + path;
        }

        return target.gameObject.scene.name + "/" + path;
    }

    private MissionProgress CaptureProgress()
    {
        return new MissionProgress
        {
            oxygen = currentOxygen,
            toxicity = currentToxicity,
            common = currentCommonResourceCount,
            rare = currentRareResourceCount,
            epic = currentEpicResourceCount,
            collectedMask = collectedResourceMask,
            tutorialPlantScanned = HasTutorialPlantBeenScanned
        };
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

    // Retry after dying: back to the last checkpoint's position and world state.
    // Toxicity clears and retryMinimumOxygen applies, so the player cannot be stuck
    // repeating a checkpoint that was saved with too little air.
    public void RetryCurrentScene()
    {
        // Nothing scanned yet in a new run, so the tutorial has not been passed: replay it.
        if (!HasCarriedProgress && !checkpoint.hasRespawnPoint)
        {
            ClearSavedProgress();
        }
        else
        {
            MissionProgress progress = checkpoint;
            progress.oxygen = Mathf.Max(progress.oxygen, retryMinimumOxygen);
            progress.toxicity = 0f;
            pendingProgress = progress;

            rememberedObjects.ExceptWith(objectsSinceCheckpoint);
            objectsSinceCheckpoint.Clear();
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
