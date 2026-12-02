using System;
using UnityEngine;
using UnityEngine.Playables;

public class CutsceneManager : MonoBehaviour
{
    public static CutsceneManager Instance { get; private set; }

    [Header("Cutscene Directors")]
    [SerializeField] private PlayableDirector beforeMile1Newspaper;
    [SerializeField] private PlayableDirector beforeMile1Conversation;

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
        CleanupActiveCutscene(stopDirector: true, invokeCallback: false);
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

    public void PlaySequence(PlayableDirector director, Action onFinished = null)
    {
        if (isPlaying)
        {
            Debug.LogWarning(
                "CutsceneManager: A cutscene is already playing. " +
                "The requested cutscene was not started."
            );
            return;
        }

        if (director == null)
        {
            Debug.LogWarning("CutsceneManager: No Timeline Director assigned.");
            onFinished?.Invoke();
            return;
        }

        activeDirector = director;
        onCutsceneFinished = onFinished;
        isPlaying = true;

        previousTimeScale = Time.timeScale;
        Time.timeScale = 0f;

        // Timeline can continue while gameplay is paused.
        activeDirector.timeUpdateMode = DirectorUpdateMode.UnscaledGameTime;
        activeDirector.stopped += HandleDirectorStopped;
        activeDirector.time = 0;

        activeDirector.Play();
    }

    public void SkipCutscene()
    {
        if (!isPlaying)
            return;

        CleanupActiveCutscene(stopDirector: true, invokeCallback: true);
    }

    private void HandleDirectorStopped(PlayableDirector director)
    {
        if (!isPlaying || director != activeDirector)
            return;

        CleanupActiveCutscene(stopDirector: false, invokeCallback: true);
    }

    private void CleanupActiveCutscene(bool stopDirector, bool invokeCallback)
    {
        if (!isPlaying && activeDirector == null)
            return;

        PlayableDirector directorToStop = activeDirector;
        Action callback = onCutsceneFinished;

        // Clear state before Stop(), since Stop can raise the stopped event.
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
}