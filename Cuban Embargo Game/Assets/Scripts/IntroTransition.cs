
using UnityEngine;
using TMPro;
using System;
using System.Collections;

public class IntroTransition : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private CanvasGroup introBackground;
    [SerializeField] private CanvasGroup introTextGroup;
    [SerializeField] private TMP_Text introText;

    [Header("Transition Timing")]
    [SerializeField] private float fadeDuration = 0.8f;
    [SerializeField] private float readingDuration = 10f;

    [Header("Introduction Message")]
    [SerializeField, TextArea(5, 12)]
    private string introMessage =
        "CUBA - PRESENT DAY\n\n" +

        "Since 1962, the United States has maintained " +
        "broad trade restrictions on Cuba. These " +
        "restrictions, alongside domestic economic " +
        "challenges and fuel shortages, have placed " +
        "pressure on everyday life.\n\n" +

        "You are responsible for a family living " +
        "in Havana. Manage food, fuel, medicine, " +
        "money, and health while navigating " +
        "shortages and difficult decisions.\n\n" +

        "YOUR OBJECTIVE:\n" +
        "Survive fourteen days in Havana, " +
        "then help keep a rural clinic operational " +
        "for another fourteen days.";

    private bool isPlaying;

    // ======================================
    // INITIALIZATION
    // ======================================

    void Awake()
    {
        if (introBackground != null)
        {
            introBackground.alpha = 0f;
            introBackground.blocksRaycasts = false;

            introBackground.gameObject.SetActive(false);
        }
    }

    // ======================================
    // PLAY INTRODUCTION
    // ======================================

    public void PlayIntro(Action startGameplay)
    {
        if (isPlaying)
            return;

        if (introBackground == null ||
            introTextGroup == null ||
            introText == null)
        {
            Debug.LogError(
                "IntroTransition has missing UI references!");

            // Allow the game to start even
            // if the introduction is misconfigured.
            startGameplay?.Invoke();

            return;
        }

        StartCoroutine(
            IntroSequence(startGameplay));
    }

    // ======================================
    // INTRODUCTION SEQUENCE
    // ======================================

    IEnumerator IntroSequence(Action startGameplay)
    {
        isPlaying = true;

        // Activate introduction overlay.
        introBackground.gameObject.SetActive(true);

        introBackground.transform.SetAsLastSibling();

        introBackground.alpha = 0f;
        introTextGroup.alpha = 0f;

        introBackground.blocksRaycasts = true;

        // Set introduction message.
        introText.text = introMessage;

        // ==================================
        // STEP 1: FADE MENU TO BLACK
        // ==================================

        yield return FadeGroup(
            introBackground,
            0f,
            1f);

        // ==================================
        // STEP 2: FADE TEXT IN
        // ==================================

        yield return FadeGroup(
            introTextGroup,
            0f,
            1f);

        // ==================================
        // STEP 3: DISPLAY INTRODUCTION
        // ==================================

        yield return new WaitForSecondsRealtime(
            readingDuration);

        // ==================================
        // STEP 4: FADE TEXT OUT
        // ==================================

        yield return FadeGroup(
            introTextGroup,
            1f,
            0f);

        // ==================================
        // STEP 5: START GAMEPLAY
        // ==================================

        // Start gameplay while screen is black.
        startGameplay?.Invoke();

        // ==================================
        // STEP 6: REVEAL GAMEPLAY
        // ==================================

        yield return FadeGroup(
            introBackground,
            1f,
            0f);

        // ==================================
        // CLEAN UP
        // ==================================

        introBackground.blocksRaycasts = false;

        introBackground.gameObject.SetActive(false);

        isPlaying = false;
    }

    // ======================================
    // FADE HELPER
    // ======================================

    IEnumerator FadeGroup(
        CanvasGroup group,
        float startAlpha,
        float endAlpha)
    {
        float elapsed = 0f;

        float duration =
            Mathf.Max(0.01f, fadeDuration);

        group.alpha = startAlpha;

        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime;

            float progress =
                Mathf.Clamp01(elapsed / duration);

            group.alpha = Mathf.Lerp(
                startAlpha,
                endAlpha,
                progress);

            yield return null;
        }

        group.alpha = endAlpha;
    }
}
