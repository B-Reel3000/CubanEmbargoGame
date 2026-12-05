
using UnityEngine;
using System.Collections.Generic;

public class GameManager : MonoBehaviour
{
    private enum GameState
    {
        Menu,
        Intro,
        Help,
        Credits,
        Playing,
        EventChoice,
        Transitioning,
        GameOver,
        Victory
    }

    [Header("Cameras")]
    [SerializeField] private Camera lv1Camera;
    [SerializeField] private Camera lv2Camera;

    [Header("Pause")]
    [SerializeField] private GameObject pausePanel;

    [Header("Game Systems")]
    [SerializeField] private ResourceManager resources;
    [SerializeField] private EventManager events;
    [SerializeField] private UIManager ui;

    [Header("Introduction")]
    [SerializeField] private IntroTransition introTransition;

    [Header("Level Environments (Optional)")]
    [SerializeField] private GameObject havanaEnvironment;
    [SerializeField] private GameObject ruralClinicEnvironment;

    private GameState state = GameState.Menu;

    private int level;
    private int day;

    private const int DaysPerLevel = 14;
    private const float EventChance = 0.25f;

    private string pendingActionDescription;

    // ======================================
    // RESOURCE SNAPSHOT
    // ======================================

    private struct ResourceSnapshot
    {
        public int money;
        public int food;
        public int fuel;
        public int medicine;
        public int health;
        public int clinic;
    }

    private ResourceSnapshot dayStartResources;

    // ======================================
    // INITIALIZATION
    // ======================================

    void Start()
    {
        pausePanel.SetActive(false);

        if (resources == null)
            resources = GetComponent<ResourceManager>();

        if (events == null)
            events = GetComponent<EventManager>();

        if (ui == null)
            ui = GetComponent<UIManager>();

        if (introTransition == null)
            introTransition = GetComponent<IntroTransition>();

        if (resources == null ||
            events == null ||
            ui == null)
        {
            Debug.LogError(
                "GameManager is missing required components!");

            enabled = false;
            return;
        }

        if (!ui.Initialize(this))
        {
            Debug.LogError(
                "Failed to initialize UIManager!");

            enabled = false;
            return;
        }

        Time.timeScale = 1f;

        ShowMenu();
    }

    // ======================================
    // MENU
    // ======================================

    public void ShowMenu()
    {
        state = GameState.Menu;

        ui.ShowMenu();
        ui.ToggleMenuButtons(true);
    }

    public void ShowHelp()
    {
        state = GameState.Help;
        ui.ShowHelp();
    }

    public void ShowCredits()
    {
        state = GameState.Credits;
        ui.ShowCredits();
    }

    public void QuitGame()
    {
        Application.Quit();
    }

    // ======================================
    // INTRODUCTION
    // ======================================

    public void StartIntro()
    {
        if (state == GameState.Intro)
            return;

        ui.ToggleMenuButtons(false);

        state = GameState.Intro;

        if (introTransition != null)
        {
            introTransition.PlayIntro(StartNewGame);
        }
        else
        {
            Debug.LogWarning(
                "IntroTransition missing. Starting directly.");

            StartNewGame();
        }
    }

    // ======================================
    // BUTTON HANDLING
    // ======================================

    public void OnActionButton(int buttonNumber)
    {
        if (state == GameState.Playing)
        {
            TakeAction(buttonNumber);
        }
    }

    public void OnChoiceButton(int choice)
    {
        if (state == GameState.Help ||
            state == GameState.Credits)
        {
            if (choice == 1)
                ShowMenu();

            return;
        }

        if (state == GameState.GameOver ||
            state == GameState.Victory)
        {
            if (choice == 1)
                StartNewGame();
            else if (choice == 2)
                ShowMenu();

            return;
        }

        if (state == GameState.EventChoice)
        {
            ResolveEncounter(choice);
        }
    }

    // ======================================
    // GAME START
    // ======================================

    void StartNewGame()
    {
        Time.timeScale = 1f;

        level = 1;
        day = 1;

        resources.ResetResources();

        pendingActionDescription = "";

        lv1Camera.enabled = true;
        lv2Camera.enabled = false;

        SetLevelEnvironment(1);

        ShowDay();
    }

