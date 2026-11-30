
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;
using System.Collections;

public class UIManager : MonoBehaviour
{
    [Header("Progress Text")]
    [SerializeField] private TMP_Text levelText;
    [SerializeField] private TMP_Text dayText;

    [Header("Resource Text")]
    [SerializeField] private TMP_Text moneyText;
    [SerializeField] private TMP_Text foodText;
    [SerializeField] private TMP_Text fuelText;
    [SerializeField] private TMP_Text medicineText;
    [SerializeField] private TMP_Text healthText;
    [SerializeField] private TMP_Text clinicText;

    [Header("Action Buttons")]
    [SerializeField] private Button buyFoodButton;
    [SerializeField] private Button buyFuelButton;
    [SerializeField] private Button buyMedicineButton;
    [SerializeField] private Button workButton;
    [SerializeField] private Button restButton;
    [SerializeField] private Button assistanceButton;
    [SerializeField] private Button treatPatientsButton;

    [Header("Event UI")]
    [SerializeField] private GameObject eventPanel;
    [SerializeField] private GameObject popupPanel;
    [SerializeField] private GameObject blockerPanel;
    [SerializeField] private GameObject fadePanel;
    [SerializeField] private TMP_Text eventDescriptionText;
    [SerializeField] private TMP_Text menuPopupText;
    [SerializeField] private Button choice1Button;
    [SerializeField] private Button choice2Button;
    [SerializeField] private Button choice3Button;

    [Header("Level 2 Transition")]
    [SerializeField] private float levelFadeDuration = 1f;

    [Header("Screen Backgrounds")]
    [SerializeField] private GameObject menuPanel;
    [SerializeField] private Image topHUDBackground;
    [SerializeField] private Image topHUDFrame;
    [SerializeField] private Image bottomActionBackground;
    [SerializeField] private Image bottomHUDFrame;

    [Header("Menu Buttons")]
    [SerializeField] private GameObject playButton;
    [SerializeField] private GameObject helpButton;
    [SerializeField] private GameObject creditButton;
    [SerializeField] private GameObject quitButton;

    [Header("Player Feedback")]
    [SerializeField] private GameObject feedbackPanel;
    [SerializeField] private TMP_Text feedbackText;

    private const int DaysPerLevel = 14;

    private Button[] actionButtons;
    private GameObject[] menuButtons;

    private GameManager gameManager;
    private bool levelTwoTransitionRunning;

    // ======================================
    // INITIALIZATION
    // ======================================

    public bool Initialize(GameManager manager)
    {
        gameManager = manager;

        actionButtons = new Button[]
        {
            buyFoodButton,
            buyFuelButton,
            buyMedicineButton,
            workButton,
            restButton,
            assistanceButton,
            treatPatientsButton
        };

        menuButtons = new GameObject[]
        {
            playButton,
            helpButton,
            creditButton,
            quitButton
        };

        if (!ValidateReferences())
            return false;

        for (int i = 0; i < actionButtons.Length; i++)
        {
            int buttonNumber = i + 1;

            actionButtons[i].onClick.AddListener(
                () => gameManager.OnActionButton(buttonNumber));
        }

        choice1Button.onClick.AddListener(
            () => gameManager.OnChoiceButton(1));

        choice2Button.onClick.AddListener(
            () => gameManager.OnChoiceButton(2));

        choice3Button.onClick.AddListener(
            () => gameManager.OnChoiceButton(3));

        SetEventTooltipsEnabled(false);

        EnsureFadePanelIndependent();

        if (blockerPanel != null)
            blockerPanel.SetActive(false);

        if (fadePanel != null)
        {
            Image fadeImage =
                fadePanel.GetComponent<Image>();

            if (fadeImage != null)
            {
                fadeImage.color = Color.clear;

                // FIX: The fade never needs
                // to intercept mouse input.
                fadeImage.raycastTarget = false;
            }

            fadePanel.SetActive(false);
        }

        return true;
    }

