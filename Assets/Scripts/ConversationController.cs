
using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class ConversationController : MonoBehaviour
{
    public enum Character
    {
        Reporter,
        Ester,
        Sister,
        Daniel // ADDED
    }

    [Serializable]
    public class DialogueLine
    {
        public string speakerName;

        [TextArea(2, 5)]
        public string dialogue;

        public Character speaker;

        [Header("Characters visible during this line")]
        public bool showReporter;
        public bool showEster = true;
        public bool showSister;
        public bool showDaniel; // ADDED

        [Header("Phone Call")]
        public bool usePhoneCallPresentation;
    }

    [Header("Dialogue UI")]
    public GameObject dialoguePanel;
    public TMP_Text speakerNameText;
    public TMP_Text dialogueText;
    public TMP_Text continuePrompt;

    [Header("Reporter sprites")]
    public GameObject reporterIdle;
    public GameObject reporterTalking;

    [Header("Ester sprites")]
    public GameObject esterIdle;
    public GameObject esterTalking;

    [Header("Sister sprites")]
    public GameObject sisterIdle;
    public GameObject sisterTalking;

    [Header("Daniel sprites")] // ADDED
    public GameObject danielIdle;
    public GameObject danielTalking;

    [Header("Phone Call UI")]
    public GameObject phoneCallPanel;

    [Header("Conversation")]
    public List<DialogueLine> lines = new List<DialogueLine>();

    [Header("Dream Sequence")]
    public bool playDreamSequence = false;
    public GameObject dreamPanel;
    public CanvasGroup dreamCanvasGroup;
    public TMP_Text dreamText;
    public Image solariaFlag;
    public RectTransform particleContainer;
    public Image particlePrefab;

    [Header("Dream Timing")]
    [Min(0f)] public float openingFadeDuration = 1.5f;
    [Min(0f)] public float openingMessageDuration = 3f;
    [Min(0f)] public float flagFadeDuration = 2f;
    [Min(0f)] public float flagDisplayDuration = 2.5f;
    [Min(0f)] public float wakeTextDuration = 1.1f;

    [Header("Dream Shake")]
    public float shakeStrength = 18f;
    public float shakeDuration = 0.65f;

    [Header("Dream Particles")]
    [Range(0, 60)] public int particleCount = 25;
    public float particleSpeed = 12f;

    [Header("Mile 3 Title Card")]
    public bool useMile3TitleCard = false;
    public GameObject mile3TitleCard;
    public CanvasGroup mile3TitleCanvasGroup;
    public TMP_Text mile3TitleText;
    public TMP_Text mile3SubtitleText;
    public TMP_Text mile3TimeText;

    [Min(0f)] public float titleCardFadeDuration = 1.5f;
    [Min(0f)] public float titleCardDisplayDuration = 3f;

    [Header("Scene Transition")]
    [SerializeField] private string gameplaySceneName = "Game";

    [Tooltip("Opening = 1, Mile 1 ending = 2, Mile 2 ending = 3.")]
    [SerializeField, Range(1, 3)] private int nextStartingMile = 1;

    [Header("Final Ending")]
    [SerializeField] private bool isFinalEnding = false;
    [SerializeField] private GameObject completionPanel;
    [SerializeField] private string mainMenuSceneName = "MainMenu";
    [SerializeField] private string creditsSceneName = "Credits";

    private int currentLine = 0;
    private bool conversationEnded = false;
    private bool conversationStarted = false;
    private bool dreamIsPlaying = false;

    private RectTransform dreamRect;
    private Vector2 originalDreamPosition;

    private class DustParticle
    {
        public RectTransform rect;
        public Image image;
        public float speed;
    }

    private readonly List<DustParticle> dustParticles =
        new List<DustParticle>();

    private void Start()
    {
        if (completionPanel != null)
            completionPanel.SetActive(false);

        if (mile3TitleCard != null)
            mile3TitleCard.SetActive(false);

        if (dialoguePanel != null)
            dialoguePanel.SetActive(false);

        if (phoneCallPanel != null)
            phoneCallPanel.SetActive(false);

        HideAllCharacters();

        if (playDreamSequence)
        {
            StartCoroutine(PlayDreamSequence());
        }
        else
        {
            BeginConversation();
        }
    }

    private void Update()
    {
        if (conversationEnded || !conversationStarted)
            return;

        if (Input.GetMouseButtonDown(0) ||
            Input.GetKeyDown(KeyCode.Space) ||
            Input.GetKeyDown(KeyCode.Return))
        {
            AdvanceLine();
        }
    }

    private void BeginConversation()
    {
        if (lines.Count == 0)
        {
            Debug.LogWarning(
                "ConversationController has no dialogue lines.",
                this
            );
            return;
        }

        conversationStarted = true;
        currentLine = 0;

        if (dialoguePanel != null)
            dialoguePanel.SetActive(true);

        ShowLine();
    }

    // ---------------- DREAM SEQUENCE ----------------

    private IEnumerator PlayDreamSequence()
    {
        dreamIsPlaying = true;

        if (dreamPanel == null ||
            dreamCanvasGroup == null ||
            dreamText == null)
        {
            Debug.LogError(
                "Dream sequence is missing required references.",
                this
            );

            dreamIsPlaying = false;
            BeginConversation();
            yield break;
        }

        dreamRect = dreamPanel.GetComponent<RectTransform>();

        if (dreamRect != null)
            originalDreamPosition = dreamRect.anchoredPosition;

        dreamPanel.SetActive(true);
        dreamCanvasGroup.alpha = 0f;

        if (dialoguePanel != null)
            dialoguePanel.SetActive(false);

        if (phoneCallPanel != null)
            phoneCallPanel.SetActive(false);

        HideAllCharacters();

        if (solariaFlag != null)
        {
            Color color = solariaFlag.color;
            color.a = 0f;
            solariaFlag.color = color;
            solariaFlag.gameObject.SetActive(true);
        }

        dreamText.text = "";

        StartDustParticles();

        yield return StartCoroutine(
            FadeCanvasGroup(
                dreamCanvasGroup,
                0f,
                1f,
                openingFadeDuration
            )
        );

        dreamText.text =
            "Remember what you're running for, my Child.";

        yield return new WaitForSeconds(openingMessageDuration);

        if (solariaFlag != null)
        {
            yield return StartCoroutine(
                FadeFlag(0f, 1f, flagFadeDuration)
            );
        }

        yield return new WaitForSeconds(flagDisplayDuration);

        dreamText.text = "Wake up";
        yield return StartCoroutine(FlashDreamText(wakeTextDuration));

        dreamText.text = "Wake UP";
        yield return StartCoroutine(FlashDreamText(wakeTextDuration));

        dreamText.text = "WAKE UP";
        yield return StartCoroutine(FlashDreamText(wakeTextDuration));

        yield return StartCoroutine(ShakeDreamScreen());

        dreamText.text = "";
        yield return new WaitForSeconds(0.15f);

        StopDustParticles();

        dreamPanel.SetActive(false);

        if (solariaFlag != null)
            solariaFlag.gameObject.SetActive(false);

        dreamIsPlaying = false;

        BeginConversation();
    }

    private IEnumerator FadeCanvasGroup(
        CanvasGroup group,
        float start,
        float end,
        float duration)
    {
        if (group == null)
            yield break;

        if (duration <= 0f)
        {
            group.alpha = end;
            yield break;
        }

        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;

            group.alpha = Mathf.Lerp(
                start,
                end,
                elapsed / duration
            );

            yield return null;
        }

        group.alpha = end;
    }

    private IEnumerator FadeFlag(
        float start,
        float end,
        float duration)
    {
        if (solariaFlag == null)
            yield break;

        Color originalColor = solariaFlag.color;

        if (duration <= 0f)
        {
            originalColor.a = end;
            solariaFlag.color = originalColor;
            yield break;
        }

        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;

            Color color = originalColor;
            color.a = Mathf.Lerp(start, end, elapsed / duration);

            solariaFlag.color = color;

            yield return null;
        }

        originalColor.a = end;
        solariaFlag.color = originalColor;
    }

    private IEnumerator FlashDreamText(float duration)
    {
        if (dreamText == null)
            yield break;

        float elapsed = 0f;
        float flashSpeed = 9f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;

            Color color = dreamText.color;
            color.a = Mathf.PingPong(elapsed * flashSpeed, 1f);
            dreamText.color = color;

            yield return null;
        }

        Color finalColor = dreamText.color;
        finalColor.a = 1f;
        dreamText.color = finalColor;
    }

    private IEnumerator ShakeDreamScreen()
    {
        if (dreamRect == null)
            yield break;

        float elapsed = 0f;

        while (elapsed < shakeDuration)
        {
            elapsed += Time.deltaTime;

            float strength = Mathf.Lerp(
                shakeStrength,
                0f,
                elapsed / shakeDuration
            );

            Vector2 offset =
                UnityEngine.Random.insideUnitCircle * strength;

            dreamRect.anchoredPosition =
                originalDreamPosition + offset;

            yield return null;
        }

        dreamRect.anchoredPosition = originalDreamPosition;
    }

    // ---------------- DREAM PARTICLES ----------------

    private void StartDustParticles()
    {
        if (particleContainer == null || particlePrefab == null)
            return;

        StopDustParticles();

        Rect rect = particleContainer.rect;

        for (int i = 0; i < particleCount; i++)
        {
            Image particle = Instantiate(
                particlePrefab,
                particleContainer
            );

            particle.gameObject.SetActive(true);

            RectTransform particleRect = particle.rectTransform;

            particleRect.anchoredPosition = new Vector2(
                UnityEngine.Random.Range(rect.xMin, rect.xMax),
                UnityEngine.Random.Range(rect.yMin, rect.yMax)
            );

            float size = UnityEngine.Random.Range(2f, 7f);
            particleRect.sizeDelta = new Vector2(size, size);

            Color color = particle.color;
            color.a = UnityEngine.Random.Range(0.15f, 0.55f);
            particle.color = color;

            DustParticle dust = new DustParticle();

            dust.rect = particleRect;
            dust.image = particle;
            dust.speed = UnityEngine.Random.Range(
                particleSpeed * 0.4f,
                particleSpeed
            );

            dustParticles.Add(dust);
        }

        StartCoroutine(DriftDustParticles());
    }

    private IEnumerator DriftDustParticles()
    {
        while (dreamIsPlaying && particleContainer != null)
        {
            Rect rect = particleContainer.rect;

            foreach (DustParticle dust in dustParticles)
            {
                if (dust.rect == null)
                    continue;

                Vector2 position = dust.rect.anchoredPosition;

                position.y += dust.speed * Time.deltaTime;

                position.x += Mathf.Sin(Time.time + position.y) *
                    2f * Time.deltaTime;

                if (position.y > rect.yMax + 10f)
                {
                    position.y = rect.yMin - 10f;

                    position.x = UnityEngine.Random.Range(
                        rect.xMin,
                        rect.xMax
                    );
                }

                dust.rect.anchoredPosition = position;
            }

            yield return null;
        }
    }

    private void StopDustParticles()
    {
        foreach (DustParticle dust in dustParticles)
        {
            if (dust.image != null)
                Destroy(dust.image.gameObject);
        }

        dustParticles.Clear();
    }

    // ---------------- MILE 3 TITLE CARD ----------------

    private IEnumerator ShowMile3TitleCard()
    {
        if (mile3TitleCard == null ||
            mile3TitleCanvasGroup == null)
        {
            Debug.LogError(
                "Mile 3 title card or CanvasGroup is missing. " +
                "Continuing to gameplay.",
                this
            );

            LoadGameplayScene();
            yield break;
        }

        mile3TitleCard.SetActive(true);
        mile3TitleCanvasGroup.alpha = 0f;

        if (mile3TitleText != null)
            mile3TitleText.text = "MILE 3";

        if (mile3SubtitleText != null)
            mile3SubtitleText.text = "THE FINAL SPRINT";

        if (mile3TimeText != null)
            mile3TimeText.text = "150 SECONDS REMAIN";

        yield return StartCoroutine(
            FadeCanvasGroup(
                mile3TitleCanvasGroup,
                0f,
                1f,
                titleCardFadeDuration
            )
        );

        yield return new WaitForSeconds(titleCardDisplayDuration);

        yield return StartCoroutine(
            FadeCanvasGroup(
                mile3TitleCanvasGroup,
                1f,
                0f,
                titleCardFadeDuration
            )
        );

        mile3TitleCard.SetActive(false);

        LoadGameplayScene();
    }

    // ---------------- DIALOGUE ----------------

    private void AdvanceLine()
    {
        currentLine++;

        if (currentLine >= lines.Count)
        {
            EndConversation();
            return;
        }

        ShowLine();
    }

    private void ShowLine()
    {
        if (currentLine < 0 || currentLine >= lines.Count)
            return;

        DialogueLine line = lines[currentLine];

        if (speakerNameText != null)
            speakerNameText.text = line.speakerName;

        if (dialogueText != null)
            dialogueText.text = line.dialogue;

        if (continuePrompt != null)
            continuePrompt.gameObject.SetActive(true);

        bool phoneCall = line.usePhoneCallPresentation;

        if (phoneCallPanel != null)
            phoneCallPanel.SetActive(phoneCall);

        if (phoneCall)
        {
            HideAllCharacters();
            return;
        }

        SetCharacter(
            reporterIdle,
            reporterTalking,
            line.showReporter,
            line.speaker == Character.Reporter
        );

        SetCharacter(
            esterIdle,
            esterTalking,
            line.showEster,
            line.speaker == Character.Ester
        );

        SetCharacter(
            sisterIdle,
            sisterTalking,
            line.showSister,
            line.speaker == Character.Sister
        );

        // ADDED: Daniel display
        SetCharacter(
            danielIdle,
            danielTalking,
            line.showDaniel,
            line.speaker == Character.Daniel
        );
    }

    private void SetCharacter(
        GameObject idleSprite,
        GameObject talkingSprite,
        bool shouldShow,
        bool isSpeaking)
    {
        if (idleSprite != null)
            idleSprite.SetActive(shouldShow && !isSpeaking);

        if (talkingSprite != null)
            talkingSprite.SetActive(shouldShow && isSpeaking);
    }

    private void HideAllCharacters()
    {
        SetCharacter(reporterIdle, reporterTalking, false, false);
        SetCharacter(esterIdle, esterTalking, false, false);
        SetCharacter(sisterIdle, sisterTalking, false, false);

        // ADDED: Hide Daniel too
        SetCharacter(danielIdle, danielTalking, false, false);
    }

    // ---------------- END CONVERSATION ----------------

    private void EndConversation()
    {
        if (conversationEnded)
            return;

        conversationEnded = true;
        conversationStarted = false;

        if (dialoguePanel != null)
            dialoguePanel.SetActive(false);

        if (phoneCallPanel != null)
            phoneCallPanel.SetActive(false);

        HideAllCharacters();

        if (continuePrompt != null)
            continuePrompt.gameObject.SetActive(false);

        if (isFinalEnding)
        {
            if (completionPanel != null)
            {
                completionPanel.SetActive(true);
            }
            else
            {
                Debug.LogError(
                    "Final ending is enabled, but Completion Panel " +
                    "is not assigned.",
                    this
                );
            }

            return;
        }

        if (useMile3TitleCard)
        {
            StartCoroutine(ShowMile3TitleCard());
        }
        else
        {
            LoadGameplayScene();
        }
    }

    private void LoadGameplayScene()
    {
        if (string.IsNullOrWhiteSpace(gameplaySceneName))
        {
            Debug.LogError(
                "ConversationController: Gameplay scene name is empty."
            );
            return;
        }

        GameManager.SetStartingMileForNextLoad(nextStartingMile);
        SceneManager.LoadScene(gameplaySceneName);
    }

    // ---------------- FINAL ENDING BUTTONS ----------------

    public void ReturnToMainMenu()
    {
        LoadSceneIfNameIsValid(mainMenuSceneName, "Main Menu");
    }

    public void OpenCredits()
    {
        LoadSceneIfNameIsValid(creditsSceneName, "Credits");
    }

    private void LoadSceneIfNameIsValid(
        string sceneName,
        string buttonLabel)
    {
        if (string.IsNullOrWhiteSpace(sceneName))
        {
            Debug.LogError(
                "ConversationController: " + buttonLabel +
                " scene name is empty."
            );
            return;
        }

        SceneManager.LoadScene(sceneName);
    }

    private void OnDestroy()
    {
        StopDustParticles();
    }
}