    void ShowDay()
    {
        state = GameState.Playing;

        ui.ShowDay(resources, level, day);

        Debug.Log(
            "Level " + level +
            " - Day " + day +
            " / " + DaysPerLevel);
    }

    // ======================================
    // OPTIONAL ENVIRONMENT SWITCHING
    // ======================================

    void SetLevelEnvironment(int targetLevel)
    {
        if (havanaEnvironment == null ||
            ruralClinicEnvironment == null)
            return;

        havanaEnvironment.SetActive(targetLevel == 1);
        ruralClinicEnvironment.SetActive(targetLevel == 2);
    }

    // ======================================
    // RESOURCE TRACKING
    // ======================================

    ResourceSnapshot CaptureResources()
    {
        return new ResourceSnapshot
        {
            money = resources.Money,
            food = resources.Food,
            fuel = resources.Fuel,
            medicine = resources.Medicine,
            health = resources.Health,
            clinic = resources.ClinicCondition
        };
    }

    static void AddChange(
        List<string> changes,
        string label,
        int amount,
        bool currency = false)
    {
        if (amount == 0)
            return;

        string sign = amount > 0 ? "+" : "-";
        string prefix = currency ? "$" : "";

        changes.Add(
            label + " " +
            sign + prefix + Mathf.Abs(amount));
    }

    string GetNetResourceChanges()
    {
        List<string> changes = new List<string>();

        AddChange(
            changes,
            "Money",
            resources.Money - dayStartResources.money,
            true);

        AddChange(
            changes,
            "Food",
            resources.Food - dayStartResources.food);

        AddChange(
            changes,
            "Fuel",
            resources.Fuel - dayStartResources.fuel);

        AddChange(
            changes,
            "Medicine",
            resources.Medicine - dayStartResources.medicine);

        AddChange(
            changes,
            "Health",
            resources.Health - dayStartResources.health);

        if (level == 2)
        {
            AddChange(
                changes,
                "Clinic",
                resources.ClinicCondition -
                dayStartResources.clinic);
        }

        if (changes.Count == 0)
            return "No net resource changes.";

        return "Net changes: " +
            string.Join(" | ", changes);
    }

    // ======================================
    // DAILY ACTIONS
    // ======================================

    void TakeAction(int action)
    {
        dayStartResources = CaptureResources();

        switch (action)
        {
            // BUY FOOD
            case 1:
                if (!resources.SpendMoney(12))
                {
                    ui.ShowFeedback(
                        "Not enough money to buy food.");
                    return;
                }

                resources.AddFood(4);

                pendingActionDescription =
                    "Purchased 4 Food for $12.";
                break;

            // BUY FUEL
            case 2:
                if (!resources.SpendMoney(10))
                {
                    ui.ShowFeedback(
                        "Not enough money to buy fuel.");
                    return;
                }

                resources.AddFuel(2);

                pendingActionDescription =
                    "Purchased 2 Fuel for $10.";
                break;

            // BUY MEDICINE
            case 3:
                if (!resources.SpendMoney(15))
                {
                    ui.ShowFeedback(
                        "Not enough money to buy medicine.");
                    return;
                }

                resources.AddMedicine(2);

                pendingActionDescription =
                    "Purchased 2 Medicine for $15.";
                break;

            // WORK
            case 4:
                resources.AddMoney(18);
                resources.ChangeHealth(-5);

                pendingActionDescription =
                    "Worked: +$18, -5 Health.";
                break;

            // REST
            case 5:
                resources.ChangeHealth(8);

                pendingActionDescription =
                    "Rested: +8 Health.";
                break;

            // SEEK ASSISTANCE
            case 6:
                if (Random.value < 0.5f)
                {
                    resources.AddFood(3);

                    pendingActionDescription =
                        "Assistance succeeded: +3 Food.";
                }
                else
                {
                    pendingActionDescription =
                        "No community assistance was available.";
                }
                break;

            // USE MEDICINE / TREAT PATIENTS
            case 7:
                if (!resources.UseMedicine(1))
                {
                    ui.ShowFeedback(
                        "Not enough Medicine. " +
                        "Treatment requires 1 Medicine.");
                    return;
                }

                if (level == 1)
                {
                    resources.ChangeHealth(20);

                    pendingActionDescription =
                        "Used 1 Medicine: +20 Health.";
                }
                else
                {
                    resources.ChangeClinic(12);

                    pendingActionDescription =
                        "Treated patients: " +
                        "-1 Medicine, +12 Clinic.";
                }
                break;

            default:
                return;
        }

        resources.ApplyDailyCosts(level, day);

        pendingActionDescription +=
            "\n" + resources.LastDailyReport;

        if (CheckGameOver())
            return;

        if (day > 1 && Random.value < EventChance)
        {
            BeginEncounter();
        }
        else
        {
            FinishDay(pendingActionDescription);
        }
    }

