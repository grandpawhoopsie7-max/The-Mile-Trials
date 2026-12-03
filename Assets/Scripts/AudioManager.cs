
using UnityEngine;
using UnityEngine.Audio;
using System.Collections;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [Header("Mixer Groups")]
    [SerializeField] private AudioMixerGroup musicGroup;
    [SerializeField] private AudioMixerGroup ambienceGroup;
    [SerializeField] private AudioMixerGroup sfxGroup;

    [Header("Music Sources")]
    [SerializeField] private AudioSource musicSourceA;
    [SerializeField] private AudioSource musicSourceB;

    [Header("Ambience Sources")]
    [SerializeField] private AudioSource ambienceSourceA;
    [SerializeField] private AudioSource ambienceSourceB;

    [Header("SFX Sources")]
    [SerializeField] private AudioSource sfxSource;
    [SerializeField] private AudioSource runningLoopSource;

    [Header("Gameplay Sound Library")]
    [SerializeField] private AudioClip jumpSound;
    [SerializeField] private AudioClip landingSound;
    [SerializeField] private AudioClip collectSound;
    [SerializeField] private AudioClip hitSound;
    [SerializeField] private AudioClip runningSound;

    private AudioSource activeMusic;
    private AudioSource inactiveMusic;
    private AudioSource activeAmbience;
    private AudioSource inactiveAmbience;

    private Coroutine musicFade;
    private Coroutine ambienceFade;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        ConfigureSource(musicSourceA, musicGroup);
        ConfigureSource(musicSourceB, musicGroup);
        ConfigureSource(ambienceSourceA, ambienceGroup);
        ConfigureSource(ambienceSourceB, ambienceGroup);
        ConfigureSource(sfxSource, sfxGroup);
        ConfigureSource(runningLoopSource, sfxGroup);

        activeMusic = musicSourceA;
        inactiveMusic = musicSourceB;

        activeAmbience = ambienceSourceA;
        inactiveAmbience = ambienceSourceB;

        if (runningLoopSource != null)
        {
            runningLoopSource.loop = true;
            runningLoopSource.clip = runningSound;
        }
    }

    private void ConfigureSource(AudioSource source, AudioMixerGroup group)
    {
        if (source == null) return;

        source.playOnAwake = false;
        source.outputAudioMixerGroup = group;
    }

    // ---------- GENERAL SFX ----------

    public void PlaySFX(AudioClip clip, float volume = 1f)
    {
        if (clip == null || sfxSource == null) return;

        sfxSource.PlayOneShot(clip, Mathf.Clamp01(volume));
    }

    // ---------- GAMEPLAY SFX ----------

    public void PlayJump()
    {
        PlaySFX(jumpSound);
    }

    public void PlayLanding()
    {
        PlaySFX(landingSound);
    }

    public void PlayCollect()
    {
        PlaySFX(collectSound);
    }

    public void PlayHit()
    {
        PlaySFX(hitSound);
    }

    public void PlayRunningOneShot()
    {
        PlaySFX(runningSound);
    }

    // ---------- RUNNING LOOP ----------

    public void StartRunningLoop()
    {
        if (runningLoopSource == null || runningSound == null)
            return;

        if (runningLoopSource.isPlaying)
            return;

        runningLoopSource.clip = runningSound;
        runningLoopSource.loop = true;
        runningLoopSource.Play();
    }

    public void StopRunningLoop()
    {
        if (runningLoopSource != null)
            runningLoopSource.Stop();
    }

    // ---------- MUSIC ----------

    public void PlayMusic(AudioClip clip, float fadeDuration = 1f, bool loop = true)
    {
        if (clip == null || activeMusic == null || inactiveMusic == null)
            return;

        if (activeMusic.clip == clip && activeMusic.isPlaying)
            return;

        if (musicFade != null)
            StopCoroutine(musicFade);

        musicFade = StartCoroutine(
            CrossfadeAudio(activeMusic, inactiveMusic, clip,
            fadeDuration, loop, true)
        );
    }

    public void StopMusic(float fadeDuration = 1f)
    {
        if (musicFade != null)
            StopCoroutine(musicFade);

        musicFade = StartCoroutine(FadeOutAudio(activeMusic, fadeDuration));
    }

    // ---------- AMBIENCE ----------

    public void PlayAmbience(AudioClip clip, float fadeDuration = 1f, bool loop = true)
    {
        if (clip == null || activeAmbience == null || inactiveAmbience == null)
            return;

        if (activeAmbience.clip == clip && activeAmbience.isPlaying)
            return;

        if (ambienceFade != null)
            StopCoroutine(ambienceFade);

        ambienceFade = StartCoroutine(
            CrossfadeAudio(activeAmbience, inactiveAmbience, clip,
            fadeDuration, loop, false)
        );
    }

    public void StopAmbience(float fadeDuration = 1f)
    {
        if (ambienceFade != null)
            StopCoroutine(ambienceFade);

        ambienceFade = StartCoroutine(FadeOutAudio(activeAmbience, fadeDuration));
    }

    // ---------- CROSSFADE ----------

    private IEnumerator CrossfadeAudio(
        AudioSource from,
        AudioSource to,
        AudioClip clip,
        float duration,
        bool loop,
        bool isMusic)
    {
        to.Stop();
        to.clip = clip;
        to.loop = loop;
        to.volume = 0f;
        to.Play();

        float startVolume = from.isPlaying ? from.volume : 0f;
        float elapsed = 0f;

        if (duration <= 0f)
        {
            from.Stop();
            from.volume = 0f;
            to.volume = 1f;
        }
        else
        {
            while (elapsed < duration)
            {
                elapsed += Time.unscaledDeltaTime;
                float t = Mathf.Clamp01(elapsed / duration);

                from.volume = Mathf.Lerp(startVolume, 0f, t);
                to.volume = t;

                yield return null;
            }

            from.Stop();
            from.volume = 0f;
            to.volume = 1f;
        }

        if (isMusic)
        {
            activeMusic = to;
            inactiveMusic = from;
            musicFade = null;
        }
        else
        {
            activeAmbience = to;
            inactiveAmbience = from;
            ambienceFade = null;
        }
    }

    private IEnumerator FadeOutAudio(AudioSource source, float duration)
    {
        if (source == null)
            yield break;

        float startVolume = source.volume;
        float elapsed = 0f;

        if (duration <= 0f)
        {
            source.Stop();
            source.volume = 1f;
            yield break;
        }

        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime;
            float t = Mathf.Clamp01(elapsed / duration);

            source.volume = Mathf.Lerp(startVolume, 0f, t);
            yield return null;
        }

        source.Stop();
        source.volume = 1f;
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }
}
