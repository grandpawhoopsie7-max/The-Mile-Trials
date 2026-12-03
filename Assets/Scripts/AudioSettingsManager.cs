
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class AudioSettingsManager : MonoBehaviour
{
    [Header("Audio Mixer")]
    public AudioMixer audioMixer;

    [Header("Volume Sliders")]
    public Slider masterVolumeSlider;
    public Slider musicVolumeSlider;
    public Slider sfxVolumeSlider;

    private const string MASTER_KEY = "MasterVolume";
    private const string MUSIC_KEY = "MusicVolume";
    private const string SFX_KEY = "SFXVolume";

    private void Start()
    {
        float master = PlayerPrefs.GetFloat(MASTER_KEY, 1f);
        float music = PlayerPrefs.GetFloat(MUSIC_KEY, 1f);
        float sfx = PlayerPrefs.GetFloat(SFX_KEY, 1f);

        if (masterVolumeSlider != null)
        {
            masterVolumeSlider.value = master;
            masterVolumeSlider.onValueChanged.AddListener(SetMasterVolume);
        }
        else Debug.LogWarning("AudioSettingsManager: Master Volume Slider is not assigned.", this);

        if (musicVolumeSlider != null)
        {
            musicVolumeSlider.value = music;
            musicVolumeSlider.onValueChanged.AddListener(SetMusicVolume);
        }
        else Debug.LogWarning("AudioSettingsManager: Music Volume Slider is not assigned.", this);

        if (sfxVolumeSlider != null)
        {
            sfxVolumeSlider.value = sfx;
            sfxVolumeSlider.onValueChanged.AddListener(SetSFXVolume);
        }
        else Debug.LogWarning("AudioSettingsManager: SFX Volume Slider is not assigned.", this);

        SetMasterVolume(master);
        SetMusicVolume(music);
        SetSFXVolume(sfx);
    }

    private void SetMasterVolume(float value)
    {
        SetMixerVolume("MasterVolume", value);
        PlayerPrefs.SetFloat(MASTER_KEY, value);
    }

    private void SetMusicVolume(float value)
    {
        SetMixerVolume("MusicVolume", value);
        PlayerPrefs.SetFloat(MUSIC_KEY, value);
    }

    private void SetSFXVolume(float value)
    {
        SetMixerVolume("SFXVolume", value);
        PlayerPrefs.SetFloat(SFX_KEY, value);
    }

    private void SetMixerVolume(string parameter, float value)
    {
        if (audioMixer == null)
        {
            Debug.LogWarning("AudioSettingsManager: Audio Mixer is not assigned.", this);
            return;
        }

        float decibels = value <= 0.0001f
            ? -80f
            : Mathf.Log10(value) * 20f;

        if (!audioMixer.SetFloat(parameter, decibels))
        {
            Debug.LogWarning(
                "AudioSettingsManager: Could not set mixer parameter '" +
                parameter + "'. Make sure it is exposed in the Audio Mixer.",
                this
            );
        }
    }

    public void ResetToDefaults()
    {
        if (masterVolumeSlider != null)
            masterVolumeSlider.value = 1f;

        if (musicVolumeSlider != null)
            musicVolumeSlider.value = 1f;

        if (sfxVolumeSlider != null)
            sfxVolumeSlider.value = 1f;

        SetMasterVolume(1f);
        SetMusicVolume(1f);
        SetSFXVolume(1f);

        DisplaySettingsManager display =
            FindFirstObjectByType<DisplaySettingsManager>();

        if (display != null)
            display.ResetDisplayToDefaults();

        GameplaySettingsManager gameplay =
            FindFirstObjectByType<GameplaySettingsManager>();

        if (gameplay != null)
            gameplay.ResetGameplayToDefaults();

        PlayerPrefs.Save();
    }

    private void OnDestroy()
    {
        if (masterVolumeSlider != null)
            masterVolumeSlider.onValueChanged.RemoveListener(SetMasterVolume);

        if (musicVolumeSlider != null)
            musicVolumeSlider.onValueChanged.RemoveListener(SetMusicVolume);

        if (sfxVolumeSlider != null)
            sfxVolumeSlider.onValueChanged.RemoveListener(SetSFXVolume);

        PlayerPrefs.Save();
    }
}
