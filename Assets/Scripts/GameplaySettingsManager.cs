
using UnityEngine;
using UnityEngine.UI;

public class GameplaySettingsManager : MonoBehaviour
{
    [Header("Gameplay Toggles")]
    public Toggle environmentalEffectsToggle;
    public Toggle showTimerToggle;
    public Toggle qteInstructionsToggle;

    private const string ENVIRONMENT_KEY = "EnvironmentalEffectsEnabled";
    private const string TIMER_KEY = "ShowTimer";
    private const string QTE_KEY = "ShowQTEInstructions";

    private void Start()
    {
        bool environmentalEffects = PlayerPrefs.GetInt(ENVIRONMENT_KEY, 1) == 1;
        bool showTimer = PlayerPrefs.GetInt(TIMER_KEY, 1) == 1;
        bool showQTEInstructions = PlayerPrefs.GetInt(QTE_KEY, 1) == 1;

        if (environmentalEffectsToggle != null)
        {
            environmentalEffectsToggle.isOn = environmentalEffects;
            environmentalEffectsToggle.onValueChanged.AddListener(SetEnvironmentalEffects);
        }
        else Debug.LogWarning("GameplaySettingsManager: Environmental Effects Toggle is not assigned.", this);

        if (showTimerToggle != null)
        {
            showTimerToggle.isOn = showTimer;
            showTimerToggle.onValueChanged.AddListener(SetShowTimer);
        }
        else Debug.LogWarning("GameplaySettingsManager: Show Timer Toggle is not assigned.", this);

        if (qteInstructionsToggle != null)
        {
            qteInstructionsToggle.isOn = showQTEInstructions;
            qteInstructionsToggle.onValueChanged.AddListener(SetQTEInstructions);
        }
        else Debug.LogWarning("GameplaySettingsManager: QTE Instructions Toggle is not assigned.", this);
    }

    public void SetEnvironmentalEffects(bool enabled)
    {
        PlayerPrefs.SetInt(ENVIRONMENT_KEY, enabled ? 1 : 0);
        PlayerPrefs.Save();
    }

    public void SetShowTimer(bool enabled)
    {
        PlayerPrefs.SetInt(TIMER_KEY, enabled ? 1 : 0);
        PlayerPrefs.Save();
    }

    public void SetQTEInstructions(bool enabled)
    {
        PlayerPrefs.SetInt(QTE_KEY, enabled ? 1 : 0);
        PlayerPrefs.Save();
    }

    public void ResetGameplayToDefaults()
    {
        if (environmentalEffectsToggle != null)
            environmentalEffectsToggle.isOn = true;

        if (showTimerToggle != null)
            showTimerToggle.isOn = true;

        if (qteInstructionsToggle != null)
            qteInstructionsToggle.isOn = true;

        PlayerPrefs.SetInt(ENVIRONMENT_KEY, 1);
        PlayerPrefs.SetInt(TIMER_KEY, 1);
        PlayerPrefs.SetInt(QTE_KEY, 1);

        PlayerPrefs.Save();
    }

    private void OnDestroy()
    {
        if (environmentalEffectsToggle != null)
            environmentalEffectsToggle.onValueChanged.RemoveListener(SetEnvironmentalEffects);

        if (showTimerToggle != null)
            showTimerToggle.onValueChanged.RemoveListener(SetShowTimer);

        if (qteInstructionsToggle != null)
            qteInstructionsToggle.onValueChanged.RemoveListener(SetQTEInstructions);
    }
}