    // ======================================
    // REFERENCE VALIDATION
    // ======================================

    bool ValidateReferences()
    {
        if (gameManager == null ||
            levelText == null ||
            dayText == null ||
            moneyText == null ||
            foodText == null ||
            fuelText == null ||
            medicineText == null ||
            healthText == null ||
            clinicText == null ||
            eventPanel == null ||
            eventDescriptionText == null ||
            choice1Button == null ||
            choice2Button == null ||
            choice3Button == null ||
            menuPanel == null ||
            topHUDBackground == null ||
            bottomActionBackground == null ||
            feedbackPanel == null ||
            feedbackText == null)
        {
            Debug.LogError(
                "UIManager has missing Inspector references!");

            return false;
        }

        foreach (Button button in actionButtons)
        {
            if (button == null)
            {
                Debug.LogError(
                    "UIManager is missing an action button!");

                return false;
            }
        }

        return true;
    }

    // ======================================
    // EVENT TOOLTIP CONTROL
    // ======================================

    void SetEventTooltipsEnabled(bool enabled)
    {
        Button[] buttons =
        {
            choice1Button,
            choice2Button,
            choice3Button
        };

        foreach (Button button in buttons)
        {
            if (button == null)
                continue;

            EventChoiceTooltip tooltip =
                button.GetComponent<EventChoiceTooltip>();

            if (tooltip != null)
                tooltip.enabled = enabled;
        }
    }

    // ======================================
    // GENERAL UI HELPERS
    // ======================================

    void SetGameplayAppearance(bool gameplay)
    {
        menuPanel.SetActive(!gameplay);

        topHUDBackground.enabled = gameplay;

        if (topHUDFrame != null)
            topHUDFrame.enabled = gameplay;

        bottomActionBackground.enabled = gameplay;

        if (bottomHUDFrame != null)
            bottomHUDFrame.enabled = gameplay;
    }

    void SetButton(
        Button button,
        bool visible,
        string label)
    {
        button.gameObject.SetActive(visible);

        if (!visible)
            return;

        button.interactable = true;

        TMP_Text buttonText =
            button.GetComponentInChildren<TMP_Text>(true);

        if (buttonText != null)
            buttonText.text = label;
    }

    void HideActionButtons()
    {
        foreach (Button button in actionButtons)
            button.gameObject.SetActive(false);
    }

    void HideResources()
    {
        moneyText.transform.parent.gameObject.SetActive(false);
        foodText.transform.parent.gameObject.SetActive(false);
        fuelText.transform.parent.gameObject.SetActive(false);
        medicineText.transform.parent.gameObject.SetActive(false);
        healthText.transform.parent.gameObject.SetActive(false);
        clinicText.transform.parent.gameObject.SetActive(false);
    }

    public void ToggleMenuButtons(bool state)
    {
        foreach (GameObject button in menuButtons)
        {
            if (button != null)
                button.SetActive(state);
        }
    }

    // ======================================
    // PLAYER FEEDBACK
    // ======================================

    public void ShowFeedback(string message)
    {
        feedbackText.text = message;
        feedbackPanel.SetActive(true);

        Debug.Log("PLAYER FEEDBACK: " + message);
    }

    public void HideFeedback()
    {
        feedbackPanel.SetActive(false);
    }

    // ======================================
    // RESOURCE DISPLAY
    // ======================================

    public void UpdateResources(
        ResourceManager resources,
        int level,
        int day)
    {
        moneyText.transform.parent.gameObject.SetActive(true);
        foodText.transform.parent.gameObject.SetActive(true);
        fuelText.transform.parent.gameObject.SetActive(true);
        medicineText.transform.parent.gameObject.SetActive(true);
        healthText.transform.parent.gameObject.SetActive(true);

        clinicText.transform.parent.gameObject.SetActive(
            level == 2);

        levelText.text = level == 1
            ? "Level 1: Havana"
            : "Level 2: Rural Clinic";

        dayText.text =
            "Day " + day + " / " + DaysPerLevel;

        moneyText.text =
            "Money: $" + resources.Money;

        foodText.text =
            "Food: " + resources.Food;

        fuelText.text =
            "Fuel: " + resources.Fuel;

        medicineText.text =
            "Medicine: " + resources.Medicine;

        healthText.text =
            "Health: " + resources.Health;

        clinicText.text =
            "Clinic: " + resources.ClinicCondition;
    }