    // ======================================
    // RANDOM EVENTS
    // ======================================

    void BeginEncounter()
    {
        state = GameState.EventChoice;

        events.GenerateEvent(level);

        ui.ShowEncounter(
            events,
            resources,
            level,
            day);

        Debug.Log(
            "Encounter: " +
            events.GetEventDescription());
    }

    void ResolveEncounter(int choice)
    {
        if (choice < 1 || choice > 3)
            return;

        string eventName =
            events.GetEventDescription().Split('\n')[0];

        string selectedChoice =
            events.GetChoiceText(choice);

        string actualOutcome =
            events.ResolveEvent(choice, resources);

        string feedback =
            pendingActionDescription +
            "\nEvent: " + eventName +
            "\nChoice: " + selectedChoice +
            "\nResult: " + actualOutcome;

        FinishDay(feedback);
    }

    // ======================================
    // GAME OVER CONDITIONS
    // ======================================

    bool CheckGameOver()
    {
        if (resources.Health <= 0)
        {
            GameOver(
                "Your family's health reached zero.");
            return true;
        }

        if (level == 2 &&
            resources.ClinicCondition <= 0)
        {
            GameOver(
                "The clinic could no longer operate.");
            return true;
        }

        return false;
    }

    // ======================================
    // END DAY
    // ======================================

    void FinishDay(string feedbackDescription)
    {
        if (CheckGameOver())
            return;

        string dailyFeedback =
            feedbackDescription +
            "\n" + GetNetResourceChanges();

        Debug.Log(
            "End of Level " + level +
            ", Day " + day);

        day++;

        if (day > DaysPerLevel)
        {
            if (level == 1)
            {
                StartLevelTwo();
            }
            else
            {
                WinGame();
            }

            return;
        }

        ShowDay();

        ui.ShowFeedback(dailyFeedback);
    }

    // ======================================
    // LEVEL 2 TRANSITION
    // ======================================

    void StartLevelTwo()
    {
        state = GameState.Transitioning;

        Debug.Log(
            "Havana completed. Starting Level 2 transition.");

        // Keep your teammate's original
        // transition exactly as it is.
        ui.LevelTwoIntroPanel();

        SwitchToLevelTwo();
    }

    void SwitchToLevelTwo()
    {
        level = 2;
        day = 1;

        // Carry over existing resources.
        resources.AddMoney(25);
        resources.AddFood(6);
        resources.AddFuel(2);
        resources.AddMedicine(2);

        SetLevelEnvironment(2);

        // Prepare the existing Level 2 UI.
        ui.ShowDay(resources, level, day);

        // ==================================
        // FIX: LEVEL 2 GAMEPLAY STATE
        // ==================================

        // Previously this was set back to
        // GameState.Transitioning, which made
        // every Level 2 action button do nothing.
        //
        // The original UIManager still handles
        // the fade and Continue introduction.
        // We only need to unlock the game state.

        state = GameState.Playing;

        Debug.Log(
            "Level 2 initialized: Rural Clinic. " +
            "Gameplay state is Playing.");
    }

    // ======================================
    // GAME OVER / VICTORY
    // ======================================

    void GameOver(string reason)
    {
        state = GameState.GameOver;

        ui.ShowGameOver(reason, level, day);

        Debug.Log("Game Over: " + reason);
    }

    void WinGame()
    {
        state = GameState.Victory;

        ui.ShowVictory(resources);

        Debug.Log(
            "Victory! Both 14-day levels completed.");
    }

    // ======================================
    // PAUSE MENU
    // ======================================

    private void Update()
    {
        if (state == GameState.Playing && (Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.Q) ) )
        {
            if (pausePanel.activeInHierarchy)
            {
                pausePanel.SetActive(false);
            }
            else
            {
                pausePanel.SetActive(true);
            }
        }
    }
}
