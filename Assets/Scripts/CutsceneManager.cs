
using UnityEngine;
using UnityEngine.Playables;
using System;

public class CutsceneManager : MonoBehaviour
{
    public static CutsceneManager Instance { get; private set; }

    [Header("Cutscene Directors")]
    [SerializeField] private PlayableDirector beforeMile1Newspaper;
    [SerializeField] private PlayableDirector beforeMile1Conversation;

    [Header("Audio - Optional Local Overrides")]
    [SerializeField] private AudioClip cutsceneStartSound;
    [SerializeField] private AudioClip cutsceneEndSound;
    [SerializeField] private AudioClip cutsceneSkipSound;

    private PlayableDirector activeDirector;
    private Action onCutsceneFinished;
    private bool isPlaying;
    private float previousTimeScale = 1f;

    public bool IsPlaying => isPlaying;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    private void OnDisable()
    {
        CleanupActiveCutscene(true, false);
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }

    public void PlayBeforeMile1(Action onFinished)
    {
        PlaySequence(beforeMile1Newspaper, () =>
        {
            PlaySequence(beforeMile1Conversation, onFinished);
        });
    }

    public void PlaySequence(
        PlayableDirector director,
        Action onFinished = null)
    {
        if (isPlaying)
        {
            Debug.LogWarning(
                "CutsceneManager: A cutscene is already playing."
            );
            return;
        }

        if (director == null)
        {
            Debug.LogWarning(
                "CutsceneManager: No Timeline Director assigned."
            );

            onFinished?.Invoke();
            return;
        }

        activeDirector = director;
        onCutsceneFinished = onFinished;
        isPlaying = true;

        previousTimeScale = Time.timeScale;
        Time.timeScale = 0f;

        activeDirector.timeUpdateMode =
            DirectorUpdateMode.UnscaledGameTime;

        activeDirector.stopped += HandleDirectorStopped;
        activeDirector.time = 0;

        PlaySound(
            cutsceneStartSound,
            audioManager => audioManager.PlayNewspaperAppear()
        );

        activeDirector.Play();
    }

    public void SkipCutscene()
    {
        if (!isPlaying)
            return;

        PlaySound(
            cutsceneSkipSound,
            audioManager => audioManager.PlaySceneTransition()
        );

        CleanupActiveCutscene(true, true);
    }

    private void HandleDirectorStopped(PlayableDirector director)
    {
        if (!isPlaying || director != activeDirector)
            return;

        PlaySound(
            cutsceneEndSound,
            audioManager => audioManager.PlaySceneTransition()
        );

        CleanupActiveCutscene(false, true);
    }

    private void CleanupActiveCutscene(
        bool stopDirector,
        bool invokeCallback)
    {
        if (!isPlaying && activeDirector == null)
            return;

        PlayableDirector directorToStop = activeDirector;
        Action callback = onCutsceneFinished;

        activeDirector = null;
        onCutsceneFinished = null;
        isPlaying = false;

        if (directorToStop != null)
        {
            directorToStop.stopped -= HandleDirectorStopped;

            if (stopDirector)
                directorToStop.Stop();
        }

        Time.timeScale = previousTimeScale;

        if (invokeCallback)
            callback?.Invoke();
    }

    // Local clip override first; otherwise centralized AudioManager.
    private void PlaySound(
        AudioClip clip,
        Action<AudioManager> fallback = null,
        float volume = 1f)
    {
        AudioManager audioManager = AudioManager.Instance;

        if (clip != null)
        {
            if (audioManager != null)
                audioManager.PlaySFX(clip, volume);

            return;
        }

        if (audioManager != null)
            fallback?.Invoke(audioManager);
    }
}
