
using UnityEngine;

public class SceneAudioController : MonoBehaviour
{
    [Header("Scene Music")]
    [SerializeField] private AudioClip sceneMusic;
    [SerializeField] private float musicFadeDuration = 2f;

    [Header("Scene Ambience")]
    [SerializeField] private AudioClip sceneAmbience;
    [SerializeField] private float ambienceFadeDuration = 2f;

    [Header("Missing Track Behavior")]
    [SerializeField] private bool stopMusicIfNoneAssigned;
    [SerializeField] private bool stopAmbienceIfNoneAssigned;

    private void Start()
    {
        AudioManager audio = AudioManager.Instance;

        if (audio == null)
        {
            Debug.LogWarning("SceneAudioController: AudioManager not found.", this);
            return;
        }

        if (sceneMusic != null)
        {
            audio.PlayMusic(sceneMusic, musicFadeDuration);
        }
        else if (stopMusicIfNoneAssigned)
        {
            audio.StopMusic(musicFadeDuration);
        }

        if (sceneAmbience != null)
        {
            audio.PlayAmbience(sceneAmbience, ambienceFadeDuration);
        }
        else if (stopAmbienceIfNoneAssigned)
        {
            audio.StopAmbience(ambienceFadeDuration);
        }
    }
}
