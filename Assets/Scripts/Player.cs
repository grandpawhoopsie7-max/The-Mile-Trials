
using System;
using UnityEngine;
using TMPro;

[RequireComponent(typeof(CharacterController))]
public class Player : MonoBehaviour
{
    private CharacterController character;
    private Animator animator;
    private Vector3 direction;

    [Header("Movement")]
    public float jumpForce = 8f;
    public float gravity = 9.81f * 2f;

    [Header("Jump Keys")]
    public KeyCode jumpKey1 = KeyCode.W;
    public KeyCode jumpKey2 = KeyCode.UpArrow;
    public KeyCode jumpKey3 = KeyCode.Space;

    [Header("Slide")]
    public KeyCode slideKey1 = KeyCode.S;
    public KeyCode slideKey2 = KeyCode.DownArrow;
    [Min(0.1f)] public float slideHeight = 1f;
    [Min(0.1f)] public float slideDuration = 2f;
    [Min(0f)] public float slideCooldownDuration = 1f;

    private float standingHeight;
    private Vector3 standingCenter;
    private float slideTimer;
    private float slideCooldownTimer;
    private bool isSliding;

    [Header("Stamina")]
    [Min(0f)] public float maxStamina = 100f;
    [Min(0f)] public float runningDrainPerSecond = 0.08f;
    [Min(0f)] public float jumpStaminaCost = 6f;
    [Min(0f)] public float waterBottleRestore = 25f;

    [Header("Animation")]
    [Tooltip("Optional. If empty, the Animator on this GameObject will be used.")]
    [SerializeField] private Animator animatorOverride;

    [Tooltip("Stamina percentage at or below which Ester uses the low-stamina run.")]
    [Range(0f, 1f)]
    [SerializeField] private float lowStaminaAnimationThreshold = 0.25f;

    private bool animationLocked;
    private bool isCelebrating;
    private string currentAnimationState;

    [Header("Audio - Optional Local Overrides")]
    public AudioClip jumpSound;
    public AudioClip slideSound;
    public AudioClip landingSound;
    public AudioClip runningFootstepSound;
    public AudioClip waterBottlePickupSound;
    public AudioClip emergencyRechargeSound;
    public AudioClip emergencyActivationSound;
    public AudioClip emergencySuccessSound;
    public AudioClip tripSound;

    [Tooltip("Time between individual running footstep sounds.")]
    [Min(0.1f)]
    public float runningFootstepInterval = 0.42f;

    private float runningFootstepTimer;

    [Header("Break Free QTE")]
    public BreakFreeQTE breakFreeQTE;

    [Header("Emergency Recovery")]
    [Range(0.01f, 1f)]
    public float emergencyActivationThreshold = 0.25f;

    [Min(0f)]
    public float emergencyStaminaRestore = 25f;

    public KeyCode emergencyRecoveryKey = KeyCode.E;

    [Tooltip("The full panel shown when Emergency Recovery is ready.")]
    public GameObject emergencyPromptPanel;

    [Tooltip("The TMP text inside the Emergency Recovery panel.")]
    public TMP_Text emergencyPromptText;

    [Header("Emergency Charge Marker")]
    public UnityEngine.UI.Image emergencyChargeMarker;

    [Tooltip("TMP text beside the marker showing charges, for example 1/3.")]
    public TMP_Text emergencyChargeCountText;

    private float currentStamina;
    private bool isTripping;
    private bool emergencyQTEActive;

    private int emergencyCharges = 1;
    private int emergencyChargeCapacity = 1;

    public float CurrentStamina => currentStamina;
    public float MaxStamina => maxStamina;
    public bool HasEmergencyCharge => emergencyCharges > 0;
    public int EmergencyCharges => emergencyCharges;
    public int EmergencyChargeCapacity => emergencyChargeCapacity;

    private void Awake()
    {
        character = GetComponent<CharacterController>();

        animator = animatorOverride != null
            ? animatorOverride
            : GetComponentInChildren<Animator>();

        standingHeight = character.height;
        standingCenter = character.center;
        currentStamina = maxStamina;
    }

    private void OnEnable()
    {
        direction = Vector3.zero;
        isTripping = false;
        emergencyQTEActive = false;

        animationLocked = false;
        isCelebrating = false;
        currentAnimationState = "";

        runningFootstepTimer = 0f;

        SetSliding(false);
        slideTimer = 0f;
        slideCooldownTimer = 0f;

        UpdateEmergencyPrompt();
        UpdateEmergencyChargeMarker();
    }

