
using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

[DefaultExecutionOrder(-1)]
public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    private static int pendingStartingMile = 1;

    public static void SetStartingMileForNextLoad(int mileNumber)
    {
        pendingStartingMile = Mathf.Clamp(mileNumber, 1, 3);
    }

    [System.Serializable]
    public class MileSettings
    {
        public string mileName;

        [Min(1f)]
        public float durationSeconds = 150f;

        [Min(0f)]
        public float startingSpeed = 5f;

        [Min(0f)]
        public float speedIncreasePerSecond = 0.05f;

        [Min(0.1f)]
        public float minSpawnRate = 1.5f;

        [Min(0.1f)]
        public float maxSpawnRate = 2.5f;

        [Header("Jump Physics")]
        public float jumpForce = 8f;
        public float gravity = 24f;
    }

    [Header("Mile Configuration")]
    [SerializeField]
    private MileSettings[] miles =
    {
        new MileSettings
        {
            mileName = "MILE 1: HEAVY FOG",
            durationSeconds = 150f,
            startingSpeed = 3.5f,
            speedIncreasePerSecond = 0.015f,
            minSpawnRate = 2.0f,
            maxSpawnRate = 3.0f,
            jumpForce = 8f,
            gravity = 24f
        },

        new MileSettings
        {
            mileName = "MILE 2: THE JUNGLE",
            durationSeconds = 150f,
            startingSpeed = 5.0f,
            speedIncreasePerSecond = 0.04f,
            minSpawnRate = 1.3f,
            maxSpawnRate = 2.0f,
            jumpForce = 8f,
            gravity = 19.62f
        },

        new MileSettings
        {
            mileName = "MILE 3: THE FINAL SPRINT",
            durationSeconds = 150f,
            startingSpeed = 7.0f,
            speedIncreasePerSecond = 0.06f,
            minSpawnRate = 0.85f,
            maxSpawnRate = 1.4f,
            jumpForce = 8f,
            gravity = 19.62f
        }
    };

    [Header("Ending Scene Names")]
    [SerializeField] private string mile1EndingSceneName = "Mile1_End_Conversation";
    [SerializeField] private string mile2EndingSceneName = "Mile2_End_Conversation";
    [SerializeField] private string mile3EndingSceneName = "Mile3_End_Conversation";

    [Header("New HUD")]
    [SerializeField] private MileHUD mileHUD;

    [Header("Background Environments")]
    [SerializeField] private GameObject desertEnvironment;
    [SerializeField] private GameObject jungleEnvironment;

    [Min(0.1f)]
    [SerializeField] private float backgroundTransitionDuration = 2f;

    [Header("Mile Ambience")]
    [SerializeField] private AudioClip desertAmbience;
    [SerializeField] private AudioClip jungleAmbience;

    [Min(0f)]
    [SerializeField] private float ambienceFadeDuration = 2f;

    [Header("Finish Line")]
    [SerializeField] private GameObject finishLinePrefab;
    [SerializeField] private Transform finishLineSpawnPoint;

    [Min(0f)]
    [SerializeField] private float celebrationDuration = 1f;

    [Min(0f)]
    [SerializeField] private float lossAnimationDuration = 1f;

    [Header("Audio - Optional Local Overrides")]
    [SerializeField] private AudioClip mileStartSound;
    [SerializeField] private AudioClip finishLineSpawnSound;
    [SerializeField] private AudioClip finishLineCrossedSound;
    [SerializeField] private AudioClip mileTransitionSound;
    [SerializeField] private AudioClip runOverSound;
    [SerializeField] private AudioClip runCompleteSound;
    [SerializeField] private AudioClip retrySound;

    [Header("Existing UI")]
    [SerializeField] private TextMeshProUGUI scoreText;
    [SerializeField] private TextMeshProUGUI hiscoreText;
    [SerializeField] private TextMeshProUGUI gameOverText;
    [SerializeField] private Button retryButton;

    private Player player;
    private Spawner spawner;

    private float score;
    private float mileElapsed;
    private int currentMileIndex;

    private bool runEnded;
    private bool backgroundInitialized;
    private bool finishLineSpawned;
    private bool endSequenceStarted;
    private bool sceneTransitionStarted;

    private GameObject activeFinishLine;

    private Coroutine backgroundTransition;
    private Coroutine finishLineSequence;
    private Coroutine endRunSequence;

    public float gameSpeed { get; private set; }

    public float Score => score;

    public int CurrentMile => currentMileIndex + 1;

    public float MileTimeRemaining =>
        miles[currentMileIndex].durationSeconds - mileElapsed;

    public bool IsRunActive =>
        !runEnded && enabled;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }

    // Local clip takes priority; otherwise use the AudioManager's
    // matching centralized sound where one exists.
    private void PlaySound(AudioClip clip, Action<AudioManager> fallback = null)
    {
        AudioManager audioManager = AudioManager.Instance;

        if (clip != null)
        {
            if (audioManager != null)
                audioManager.PlaySFX(clip);

            return;
        }

        if (audioManager != null)
            fallback?.Invoke(audioManager);
    }

    private void PlayTransitionSoundThenLoad(
        AudioClip localClip,
        string sceneName)
    {
        AudioManager audioManager = AudioManager.Instance;

        if (localClip != null && audioManager != null)
        {
            audioManager.PlaySFXAndThen(
                localClip,
                () => SceneManager.LoadScene(sceneName)
            );
            return;
        }

        if (localClip != null)
        {
            SceneManager.LoadScene(sceneName);
            return;
        }

        if (audioManager != null)
            audioManager.PlaySceneTransition();

        StartCoroutine(LoadSceneAfterShortDelay(sceneName));
    }

    private IEnumerator LoadSceneAfterShortDelay(string sceneName)
    {
        yield return new WaitForSecondsRealtime(0.35f);
        SceneManager.LoadScene(sceneName);
    }

    private void Start()
    {
        player = FindObjectOfType<Player>();
        spawner = FindObjectOfType<Spawner>();

        if (mileHUD == null)
            mileHUD = FindObjectOfType<MileHUD>();

        NewGame();
    }

    public void NewGame()
    {
        StopAllGameSequences();

        if (activeFinishLine != null)
            Destroy(activeFinishLine);

        activeFinishLine = null;

        finishLineSpawned = false;
        endSequenceStarted = false;
        sceneTransitionStarted = false;
        backgroundInitialized = false;

        ClearObstacles();

        score = 0f;

        currentMileIndex = Mathf.Clamp(
            pendingStartingMile,
            1,
            miles.Length
        ) - 1;

        pendingStartingMile = 1;

        mileElapsed = 0f;
        runEnded = false;
        enabled = true;

        if (player != null)
            player.gameObject.SetActive(true);

        if (spawner != null)
        {
            spawner.gameObject.SetActive(true);
            spawner.enabled = true;
        }

        if (scoreText != null)
            scoreText.gameObject.SetActive(false);

        if (gameOverText != null)
            gameOverText.gameObject.SetActive(false);

        if (retryButton != null)
            retryButton.gameObject.SetActive(false);

        if (player != null)
            player.ResetStamina();

        ApplyCurrentMile();

        UpdateHiscore();
        UpdateHud();
    }

    private void StopAllGameSequences()
    {
        if (backgroundTransition != null)
        {
            StopCoroutine(backgroundTransition);
            backgroundTransition = null;
        }

        if (finishLineSequence != null)
        {
            StopCoroutine(finishLineSequence);
            finishLineSequence = null;
        }

        if (endRunSequence != null)
        {
            StopCoroutine(endRunSequence);
            endRunSequence = null;
        }
    }

    private void Update()
    {
        if (CutsceneManager.Instance != null &&
            CutsceneManager.Instance.IsPlaying)
            return;

        if (runEnded || finishLineSpawned)
            return;

        MileSettings mile = miles[currentMileIndex];

        mileElapsed += Time.deltaTime;

        gameSpeed +=
            mile.speedIncreasePerSecond * Time.deltaTime;

        score += gameSpeed * Time.deltaTime;

        if (mileElapsed >= mile.durationSeconds)
        {
            SpawnFinishLine();
            return;
        }

        UpdateHud();
    }

    private void SpawnFinishLine()
    {
        if (finishLinePrefab == null || finishLineSpawnPoint == null)
        {
            Debug.LogError(
                "GameManager: Assign the Finish Line Prefab and Spawn Point.",
                this
            );

            finishLineSpawned = true;
            return;
        }

        finishLineSpawned = true;

        if (spawner != null)
            spawner.enabled = false;

        ClearObstacles();

        activeFinishLine = Instantiate(
            finishLinePrefab,
            finishLineSpawnPoint.position,
            finishLineSpawnPoint.rotation
        );

        if (activeFinishLine != null)
            PlaySound(finishLineSpawnSound);
    }

    public void FinishLineCrossed()
    {
        if (!finishLineSpawned || runEnded || endSequenceStarted)
            return;

        endSequenceStarted = true;

        PlaySound(
            finishLineCrossedSound,
            audioManager => audioManager.PlayMileClear()
        );

        finishLineSequence =
            StartCoroutine(FinishLineSequence());
    }

    private IEnumerator FinishLineSequence()
    {
        if (player != null)
            player.PlayCelebration();

        float waitDuration = Mathf.Max(
            celebrationDuration,
            finishLineCrossedSound != null
                ? finishLineCrossedSound.length
                : 0f
        );

        yield return new WaitForSecondsRealtime(waitDuration);

        if (activeFinishLine != null)
            Destroy(activeFinishLine);

        activeFinishLine = null;
        finishLineSequence = null;

        LoadEndingSceneForCurrentMile();
    }

    private void LoadEndingSceneForCurrentMile()
    {
        if (sceneTransitionStarted)
            return;

        string endingSceneName;

        switch (CurrentMile)
        {
            case 1:
                endingSceneName = mile1EndingSceneName;
                SetStartingMileForNextLoad(2);
                break;

            case 2:
                endingSceneName = mile2EndingSceneName;
                SetStartingMileForNextLoad(3);
                break;

            case 3:
                endingSceneName = mile3EndingSceneName;
                break;

            default:
                Debug.LogError(
                    "GameManager: No ending scene configured for Mile " +
                    CurrentMile,
                    this
                );
                return;
        }

        if (string.IsNullOrWhiteSpace(endingSceneName))
        {
            Debug.LogError(
                "GameManager: Ending scene name is empty for Mile " +
                CurrentMile,
                this
            );
            return;
        }

        sceneTransitionStarted = true;

        PlayTransitionSoundThenLoad(
            mileTransitionSound,
            endingSceneName
        );
    }

    private void ApplyCurrentMile(bool isRetry = false)
    {
        MileSettings mile = miles[currentMileIndex];

        gameSpeed = mile.startingSpeed;

        if (isRetry)
        {
            PlaySound(
                retrySound,
                audioManager => audioManager.PlayRestartConfirm()
            );
        }
        else
        {
            PlaySound(
                mileStartSound,
                audioManager => audioManager.PlayMileStart()
            );
        }

        if (player != null)
        {
            player.jumpForce = mile.jumpForce;
            player.gravity = mile.gravity;

            player.SetEmergencyChargeCapacity(CurrentMile);
        }

        if (spawner != null)
        {
            spawner.SetSpawnRates(
                mile.minSpawnRate,
                mile.maxSpawnRate
            );
        }

        ApplyBackgroundForCurrentMile();
        ApplyAmbienceForCurrentMile();
    }

    // Mile 1 and Mile 3 use desert ambience.
    // Mile 2 uses jungle ambience.
    private void ApplyAmbienceForCurrentMile()
    {
        AudioManager audioManager = AudioManager.Instance;

        if (audioManager == null)
        {
            Debug.LogWarning(
                "GameManager: Cannot change ambience because AudioManager was not found.",
                this
            );
            return;
        }

        AudioClip targetAmbience =
            CurrentMile == 2 ? jungleAmbience : desertAmbience;

        if (targetAmbience != null)
        {
            audioManager.PlayAmbience(
                targetAmbience,
                ambienceFadeDuration,
                true
            );
        }
        else
        {
            Debug.LogWarning(
                "GameManager: No ambience clip assigned for Mile " +
                CurrentMile,
                this
            );

            audioManager.StopAmbience(ambienceFadeDuration);
        }
    }

    private void ApplyBackgroundForCurrentMile()
    {
        GameObject targetEnvironment =
            CurrentMile == 2 ? jungleEnvironment : desertEnvironment;

        GameObject otherEnvironment =
            CurrentMile == 2 ? desertEnvironment : jungleEnvironment;

        if (!backgroundInitialized)
        {
            SetEnvironmentAlpha(targetEnvironment, 1f);

            if (targetEnvironment != null)
                targetEnvironment.SetActive(true);

            if (otherEnvironment != null)
            {
                SetEnvironmentAlpha(otherEnvironment, 0f);
                otherEnvironment.SetActive(false);
            }

            backgroundInitialized = true;
            return;
        }

        if (backgroundTransition != null)
            StopCoroutine(backgroundTransition);

        backgroundTransition = StartCoroutine(
            CrossfadeEnvironments(
                otherEnvironment,
                targetEnvironment
            )
        );
    }

    private IEnumerator CrossfadeEnvironments(
        GameObject outgoingEnvironment,
        GameObject incomingEnvironment)
    {
        if (incomingEnvironment != null)
        {
            incomingEnvironment.SetActive(true);
            SetEnvironmentAlpha(incomingEnvironment, 0f);
        }

        if (outgoingEnvironment != null)
            SetEnvironmentAlpha(outgoingEnvironment, 1f);

        float elapsed = 0f;
        float duration =
            Mathf.Max(0.1f, backgroundTransitionDuration);

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;

            float progress =
                Mathf.Clamp01(elapsed / duration);

            if (outgoingEnvironment != null)
                SetEnvironmentAlpha(
                    outgoingEnvironment,
                    1f - progress
                );

            if (incomingEnvironment != null)
                SetEnvironmentAlpha(
                    incomingEnvironment,
                    progress
                );

            yield return null;
        }

        if (outgoingEnvironment != null)
        {
            SetEnvironmentAlpha(outgoingEnvironment, 0f);
            outgoingEnvironment.SetActive(false);
        }

        if (incomingEnvironment != null)
            SetEnvironmentAlpha(incomingEnvironment, 1f);

        backgroundTransition = null;
    }

    private void SetEnvironmentAlpha(
        GameObject environment,
        float alpha)
    {
        if (environment == null)
            return;

        SpriteRenderer[] renderers =
            environment.GetComponentsInChildren<SpriteRenderer>(true);

        foreach (SpriteRenderer spriteRenderer in renderers)
        {
            Color color = spriteRenderer.color;
            color.a = alpha;
            spriteRenderer.color = color;
        }
    }

    private void AdvanceMile()
    {
        ClearObstacles();

        currentMileIndex++;

        if (currentMileIndex >= miles.Length)
        {
            CompleteRun();
            return;
        }

        mileElapsed = 0f;

        if (player != null)
        {
            player.ResetStaminaForNewMile();
            player.ResetAnimationForRun();
        }

        if (spawner != null)
            spawner.enabled = true;

        ApplyCurrentMile();
        UpdateHud();
    }

    private void UpdateHud()
    {
        if (mileHUD == null)
            return;

        mileHUD.SetLevel(miles[currentMileIndex].mileName);
        mileHUD.SetTimer(MileTimeRemaining);

        if (player != null)
        {
            mileHUD.SetStamina(
                player.CurrentStamina,
                player.MaxStamina
            );
        }
    }

    public void UpdateStaminaHud(
        float currentStamina,
        float maxStamina)
    {
        if (mileHUD != null)
        {
            mileHUD.SetStamina(
                currentStamina,
                maxStamina
            );
        }
    }

    private void ClearObstacles()
    {
        foreach (Obstacle obstacle in FindObjectsOfType<Obstacle>())
            Destroy(obstacle.gameObject);

        foreach (EmergencyRecoveryPickup pickup in
            FindObjectsOfType<EmergencyRecoveryPickup>())
            Destroy(pickup.gameObject);

        foreach (WaterBottle bottle in FindObjectsOfType<WaterBottle>())
            Destroy(bottle.gameObject);
    }

    public void GameOver()
    {
        if (runEnded)
            return;

        runEnded = true;
        gameSpeed = 0f;
        PlaySound(runOverSound);

        if (endRunSequence != null)
            StopCoroutine(endRunSequence);

        endRunSequence =
            StartCoroutine(EndRunSequence("RUN OVER", true));
    }

    private void CompleteRun()
    {
        if (runEnded)
            return;

        runEnded = true;
        gameSpeed = 0f;

        PlaySound(
            runCompleteSound,
            audioManager => audioManager.PlayVictory()
        );

        if (endRunSequence != null)
            StopCoroutine(endRunSequence);

        endRunSequence = StartCoroutine(
            EndRunSequence(
                "THE MILE TRIALS\nCOMPLETE!",
                false
            )
        );
    }

    private IEnumerator EndRunSequence(
        string message,
        bool playLossAnimation)
    {
        if (spawner != null)
            spawner.gameObject.SetActive(false);

        if (playLossAnimation && player != null)
        {
            player.PlayLoss();
            yield return new WaitForSeconds(lossAnimationDuration);
        }

        if (player != null)
            player.gameObject.SetActive(false);

        if (gameOverText != null)
        {
            gameOverText.text = message;
            gameOverText.gameObject.SetActive(true);
        }

        if (retryButton != null)
            retryButton.gameObject.SetActive(true);

        UpdateHiscore();

        endRunSequence = null;
    }

    private void UpdateHiscore()
    {
        float hiscore =
            PlayerPrefs.GetFloat("hiscore", 0f);

        if (score > hiscore)
        {
            hiscore = score;
            PlayerPrefs.SetFloat("hiscore", hiscore);
        }

        if (hiscoreText != null)
        {
            hiscoreText.text =
                "BEST DISTANCE: " +
                Mathf.FloorToInt(hiscore).ToString("D5");
        }
    }

    public void RetryCurrentMile()
    {
        StopAllGameSequences();

        Time.timeScale = 1f;

        if (activeFinishLine != null)
            Destroy(activeFinishLine);

        activeFinishLine = null;

        finishLineSpawned = false;
        endSequenceStarted = false;
        sceneTransitionStarted = false;
        runEnded = false;
        mileElapsed = 0f;

        ClearObstacles();

        if (player != null)
        {
            player.gameObject.SetActive(true);
            player.ResetForMileRetry(CurrentMile);
            player.ResetAnimationForRun();
        }

        if (spawner != null)
        {
            spawner.gameObject.SetActive(true);
            spawner.enabled = true;
        }

        if (gameOverText != null)
            gameOverText.gameObject.SetActive(false);

        if (retryButton != null)
            retryButton.gameObject.SetActive(false);

        ApplyCurrentMile(true);
        UpdateHud();
    }
}
