using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class TutorialController : MonoBehaviour
{
    [Header("Tutorial Text")]
    public TMP_Text tutorialTitle;
    public TMP_Text tutorialText;

    [Header("Navigation Buttons")]
    public Button previousButton;
    public Button nextButton;
    public GameObject startRunButton;

    private int currentPage = 0;

    private readonly string[] pageTitles =
    {
        "WELCOME TO THE MILE TRIALS",
        "MOVEMENT",
        "STAMINA",
        "EMERGENCY RECOVERY",
        "GET BACK UP"
    };

    private readonly string[] pageContents =
    {
        "Ester must run three challenging miles.\n\n" +
        "Each mile brings new obstacles and greater challenges.\n\n" +
        "Reach the finish line to complete each mile. Make it through all three to finish the trial!",

        "Press W, UP ARROW, or SPACE to jump.\n\n" +
        "Press S or DOWN ARROW to slide under birds swarms and birds carrying rocks.\n\n" +
        "Time your movements carefully. Hitting any obstacle ends your run. Slide under those hazards instead of jumping over them!",

        "Running and jumping consume stamina.\n\n" +
        "Collect WATER BOTTLES to restore stamina.\n\n" +
        "Keep an eye on your stamina bar and manage it carefully as you run.\n\n" +
        "If your stamina reaches zero, Ester will fall and a Break Free challenge begins.",

        "When your stamina reaches 25% or lower, press E to begin Emergency Recovery.\n\n" +
        "This is a quick-time challenge: press SPACE repeatedly to recover.\n\n" +
        "You can hold up to 1 charge in Mile 1, 2 in Mile 2, and 3 in Mile 3. Special pickups can give you additional charges. Unused charges carry over between miles.",

        "If Ester runs out of stamina, a Break Free challenge begins.\n\n" +
        "Press SPACE repeatedly to get back up before time runs out.\n\n" +
        "Failing the challenge ends your run. You can reset completely by closing and restarting the game.\n\n" +
        "Good luck. Make every mile count!"
    };

    private void OnEnable()
    {
        currentPage = 0;
        UpdatePage();
    }

    public void NextPage()
    {
        if (currentPage < pageTitles.Length - 1)
        {
            currentPage++;
            UpdatePage();
        }
    }

    public void PreviousPage()
    {
        if (currentPage > 0)
        {
            currentPage--;
            UpdatePage();
        }
    }

    private void UpdatePage()
    {
        if (tutorialTitle != null)
            tutorialTitle.text = pageTitles[currentPage];

        if (tutorialText != null)
            tutorialText.text = pageContents[currentPage];

        if (previousButton != null)
            previousButton.gameObject.SetActive(currentPage > 0);

        if (nextButton != null)
            nextButton.gameObject.SetActive(
                currentPage < pageTitles.Length - 1
            );

        if (startRunButton != null)
            startRunButton.SetActive(
                currentPage == pageTitles.Length - 1
            );
    }
}