    private void OnDisable()
    {
        SetSliding(false);
        slideTimer = 0f;
        slideCooldownTimer = 0f;
        runningFootstepTimer = 0f;

        StopRunningLoop();

        if (emergencyPromptPanel != null)
            emergencyPromptPanel.SetActive(false);
        else if (emergencyPromptText != null)
            emergencyPromptText.gameObject.SetActive(false);
    }

    // Local clip override first; otherwise use the centralized AudioManager.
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

    // Called when starting a completely new run.
    public void ResetStamina()
    {
        currentStamina = maxStamina;
        isTripping = false;
        emergencyQTEActive = false;

        emergencyChargeCapacity = 1;
        emergencyCharges = 1;

        animationLocked = false;
        isCelebrating = false;
        currentAnimationState = "";

        runningFootstepTimer = 0f;

        StopRunningLoop();

        SetSliding(false);
        slideTimer = 0f;
        slideCooldownTimer = 0f;

        UpdateEmergencyPrompt();

        if (GameManager.Instance != null)
        {
            GameManager.Instance.UpdateStaminaHud(
                currentStamina,
                maxStamina
            );
        }

        UpdateEmergencyChargeMarker();
    }

    // Called when advancing to the next mile.
    // Restores stamina without changing the number of charges.
    public void ResetStaminaForNewMile()
    {
        currentStamina = maxStamina;
        runningFootstepTimer = 0f;

        if (GameManager.Instance != null)
        {
            GameManager.Instance.UpdateStaminaHud(
                currentStamina,
                maxStamina
            );
        }

        UpdateEmergencyPrompt();
    }

    // Sets the current mile's charge capacity while preserving existing charges.
    public void SetEmergencyChargeCapacity(int newCapacity)
    {
        emergencyChargeCapacity = Mathf.Max(1, newCapacity);

        emergencyCharges = Mathf.Clamp(
            emergencyCharges,
            0,
            emergencyChargeCapacity
        );

        UpdateEmergencyPrompt();
        UpdateEmergencyChargeMarker();
    }

    private void Update()
    {
        GameManager manager = GameManager.Instance;

        if (manager == null || !manager.IsRunActive ||
            isTripping || emergencyQTEActive)
        {
            runningFootstepTimer = 0f;
            StopRunningLoop();
            return;
        }

        // During the finish-line celebration, ignore input but keep gravity active.
        if (animationLocked)
        {
            runningFootstepTimer = 0f;
            StopRunningLoop();

            if (isCelebrating)
            {
                direction += gravity * Time.deltaTime * Vector3.down;
                character.Move(direction * Time.deltaTime);
            }

            return;
        }

        if (slideCooldownTimer > 0f)
        {
            slideCooldownTimer = Mathf.Max(
                0f,
                slideCooldownTimer - Time.deltaTime
            );
        }

        UpdateEmergencyPrompt();

        // Activate Emergency Recovery when stamina is low enough.
        if (HasEmergencyCharge &&
            currentStamina <= maxStamina * emergencyActivationThreshold &&
            Input.GetKeyDown(emergencyRecoveryKey))
        {
            BeginEmergencyRecovery();
            return;
        }

        currentStamina = Mathf.Max(
            0f,
            currentStamina - runningDrainPerSecond * Time.deltaTime
        );

        if (currentStamina <= 0f)
        {
            BeginTrip(true);
            return;
        }

        direction += gravity * Time.deltaTime * Vector3.down;

        if (character.isGrounded)
        {
            direction = Vector3.down;

            if (isSliding)
            {
                slideTimer -= Time.deltaTime;

                if (slideTimer <= 0f)
                    EndSlide();
            }
            else
            {
                bool slidePressed =
                    Input.GetKeyDown(slideKey1) ||
                    Input.GetKeyDown(slideKey2);

                if (slidePressed && slideCooldownTimer <= 0f)
                {
                    SetSliding(true);

                    StopRunningLoop();

                    PlaySound(
                        slideSound,
                        audioManager => audioManager.PlaySlide()
                    );

                    slideTimer = slideDuration;
                }
            }

            bool jumpPressed =
                Input.GetKeyDown(jumpKey1) ||
                Input.GetKeyDown(jumpKey2) ||
                Input.GetKeyDown(jumpKey3);

            if (!isSliding && jumpPressed &&
                currentStamina >= jumpStaminaCost)
            {
                currentStamina -= jumpStaminaCost;

                StopRunningLoop();

                direction = Vector3.up * jumpForce;

                PlaySound(
                    jumpSound,
                    audioManager => audioManager.PlayJump()
                );
            }
        }
        else
        {
            if (isSliding)
                EndSlide();

            StopRunningLoop();
        }

        bool wasGrounded = character.isGrounded;

        character.Move(direction * Time.deltaTime);

        if (!wasGrounded && character.isGrounded)
        {
            PlaySound(
                landingSound,
                audioManager => audioManager.PlayLanding()
            );

            runningFootstepTimer = 0f;
        }

        UpdateMovementAnimation();
        UpdateRunningFootsteps();

        manager.UpdateStaminaHud(currentStamina, maxStamina);
        UpdateEmergencyPrompt();
    }

