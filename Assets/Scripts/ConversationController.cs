using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ConversationController : MonoBehaviour
{
    public enum Character
    {
        Reporter,
        Ester,
        Sister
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

    [Header("Conversation")]
    public List<DialogueLine> lines = new List<DialogueLine>();

    [Header("Scene Transition")]
    [SerializeField] private string gameplaySceneName = "Game";

    [Tooltip("Mile to start after this conversation. Opening = 1, Mile 1 ending = 2, Mile 2 ending = 3.")]
    [SerializeField, Range(1, 3)] private int nextStartingMile = 1;

    [Header("Final Ending")]
    [Tooltip("Enable this only for Mile3_End_Conversation.")]
    [SerializeField] private bool isFinalEnding = false;

    [Tooltip("Completion panel shown after the final dialogue. Keep it inactive at scene start.")]
    [SerializeField] private GameObject completionPanel;

    [Tooltip("Scene name for the Main Menu button.")]
    [SerializeField] private string mainMenuSceneName = "MainMenu";

    [Tooltip("Scene name for the Credits button.")]
    [SerializeField] private string creditsSceneName = "Credits";

    private int currentLine = 0;
    private bool conversationEnded = false;

    private void Start()
    {
        if (completionPanel != null)
            completionPanel.SetActive(false);

        if (lines.Count == 0)
        {
            Debug.LogWarning("ConversationController has no dialogue lines.");
            return;
        }

        currentLine = 0;
        ShowLine();
    }

    private void Update()
    {
        if (conversationEnded || lines.Count == 0)
            return;

        if (Input.GetMouseButtonDown(0) ||
            Input.GetKeyDown(KeyCode.Space) ||
            Input.GetKeyDown(KeyCode.Return))
        {
            AdvanceLine();
        }
    }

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
        DialogueLine line = lines[currentLine];

        if (speakerNameText != null)
            speakerNameText.text = line.speakerName;

        if (dialogueText != null)
            dialogueText.text = line.dialogue;

        if (continuePrompt != null)
            continuePrompt.gameObject.SetActive(true);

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

    private void EndConversation()
    {
        if (conversationEnded)
            return;

        conversationEnded = true;

        if (dialoguePanel != null)
            dialoguePanel.SetActive(false);

        SetCharacter(reporterIdle, reporterTalking, false, false);
        SetCharacter(esterIdle, esterTalking, false, false);
        SetCharacter(sisterIdle, sisterTalking, false, false);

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
                    "ConversationController: Final ending is enabled, but Completion Panel is not assigned."
                );
            }

            return;
        }

        if (string.IsNullOrWhiteSpace(gameplaySceneName))
        {
            Debug.LogError("ConversationController: Gameplay scene name is empty.");
            return;
        }

        GameManager.SetStartingMileForNextLoad(nextStartingMile);
        SceneManager.LoadScene(gameplaySceneName);
    }

    public void ReturnToMainMenu()
    {
        LoadSceneIfNameIsValid(mainMenuSceneName, "Main Menu");
    }

    public void OpenCredits()
    {
        LoadSceneIfNameIsValid(creditsSceneName, "Credits");
    }

    private void LoadSceneIfNameIsValid(string sceneName, string buttonLabel)
    {
        if (string.IsNullOrWhiteSpace(sceneName))
        {
            Debug.LogError(
                "ConversationController: " + buttonLabel + " scene name is empty."
            );
            return;
        }

        SceneManager.LoadScene(sceneName);
    }
}