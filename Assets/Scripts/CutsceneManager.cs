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
        if (director == null)
        {
            Debug.LogWarning("CutsceneManager: No Timeline Director assigned.");
            onFinished?.Invoke();
            return;
        }

        if (isPlaying)
        {
            Debug.LogWarning("CutsceneManager: A cutscene is already playing.");
            return;
        }

        activeDirector = director;
        onCutsceneFinished = onFinished;
        isPlaying = true;

        previousTimeScale = Time.timeScale;
        Time.timeScale = 0f;

        // Timeline continues while gameplay is paused.
        activeDirector.timeUpdateMode = DirectorUpdateMode.UnscaledGameTime;
        activeDirector.stopped += HandleDirectorStopped;
        activeDirector.time = 0;
        activeDirector.Play();
    }

    public void SkipCutscene()
    {
        if (!isPlaying)
            return;

        FinishCutscene();
    }

    private void HandleDirectorStopped(PlayableDirector director)
    {
        if (director != activeDirector)
            return;

        FinishCutscene();
    }

    private void FinishCutscene()
    {
        if (!isPlaying)
            return;

        PlayableDirector finishedDirector = activeDirector;

        if (finishedDirector != null)
        {
            finishedDirector.stopped -= HandleDirectorStopped;
            finishedDirector.Stop();
        }

        activeDirector = null;
        isPlaying = false;

        Time.timeScale = previousTimeScale;

        Action callback = onCutsceneFinished;
        onCutsceneFinished = null;
        callback?.Invoke();
    }
}