    // ======================================
    // MAIN MENU
    // ======================================

    public void ShowMenu()
    {
        SetEventTooltipsEnabled(false);

        SetGameplayAppearance(false);
        HideFeedback();

        eventPanel.SetActive(false);

        if (popupPanel != null)
            popupPanel.SetActive(false);

        HideResources();
        HideActionButtons();

        levelText.text = "";
        dayText.text = "";

        ToggleMenuButtons(true);
    }

    // ======================================
    // HELP SCREEN
    // ======================================

    public void ShowHelp()
    {
        SetEventTooltipsEnabled(false);

        SetGameplayAppearance(false);
        HideFeedback();
        HideActionButtons();
        HideResources();

        eventPanel.SetActive(false);

        levelText.text = "";
        dayText.text = "";

        popupPanel.SetActive(true);

        menuPopupText.text =
            "HOW TO PLAY\n\n" +
            "Survive 14 days in each of two levels.\n\n" +
            "Manage money, food, fuel, medicine " +
            "and health.\n\n" +
            "Choose one action per day.\n\n" +
            "Your family consumes 2 Food daily.\n" +
            "Fuel is consumed every other day.\n\n" +
            "Use Medicine to heal your family " +
            "in Havana.\n\n" +
            "Random encounters require " +
            "difficult decisions.\n\n" +
            "In Level 2, treat patients and " +
            "maintain the rural clinic.\n\n" +
            "Keep Health and Clinic condition " +
            "above zero.";

        ToggleMenuButtons(false);
    }

    // ======================================
    // CREDITS SCREEN
    // ======================================

    public void ShowCredits()
    {
        SetEventTooltipsEnabled(false);

        SetGameplayAppearance(false);
        HideFeedback();
        HideActionButtons();
        HideResources();

        eventPanel.SetActive(false);

        levelText.text = "";
        dayText.text = "";

        popupPanel.SetActive(true);

        menuPopupText.text =
            "GD 135 - Serious Games Project\n\n" +
            "Cuban Embargo: Journey of Survival\n\n" +
            "Developed by:\n" +
            "Ian Woodard\n" +
            "Braeden Allaman\n" +
            "Jane Puryear\n" +
            "Tyler A Prince\n\n" +
            "Educational Resource Management Game";

        ToggleMenuButtons(false);
    }

    // ======================================
    // GAMEPLAY
    // ======================================

    public void ShowDay(
        ResourceManager resources,
        int level,
        int day)
    {
        SetEventTooltipsEnabled(false);

        SetGameplayAppearance(true);
        HideFeedback();

        eventPanel.SetActive(false);

        if (popupPanel != null)
            popupPanel.SetActive(false);

        ToggleMenuButtons(false);

        UpdateResources(resources, level, day);

        SetButton(
            actionButtons[0],
            true,
            "Buy Food\n($12)");

        SetButton(
            actionButtons[1],
            true,
            "Buy Fuel\n($10)");

        SetButton(
            actionButtons[2],
            true,
            "Buy Medicine\n($15)");

        SetButton(
            actionButtons[3],
            true,
            "Work");

        SetButton(
            actionButtons[4],
            true,
            "Rest");

        SetButton(
            actionButtons[5],
            true,
            "Seek Assistance");

        SetButton(
            actionButtons[6],
            true,
            level == 1
                ? "Use Medicine\n(1)"
                : "Treat Patients\n(1)");
    }

    // ======================================
    // LEVEL 2 TRANSITION
    // ======================================