    private void UpdateRunningFootsteps()
    {
        if (!character.isGrounded ||
            isSliding ||
            animationLocked)
        {
            runningFootstepTimer = 0f;
            StopRunningLoop();
            return;
        }

        // If a local footstep clip exists, use timed individual footsteps.
        if (runningFootstepSound != null)
        {
            StopRunningLoop();

            runningFootstepTimer += Time.deltaTime;

            if (runningFootstepTimer >= runningFootstepInterval)
            {
                PlaySound(runningFootstepSound);
                runningFootstepTimer = 0f;
            }
        }
        else
        {
            // Otherwise use AudioManager's centralized running loop.
            runningFootstepTimer = 0f;

            if (AudioManager.Instance != null)
                AudioManager.Instance.StartRunningLoop();
        }
    }

    private void UpdateMovementAnimation()
    {
        if (animator == null || animationLocked)
            return;

        if (isSliding)
        {
            PlayAnimation("Ester_Slide");
            return;
        }

        if (!character.isGrounded)
        {
            PlayAnimation("Ester_Jump");
            return;
        }

        bool lowStamina =
            maxStamina > 0f &&
            currentStamina <= maxStamina * lowStaminaAnimationThreshold;

        if (lowStamina)
            PlayAnimation("Ester_LowStaminaRun");
        else
            PlayAnimation("Ester_Run");
    }

    private void PlayAnimation(string stateName)
    {
        if (animator == null || currentAnimationState == stateName)
            return;

        animator.Play(stateName, 0, 0f);
        currentAnimationState = stateName;
    }

    public void PlayCelebration()
    {
        SetSliding(false);
        slideTimer = 0f;
        slideCooldownTimer = 0f;
        runningFootstepTimer = 0f;

        StopRunningLoop();

        animationLocked = true;
        isCelebrating = true;

        PlayAnimation("Ester_Celebration");
    }

    public void PlayLoss()
    {
        StopRunningLoop();

        animationLocked = true;
        isCelebrating = false;
        runningFootstepTimer = 0f;

        PlayAnimation("Ester_Loss");
    }

    public void ResetAnimationForRun()
    {
        StopRunningLoop();

        animationLocked = false;
        isCelebrating = false;
        currentAnimationState = "";
        runningFootstepTimer = 0f;
    }

    private void StopRunningLoop()
    {
        if (AudioManager.Instance != null)
            AudioManager.Instance.StopRunningLoop();
    }

    private void EndSlide()
    {
        SetSliding(false);
        slideTimer = 0f;
        slideCooldownTimer = slideCooldownDuration;
    }

    private void SetSliding(bool shouldSlide)
    {
        if (character == null || isSliding == shouldSlide)
            return;

        isSliding = shouldSlide;

        if (isSliding)
        {
            float newHeight = Mathf.Clamp(
                slideHeight,
                0.1f,
                standingHeight
            );

            character.height = newHeight;
            character.center = standingCenter +
                Vector3.up * ((newHeight - standingHeight) / 2f);
        }
        else
        {
            character.height = standingHeight;
            character.center = standingCenter;
        }
    }

    private void BeginTrip(bool exhaustion)
    {
        if (isTripping)
            return;

        SetSliding(false);
        slideTimer = 0f;
        slideCooldownTimer = 0f;
        runningFootstepTimer = 0f;

        StopRunningLoop();

        isTripping = true;
        direction = Vector3.zero;

        PlaySound(
            tripSound,
            audioManager => audioManager.PlayTrip()
        );

        UpdateEmergencyPrompt();

        if (breakFreeQTE != null)
        {
            breakFreeQTE.StartQTE(exhaustion);
        }
        else
        {
            Debug.LogError(
                "Break Free QTE is not assigned on the Player!"
            );

            isTripping = false;
        }
    }

    private void BeginEmergencyRecovery()
    {
        if (!HasEmergencyCharge || breakFreeQTE == null)
            return;

        SetSliding(false);
        slideTimer = 0f;
        slideCooldownTimer = 0f;
        runningFootstepTimer = 0f;

        StopRunningLoop();

        emergencyCharges--;
        emergencyQTEActive = true;
        direction = Vector3.zero;

        PlaySound(
            emergencyActivationSound,
            audioManager => audioManager.PlayRecovery()
        );

        UpdateEmergencyPrompt();
        UpdateEmergencyChargeMarker();

        breakFreeQTE.StartEmergencyQTE();
    }

