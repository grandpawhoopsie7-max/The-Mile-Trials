
using UnityEngine;

public class OptionsTabController : MonoBehaviour
{
    [Header("Settings Panels")]
    public GameObject audioSettingsPanel;
    public GameObject displaySettingsPanel;
    public GameObject gameplaySettingsPanel;

    private void Start()
    {
        ShowAudioSettings();
    }

    public void ShowAudioSettings()
    {
        SetPanel(audioSettingsPanel, true);
        SetPanel(displaySettingsPanel, false);
        SetPanel(gameplaySettingsPanel, false);
    }

    public void ShowDisplaySettings()
    {
        SetPanel(audioSettingsPanel, false);
        SetPanel(displaySettingsPanel, true);
        SetPanel(gameplaySettingsPanel, false);
    }

    public void ShowGameplaySettings()
    {
        SetPanel(audioSettingsPanel, false);
        SetPanel(displaySettingsPanel, false);
        SetPanel(gameplaySettingsPanel, true);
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
                "OptionsTabController: One of the settings panels is not assigned.",
                this
            );
        }
    }
}
