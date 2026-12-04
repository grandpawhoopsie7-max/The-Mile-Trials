
using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseMenuController : MonoBehaviour
{
    [Header("Pause Menu")]
    public GameObject pausePanel;

    [Header("Scene")]
    public string mainMenuSceneName = "MainMenu";

    [Header("Audio - Optional Local Overrides")]
    [SerializeField] private AudioClip pauseSound;
    [SerializeField] private AudioClip resumeSound;
    [SerializeField] private AudioClip restartSound;
    [SerializeField] private AudioClip mainMenuSound;

    private bool isPaused;

    private void Start()
    {
        if (pausePanel != null)
            pausePanel.SetActive(false);

        isPaused = false;
        Time.timeScale = 1f;
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape) ||
            Input.GetKeyDown(KeyCode.P))
        {
            TogglePause();
        }
    }

    public void TogglePause()
    {
        if (!isPaused && Time.timeScale == 0f)
            return;

        if (isPaused)
            Resume();
        else
            Pause();
    }

    public void Pause()
    {
        if (isPaused)
            return;

        isPaused = true;

        if (pausePanel != null)
            pausePanel.SetActive(true);

        Time.timeScale = 0f;

        PlaySound(
            pauseSound,
            audioManager => audioManager.PlayPauseOpen()
        );
    }

    public void Resume()
    {
        if (!isPaused)
            return;

        isPaused = false;

        if (pausePanel != null)
            pausePanel.SetActive(false);

        Time.timeScale = 1f;

        PlaySound(
            resumeSound,
            audioManager => audioManager.PlayResume()
        );
    }

    public void RestartRun()
    {
        PlaySound(
            restartSound,
            audioManager => audioManager.PlayRestartConfirm()
        );

        Time.timeScale = 1f;

        if (pausePanel != null)
            pausePanel.SetActive(false);

        isPaused = false;

        GameManager manager = GameManager.Instance;

        if (manager != null)
            manager.NewGame();
        else
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void ReturnToMainMenu()
    {
        PlaySound(
            mainMenuSound,
            audioManager => audioManager.PlayMenuBack()
        );

        Time.timeScale = 1f;
        SceneManager.LoadScene(mainMenuSceneName);
    }

    // Local clip override first; otherwise centralized AudioManager.
    private void PlaySound(
        AudioClip clip,
        System.Action<AudioManager> fallback = null,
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