    // Kept for compatibility with existing
    // Inspector references.
    public void LevelTwoIntroPanel()
    {
        PlayLevelTwoTransition(null, null);
    }

    public void PlayLevelTwoTransition(
        Action onBlackout,
        Action onComplete)
    {
        if (levelTwoTransitionRunning)
            return;

        if (fadePanel == null ||
            fadePanel.GetComponent<Image>() == null)
        {
            Debug.LogWarning(
                "Fade Panel missing. " +
                "Skipping Level 2 animation.");

            onBlackout?.Invoke();
            onComplete?.Invoke();

            return;
        }

        EnsureFadePanelIndependent();

        StartCoroutine(
            LevelTwoTransition(
                onBlackout,
                onComplete));
    }

    // ======================================
    // FADE PANEL HIERARCHY SAFETY
    // ======================================

    void EnsureFadePanelIndependent()
    {
        if (fadePanel == null ||
            blockerPanel == null)
            return;

        if (fadePanel.transform.IsChildOf(
            blockerPanel.transform))
        {
            Transform newParent =
                blockerPanel.transform.parent;

            fadePanel.transform.SetParent(
                newParent,
                true);

            Debug.Log(
                "Moved Fade Panel outside " +
                "Blocker Panel.");
        }
    }

    // ======================================
    // FIX CLINIC PANEL CLICK INPUT
    // ======================================

    void PrepareClinicPanelInput()
    {
        if (blockerPanel == null)
            return;

        // Decorative graphics can accidentally
        // block clicks on the Continue button.
        //
        // Disable raycasts on decorative graphics
        // while preserving Button graphics.

        Graphic[] graphics =
            blockerPanel.GetComponentsInChildren<Graphic>(
                true);

        foreach (Graphic graphic in graphics)
        {
            // Keep the root panel background
            // available to block clicks outside
            // the introduction.
            if (graphic.gameObject == blockerPanel)
                continue;

            graphic.raycastTarget = false;
        }

        // Re-enable the actual button graphics.
        Button[] buttons =
            blockerPanel.GetComponentsInChildren<Button>(
                true);

        foreach (Button button in buttons)
        {
            if (button.targetGraphic != null)
            {
                button.targetGraphic.raycastTarget = true;
            }
        }

        Debug.Log(
            "Clinic introduction buttons prepared.");
    }

    // ======================================
    // LEVEL 2 TRANSITION COROUTINE
    // ======================================

    IEnumerator LevelTwoTransition(
        Action onBlackout,
        Action onComplete)
    {
        levelTwoTransitionRunning = true;

        Image fadeImage =
            fadePanel.GetComponent<Image>();

        Time.timeScale = 0f;

        if (blockerPanel != null)
            blockerPanel.SetActive(false);

        fadePanel.SetActive(true);
        fadePanel.transform.SetAsLastSibling();

        // FIX:
        // The fade is visual only.
        // GameManager already blocks gameplay
        // inputs during the transition.
        fadeImage.raycastTarget = false;

        fadeImage.color =
            new Color(0f, 0f, 0f, 0f);

        // STEP 1:
        // Fade Havana to black.
        yield return FadeLevelImage(
            fadeImage, 0f, 1f);

        // STEP 2:
        // Switch the game to Level 2.
        onBlackout?.Invoke();

        // STEP 3:
        // Show the Clinic introduction.
        if (blockerPanel != null)
        {
            blockerPanel.SetActive(true);

            // Keep the introduction above
            // the fade visually.
            blockerPanel.transform.SetAsLastSibling();

            // FIX:
            // Stop decorative images/text
            // from stealing button clicks.
            PrepareClinicPanelInput();

            Debug.Log(
                "Clinic introduction displayed. " +
                "Waiting for Continue.");

            // The existing Continue button
            // deactivates Blocker Panel.
            while (blockerPanel.activeSelf)
            {
                yield return null;
            }

            Debug.Log(
                "Clinic Continue button pressed.");
        }
        else
        {
            Debug.LogWarning(
                "No Blocker Panel assigned.");
        }

        // STEP 4:
        // Place the fade above the gameplay.
        fadePanel.transform.SetAsLastSibling();

        // STEP 5:
        // Reveal Level 2.
        yield return FadeLevelImage(
            fadeImage, 1f, 0f);

        // STEP 6:
        // Restore gameplay.
        fadeImage.raycastTarget = false;
        fadePanel.SetActive(false);

        Time.timeScale = 1f;

        levelTwoTransitionRunning = false;

        onComplete?.Invoke();

        Debug.Log(
            "Level 2 transition complete.");
    }

