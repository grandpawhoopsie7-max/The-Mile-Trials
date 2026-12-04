
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuController : MonoBehaviour
{
    [Header("Menu Panels")]
    public GameObject optionsPanel;
    public GameObject creditsPanel;
    public GameObject tutorialPanel;

    [Header("Scene Settings")]
    public string gameSceneName = "NewspaperCutscene";

    [Header("Audio - Optional Overrides")]
    [Tooltip("If assigned, this overrides the AudioManager menu click sound.")]
    [SerializeField] private AudioClip buttonSound;

    [Tooltip("If assigned, this overrides the AudioManager menu start sound.")]
    [SerializeField] private AudioClip startGameSound;

    [Tooltip("If assigned, this overrides the AudioManager quit confirmation sound.")]
    [SerializeField] private AudioClip exitSound;

    private void Start()
    {
        SetPanel(optionsPanel, false);
        SetPanel(creditsPanel, false);
        SetPanel(tutorialPanel, false);
    }

    // --------------------------------------------------
    // MENU NAVIGATION
    // --------------------------------------------------

    public void StartGame()
    {
        if (startGameSound != null)
        {
            PlaySound(startGameSound);
        }
        else if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayMenuStart();
        }

        SceneManager.LoadScene(gameSceneName);
    }

    public void OpenOptions()
    {
        PlayMenuClick();

        SetPanel(optionsPanel, true);
        SetPanel(creditsPanel, false);
        SetPanel(tutorialPanel, false);
    }

    public void OpenCredits()
    {
        PlayMenuClick();

        SetPanel(creditsPanel, true);
        SetPanel(optionsPanel, false);
        SetPanel(tutorialPanel, false);
    }

    public void OpenTutorial()
    {
        PlayMenuClick();

        SetPanel(tutorialPanel, true);
        SetPanel(optionsPanel, false);
        SetPanel(creditsPanel, false);
    }

    public void BackToMenu()
    {
        PlayMenuBack();

        SetPanel(optionsPanel, false);
        SetPanel(creditsPanel, false);
        SetPanel(tutorialPanel, false);
    }

    // --------------------------------------------------
    // PANEL MANAGEMENT
    // --------------------------------------------------

    private void SetPanel(GameObject panel, bool active)
    {
        if (panel != null)
        {
            panel.SetActive(active);
        }
        else
        {
            Debug.LogWarning(
                "MainMenuController: A menu panel is not assigned.",
                this
            );
        }
    }

    // --------------------------------------------------
    // EXIT
    // --------------------------------------------------

    public void ExitGame()
    {
        Debug.Log("Exit button pressed.");

        if (exitSound != null && AudioManager.Instance != null)
        {
            AudioManager.Instance.PlaySFXAndThen(
                exitSound,
                QuitApplication
            );
        }
        else
        {
            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.PlayQuitConfirm();
            }

            QuitApplication();
        }
    }

    private void QuitApplication()
    {
        Application.Quit();
    }

    // --------------------------------------------------
    // AUDIO
    // --------------------------------------------------

    public void PlayMenuHover()
    {
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayMenuHover();
        }
    }

    private void PlayMenuClick()
    {
        if (buttonSound != null)
        {
            PlaySound(buttonSound);
        }
        else if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayMenuClick();
        }
    }

    private void PlayMenuBack()
    {
        if (buttonSound != null)
        {
            PlaySound(buttonSound);
        }
        else if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayMenuBack();
        }
    }

    private void PlaySound(AudioClip clip, float volume = 1f)
    {
        if (clip == null)
            return;

        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlaySFX(clip, volume);
        }
        else
        {
            Debug.LogWarning(
                "MainMenuController: AudioManager is unavailable.",
                this
            );
        }
    }
}
