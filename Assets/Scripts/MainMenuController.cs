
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

    private void Start()
    {
        SetPanel(optionsPanel, false);
        SetPanel(creditsPanel, false);
        SetPanel(tutorialPanel, false);
    }

    public void StartGame()
    {
        SceneManager.LoadScene(gameSceneName);
    }

    public void OpenOptions()
    {
        SetPanel(optionsPanel, true);
        SetPanel(creditsPanel, false);
        SetPanel(tutorialPanel, false);
    }

    public void OpenCredits()
    {
        SetPanel(creditsPanel, true);
        SetPanel(optionsPanel, false);
        SetPanel(tutorialPanel, false);
    }

    public void OpenTutorial()
    {
        SetPanel(tutorialPanel, true);
        SetPanel(optionsPanel, false);
        SetPanel(creditsPanel, false);
    }

    public void BackToMenu()
    {
        SetPanel(optionsPanel, false);
        SetPanel(creditsPanel, false);
        SetPanel(tutorialPanel, false);
    }

    private void SetPanel(GameObject panel, bool active)
    {
        if (panel != null)
        {
            panel.SetActive(active);
        }
        else
        {
            Debug.LogWarning(
                "MainMenuController: A menu panel is not assigned in the Inspector.",
                this
            );
        }
    }

    public void ExitGame()
    {
        Debug.Log("Exit button pressed.");
        Application.Quit();
    }
}