    // ======================================
    // FADE HELPER
    // ======================================

    IEnumerator FadeLevelImage(
        Image image,
        float startAlpha,
        float endAlpha)
    {
        float elapsed = 0f;

        float duration =
            Mathf.Max(0.01f, levelFadeDuration);

        image.color =
            new Color(0f, 0f, 0f, startAlpha);

        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime;

            float progress =
                Mathf.Clamp01(elapsed / duration);

            image.color = new Color(
                0f,
                0f,
                0f,
                Mathf.Lerp(
                    startAlpha,
                    endAlpha,
                    progress));

            yield return null;
        }

        image.color =
            new Color(0f, 0f, 0f, endAlpha);
    }

    // ======================================
    // RANDOM ENCOUNTERS
    // ======================================

    public void ShowEncounter(
        EventManager events,
        ResourceManager resources,
        int level,
        int day)
    {
        SetGameplayAppearance(true);
        HideFeedback();
        HideActionButtons();

        ToggleMenuButtons(false);

        UpdateResources(resources, level, day);

        eventPanel.SetActive(true);

        eventDescriptionText.text =
            events.GetEventDescription();

        SetButton(
            choice1Button,
            true,
            events.GetChoiceText(1));

        SetButton(
            choice2Button,
            true,
            events.GetChoiceText(2));

        SetButton(
            choice3Button,
            true,
            events.GetChoiceText(3));

        SetEventTooltipsEnabled(true);
    }

    // ======================================
    // GAME OVER
    // ======================================

    public void ShowGameOver(
        string reason,
        int level,
        int day)
    {
        SetEventTooltipsEnabled(false);

        SetGameplayAppearance(false);
        HideFeedback();
        HideActionButtons();
        HideResources();

        ToggleMenuButtons(false);

        levelText.text = "";
        dayText.text = "";

        eventPanel.SetActive(true);

        eventDescriptionText.text =
            "GAME OVER\n\n" +
            reason + "\n\n" +
            "You made it to Level " +
            level + " - Day " + day +
            "\n\nYour journey has ended.";

        SetButton(
            choice1Button,
            true,
            "Retry");

        SetButton(
            choice2Button,
            true,
            "Main Menu");

        SetButton(
            choice3Button,
            false,
            "");
    }

    // ======================================
    // VICTORY
    // ======================================

    public void ShowVictory(
        ResourceManager resources)
    {
        SetEventTooltipsEnabled(false);

        SetGameplayAppearance(false);
        HideFeedback();
        HideActionButtons();
        HideResources();

        ToggleMenuButtons(false);

        levelText.text = "";
        dayText.text = "";

        eventPanel.SetActive(true);

        eventDescriptionText.text =
            "YOU SURVIVED!\n\n" +
            "You completed both 14-day levels.\n\n" +
            "Final Health: " + resources.Health + "\n" +
            "Remaining Food: " + resources.Food + "\n" +
            "Remaining Money: $" + resources.Money + "\n" +
            "Clinic Condition: " +
            resources.ClinicCondition;

        SetButton(
            choice1Button,
            true,
            "Play Again");

        SetButton(
            choice2Button,
            true,
            "Main Menu");

        SetButton(
            choice3Button,
            false,
            "");
    }
}
