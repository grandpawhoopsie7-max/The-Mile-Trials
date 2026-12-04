
using UnityEngine;
using UnityEngine.Audio;
using System;
using System.Collections;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    // ==================================================
    // MIXER GROUPS
    // ==================================================

    [Header("Mixer Groups")]
    [SerializeField] private AudioMixerGroup musicGroup;
    [SerializeField] private AudioMixerGroup ambienceGroup;
    [SerializeField] private AudioMixerGroup sfxGroup;

    // ==================================================
    // AUDIO SOURCES
    // ==================================================

    [Header("Music Sources")]
    [SerializeField] private AudioSource musicSourceA;
    [SerializeField] private AudioSource musicSourceB;

    [Header("Ambience Sources")]
    [SerializeField] private AudioSource ambienceSourceA;
    [SerializeField] private AudioSource ambienceSourceB;

    [Header("SFX Sources")]
    [SerializeField] private AudioSource sfxSource;
    [SerializeField] private AudioSource runningLoopSource;

    // ==================================================
    // GAMEPLAY - MOVEMENT
    // ==================================================

    [Header("Gameplay - Movement")]
    [SerializeField] private AudioClip jumpSound;
    [SerializeField] private AudioClip landingSound;
    [SerializeField] private AudioClip collectSound;
    [SerializeField] private AudioClip hitSound;
    [SerializeField] private AudioClip runningSound;
    [SerializeField] private AudioClip tripSound;
    [SerializeField] private AudioClip slideSound;
    [SerializeField] private AudioClip staminaWarningSound;

    // ==================================================
    // GAMEPLAY - HAZARDS
    // ==================================================

    [Header("Gameplay - Hazards")]
    [SerializeField] private AudioClip hazardWarningSound;
    [SerializeField] private AudioClip nearMissSound;
    [SerializeField] private AudioClip aftershockWarningSound;
    [SerializeField] private AudioClip rockFallSound;
    [SerializeField] private AudioClip rockImpactSound;
    [SerializeField] private AudioClip parrotFlockSound;
    [SerializeField] private AudioClip parrotFlybySound;

    // ==================================================
    // GAMEPLAY - MILESTONES
    // ==================================================

    [Header("Gameplay - Milestones")]
    [SerializeField] private AudioClip mileStartSound;
    [SerializeField] private AudioClip mileClearSound;
    [SerializeField] private AudioClip victorySound;
    [SerializeField] private AudioClip bottlePickupSound;

    // ==================================================
    // GAMEPLAY - RECOVERY
    // ==================================================

    [Header("Gameplay - Recovery")]
    [SerializeField] private AudioClip recoveryAvailableSound;
    [SerializeField] private AudioClip recoverySound;
    [SerializeField] private AudioClip recoverySuccessSound;
    [SerializeField] private AudioClip recoveryRechargeSound;
    [SerializeField] private AudioClip recoveryDepletedSound;

    // ==================================================
    // MENU
    // ==================================================

    [Header("Main Menu - UI")]
    [SerializeField] private AudioClip menuHoverSound;
    [SerializeField] private AudioClip menuClickSound;
    [SerializeField] private AudioClip menuStartSound;
    [SerializeField] private AudioClip menuConfirmSound;
    [SerializeField] private AudioClip menuBackSound;
    [SerializeField] private AudioClip menuErrorSound;
    [SerializeField] private AudioClip settingsToggleSound;

    // ==================================================
    // CUTSCENES
    // ==================================================

    [Header("Cutscenes")]
    [SerializeField] private AudioClip newspaperAppearSound;
    [SerializeField] private AudioClip newspaperPageFlipSound;
    [SerializeField] private AudioClip dialogueTextSound;
    [SerializeField] private AudioClip dramaticRevealSound;
    [SerializeField] private AudioClip sceneTransitionSound;

    // ==================================================
    // HUD
    // ==================================================

    [Header("HUD - Gameplay UI")]
    [SerializeField] private AudioClip pauseOpenSound;
    [SerializeField] private AudioClip resumeSound;
    [SerializeField] private AudioClip restartConfirmSound;
    [SerializeField] private AudioClip quitConfirmSound;
    [SerializeField] private AudioClip invalidActionSound;
    [SerializeField] private AudioClip timerWarningSound;
    [SerializeField] private AudioClip scoreRevealSound;

    // ==================================================
    // AUDIO STATE
    // ==================================================

    private AudioSource activeMusic;
    private AudioSource inactiveMusic;

    private AudioSource activeAmbience;
    private AudioSource inactiveAmbience;

    private Coroutine musicTransition;
    private Coroutine ambienceTransition;

    // ==================================================
    // INITIALIZATION
    // ==================================================

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        ConfigureSource(musicSourceA, musicGroup);
        ConfigureSource(musicSourceB, musicGroup);

        ConfigureSource(ambienceSourceA, ambienceGroup);
        ConfigureSource(ambienceSourceB, ambienceGroup);

        ConfigureSource(sfxSource, sfxGroup);
        ConfigureSource(runningLoopSource, sfxGroup);

        activeMusic = musicSourceA;
        inactiveMusic = musicSourceB;

        activeAmbience = ambienceSourceA;
        inactiveAmbience = ambienceSourceB;

        if (runningLoopSource != null)
        {
            runningLoopSource.loop = true;
            runningLoopSource.clip = runningSound;
        }
    }

    private void ConfigureSource(
        AudioSource source,
        AudioMixerGroup mixerGroup)
    {
        if (source == null)
            return;

        source.playOnAwake = false;
        source.outputAudioMixerGroup = mixerGroup;
    }

    // ==================================================
    // GENERAL SFX
    // ==================================================

    public void PlaySFX(AudioClip clip, float volume = 1f)
    {
        if (clip == null || sfxSource == null)
            return;

        sfxSource.PlayOneShot(clip, Mathf.Clamp01(volume));
    }

    public void PlaySFXAndThen(
        AudioClip clip,
        Action callback,
        float volume = 1f)
    {
        if (clip == null || sfxSource == null)
        {
            callback?.Invoke();
            return;
        }

        PlaySFX(clip, volume);

        float pitch = Mathf.Max(
            Mathf.Abs(sfxSource.pitch),
            0.01f
        );

        float duration = clip.length / pitch;

        StartCoroutine(
            InvokeCallbackAfterRealtime(duration, callback)
        );
    }

    private IEnumerator InvokeCallbackAfterRealtime(
        float duration,
        Action callback)
    {
        yield return new WaitForSecondsRealtime(
            Mathf.Max(0f, duration)
        );

        callback?.Invoke();
    }

    // ==================================================
    // MOVEMENT
    // ==================================================

    public void PlayJump() => PlaySFX(jumpSound);

    public void PlayLanding() => PlaySFX(landingSound);

    public void PlayCollect() => PlaySFX(collectSound);

    public void PlayHit() => PlaySFX(hitSound);

    public void PlayTrip() => PlaySFX(tripSound);

    public void PlaySlide() => PlaySFX(slideSound);

    public void PlayStaminaWarning() => PlaySFX(staminaWarningSound);

    public void PlayRunningOneShot() => PlaySFX(runningSound);

    // ==================================================
    // RUNNING LOOP
    // ==================================================

    public void StartRunningLoop()
    {
        if (runningLoopSource == null || runningSound == null)
            return;

        if (runningLoopSource.isPlaying)
            return;

        runningLoopSource.clip = runningSound;
        runningLoopSource.loop = true;
        runningLoopSource.Play();
    }

    public void StopRunningLoop()
    {
        if (runningLoopSource != null)
            runningLoopSource.Stop();
    }

    // ==================================================
    // HAZARDS
    // ==================================================

    public void PlayHazardWarning() => PlaySFX(hazardWarningSound);

    public void PlayNearMiss() => PlaySFX(nearMissSound);

    public void PlayAftershockWarning() => PlaySFX(aftershockWarningSound);

    public void PlayRockFall() => PlaySFX(rockFallSound);

    public void PlayRockImpact() => PlaySFX(rockImpactSound);

    public void PlayParrotFlock() => PlaySFX(parrotFlockSound);

    public void PlayParrotFlyby() => PlaySFX(parrotFlybySound);

    // ==================================================
    // MILESTONES
    // ==================================================

    public void PlayMileStart() => PlaySFX(mileStartSound);

    public void PlayMileClear() => PlaySFX(mileClearSound);

    public void PlayVictory() => PlaySFX(victorySound);

    public void PlayBottlePickup() => PlaySFX(bottlePickupSound);

    // ==================================================
    // RECOVERY
    // ==================================================

    public void PlayRecoveryAvailable() => PlaySFX(recoveryAvailableSound);

    public void PlayRecovery() => PlaySFX(recoverySound);

    public void PlayRecoverySuccess() => PlaySFX(recoverySuccessSound);

    public void PlayRecoveryRecharge() => PlaySFX(recoveryRechargeSound);

    public void PlayRecoveryDepleted() => PlaySFX(recoveryDepletedSound);

    // ==================================================
    // MENU
    // ==================================================

    public void PlayMenuHover() => PlaySFX(menuHoverSound);

    public void PlayMenuClick() => PlaySFX(menuClickSound);

    public void PlayMenuStart() => PlaySFX(menuStartSound);

    public void PlayMenuConfirm() => PlaySFX(menuConfirmSound);

    public void PlayMenuBack() => PlaySFX(menuBackSound);

    public void PlayMenuError() => PlaySFX(menuErrorSound);

    public void PlaySettingsToggle() => PlaySFX(settingsToggleSound);

    // ==================================================
    // CUTSCENES
    // ==================================================

    public void PlayNewspaperAppear() => PlaySFX(newspaperAppearSound);

    public void PlayNewspaperPageFlip() => PlaySFX(newspaperPageFlipSound);

    public void PlayDialogueText() => PlaySFX(dialogueTextSound);

    public void PlayDramaticReveal() => PlaySFX(dramaticRevealSound);

    public void PlaySceneTransition() => PlaySFX(sceneTransitionSound);

    // ==================================================
    // HUD
    // ==================================================

    public void PlayPauseOpen() => PlaySFX(pauseOpenSound);

    public void PlayResume() => PlaySFX(resumeSound);

    public void PlayRestartConfirm() => PlaySFX(restartConfirmSound);

    public void PlayQuitConfirm() => PlaySFX(quitConfirmSound);

    public void PlayInvalidAction() => PlaySFX(invalidActionSound);

    public void PlayTimerWarning() => PlaySFX(timerWarningSound);

    public void PlayScoreReveal() => PlaySFX(scoreRevealSound);

    // ==================================================
    // MUSIC
    // ==================================================

    public void PlayMusic(
        AudioClip clip,
        float fadeDuration = 1f,
        bool loop = true)
    {
        if (clip == null)
            return;

        CancelMusicTransition();

        if (activeMusic == null || inactiveMusic == null)
        {
            Debug.LogWarning(
                "AudioManager: Both music AudioSources must be assigned.",
                this
            );
            return;
        }

        if (activeMusic.clip == clip && activeMusic.isPlaying)
            return;

        musicTransition = StartCoroutine(
            CrossfadeAudio(
                activeMusic,
                inactiveMusic,
                clip,
                fadeDuration,
                loop,
                true
            )
        );

        SwapMusicSources();
    }

    public void StopMusic(float fadeDuration = 1f)
    {
        CancelMusicTransition();

        musicTransition = StartCoroutine(
            FadeOutPair(
                activeMusic,
                inactiveMusic,
                fadeDuration,
                true
            )
        );
    }

    private void SwapMusicSources()
    {
        AudioSource temp = activeMusic;
        activeMusic = inactiveMusic;
        inactiveMusic = temp;
    }

    private void CancelMusicTransition()
    {
        if (musicTransition != null)
        {
            StopCoroutine(musicTransition);
            musicTransition = null;
        }
    }

    // ==================================================
    // AMBIENCE
    // ==================================================

    public void PlayAmbience(
        AudioClip clip,
        float fadeDuration = 1f,
        bool loop = true)
    {
        if (clip == null)
            return;

        CancelAmbienceTransition();

        if (activeAmbience == null || inactiveAmbience == null)
        {
            Debug.LogWarning(
                "AudioManager: Both ambience AudioSources must be assigned.",
                this
            );
            return;
        }

        if (activeAmbience.clip == clip && activeAmbience.isPlaying)
            return;

        ambienceTransition = StartCoroutine(
            CrossfadeAudio(
                activeAmbience,
                inactiveAmbience,
                clip,
                fadeDuration,
                loop,
                false
            )
        );

        SwapAmbienceSources();
    }

    public void StopAmbience(float fadeDuration = 1f)
    {
        CancelAmbienceTransition();

        ambienceTransition = StartCoroutine(
            FadeOutPair(
                activeAmbience,
                inactiveAmbience,
                fadeDuration,
                false
            )
        );
    }

    private void SwapAmbienceSources()
    {
        AudioSource temp = activeAmbience;
        activeAmbience = inactiveAmbience;
        inactiveAmbience = temp;
    }

    private void CancelAmbienceTransition()
    {
        if (ambienceTransition != null)
        {
            StopCoroutine(ambienceTransition);
            ambienceTransition = null;
        }
    }

    // ==================================================
    // CROSSFADE
    // ==================================================

    private IEnumerator CrossfadeAudio(
        AudioSource from,
        AudioSource to,
        AudioClip clip,
        float duration,
        bool loop,
        bool isMusic)
    {
        if (from == null || to == null || clip == null)
            yield break;

        // Reset the destination source before preparing the new clip.
        to.Stop();
        to.clip = clip;
        to.loop = loop;
        to.volume = 0f;
        to.Play();

        float startVolume = from.isPlaying ? from.volume : 0f;
        float elapsed = 0f;

        duration = Mathf.Max(0f, duration);

        if (duration <= 0f)
        {
            from.Stop();
            from.volume = 1f;
            to.volume = 1f;
        }
        else
        {
            while (elapsed < duration)
            {
                elapsed += Time.unscaledDeltaTime;

                float t = Mathf.Clamp01(elapsed / duration);

                from.volume = Mathf.Lerp(startVolume, 0f, t);
                to.volume = Mathf.Lerp(0f, 1f, t);

                yield return null;
            }

            from.Stop();
            from.volume = 1f;
            to.volume = 1f;
        }

        if (isMusic)
            musicTransition = null;
        else
            ambienceTransition = null;
    }

    // ==================================================
    // FADE OUT
    // ==================================================

    private IEnumerator FadeOutPair(
        AudioSource sourceA,
        AudioSource sourceB,
        float duration,
        bool isMusic)
    {
        float startA = sourceA != null && sourceA.isPlaying
            ? sourceA.volume
            : 0f;

        float startB = sourceB != null && sourceB.isPlaying
            ? sourceB.volume
            : 0f;

        duration = Mathf.Max(0f, duration);

        if (duration <= 0f)
        {
            StopAndResetSource(sourceA);
            StopAndResetSource(sourceB);
        }
        else
        {
            float elapsed = 0f;

            while (elapsed < duration)
            {
                elapsed += Time.unscaledDeltaTime;

                float t = Mathf.Clamp01(elapsed / duration);

                if (sourceA != null)
                    sourceA.volume = Mathf.Lerp(startA, 0f, t);

                if (sourceB != null)
                    sourceB.volume = Mathf.Lerp(startB, 0f, t);

                yield return null;
            }

            StopAndResetSource(sourceA);
            StopAndResetSource(sourceB);
        }

        if (isMusic)
            musicTransition = null;
        else
            ambienceTransition = null;
    }

    private void StopAndResetSource(AudioSource source)
    {
        if (source == null)
            return;

        source.Stop();
        source.volume = 1f;
    }

    // ==================================================
    // CLEANUP
    // ==================================================

    private void OnDestroy()
    {
        if (Instance == this)
        {
            CancelMusicTransition();
            CancelAmbienceTransition();

            Instance = null;
        }
    }
}
