using UnityEngine;
using UnityEngine.SceneManagement;

public class NewspaperCutsceneController : MonoBehaviour
{
    [SerializeField] private string nextSceneName = "Mile1_PreRun_Conversation";

    public void ContinueToConversation()
    {
        SceneManager.LoadScene(nextSceneName);
    }
}