    public void FinishEmergencyRecovery(bool succeeded)
    {
        emergencyQTEActive = false;

        if (succeeded)
        {
            PlaySound(
                emergencySuccessSound,
                audioManager => audioManager.PlayRecoverySuccess()
            );

            RecoverFromTrip(emergencyStaminaRestore);
        }
        else
        {
            direction = Vector3.zero;
            UpdateEmergencyPrompt();
        }
    }

    public void RechargeEmergencyRecovery()
    {
        if (emergencyCharges >= emergencyChargeCapacity)
            return;

        emergencyCharges++;

        PlaySound(
            emergencyRechargeSound,
            audioManager => audioManager.PlayRecoveryRecharge()
        );

        UpdateEmergencyPrompt();
        UpdateEmergencyChargeMarker();

        Debug.Log("Emergency Recovery recharged!");
    }

    private void UpdateEmergencyPrompt()
    {
        bool canActivate =
            HasEmergencyCharge &&
            currentStamina <= maxStamina * emergencyActivationThreshold &&
            !isTripping &&
            !emergencyQTEActive;

        if (emergencyPromptPanel != null)
            emergencyPromptPanel.SetActive(canActivate);
        else if (emergencyPromptText != null)
            emergencyPromptText.gameObject.SetActive(canActivate);

        if (emergencyPromptText != null && canActivate)
        {
            emergencyPromptText.text =
                "EMERGENCY RECOVERY READY (" +
                emergencyCharges + "/" + emergencyChargeCapacity +
                ")\n[E] PRESS TO ACTIVATE";
        }
    }

    public void RecoverFromTrip(float staminaRestore)
    {
        SetSliding(false);
        slideTimer = 0f;
        slideCooldownTimer = 0f;

        currentStamina = Mathf.Clamp(
            currentStamina + staminaRestore,
            0f,
            maxStamina
        );

        isTripping = false;
        emergencyQTEActive = false;
        direction = Vector3.zero;

        if (GameManager.Instance != null)
        {
            GameManager.Instance.UpdateStaminaHud(
                currentStamina,
                maxStamina
            );
        }

        UpdateEmergencyPrompt();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("WaterBottle"))
        {
            currentStamina = Mathf.Min(
                maxStamina,
                currentStamina + waterBottleRestore
            );

            PlaySound(
                waterBottlePickupSound,
                audioManager => audioManager.PlayBottlePickup()
            );

            Destroy(other.gameObject);

            if (GameManager.Instance != null)
            {
                GameManager.Instance.UpdateStaminaHud(
                    currentStamina,
                    maxStamina
                );
            }

            UpdateEmergencyPrompt();
            return;
        }

        EmergencyRecoveryPickup recoveryPickup =
            other.GetComponent<EmergencyRecoveryPickup>();

        if (recoveryPickup != null)
        {
            RechargeEmergencyRecovery();
            Destroy(other.gameObject);
            return;
        }

        if (other.CompareTag("Obstacle"))
        {
            StopRunningLoop();

            if (GameManager.Instance != null)
                GameManager.Instance.GameOver();
        }
    }

    private void UpdateEmergencyChargeMarker()
    {
        if (emergencyChargeMarker != null)
        {
            emergencyChargeMarker.color = HasEmergencyCharge
                ? Color.white
                : Color.gray;
        }

        if (emergencyChargeCountText != null)
        {
            emergencyChargeCountText.text =
                emergencyCharges + "/" + emergencyChargeCapacity;
        }
    }

    // Called when retrying the current mile.
    // Starts with full stamina, the mile's charge capacity, and exactly 1 charge.
    public void ResetForMileRetry(int chargeCapacity)
    {
        if (breakFreeQTE != null)
            breakFreeQTE.CancelAndReset();

        StopRunningLoop();

        currentStamina = maxStamina;
        emergencyChargeCapacity = Mathf.Max(1, chargeCapacity);
        emergencyCharges = 1;

        direction = Vector3.zero;
        isTripping = false;
        emergencyQTEActive = false;

        animationLocked = false;
        isCelebrating = false;
        currentAnimationState = "";

        runningFootstepTimer = 0f;

        SetSliding(false);
        slideTimer = 0f;
        slideCooldownTimer = 0f;

        if (character != null)
        {
            character.enabled = false;
            character.enabled = true;
        }

        UpdateEmergencyPrompt();
        UpdateEmergencyChargeMarker();

        if (GameManager.Instance != null)
        {
            GameManager.Instance.UpdateStaminaHud(
                currentStamina,
                maxStamina
            );
        }
    }
}
