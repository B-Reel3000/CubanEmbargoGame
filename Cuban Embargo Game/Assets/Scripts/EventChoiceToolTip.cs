
using UnityEngine;
using UnityEngine.EventSystems;
using TMPro;

public class EventChoiceTooltip : MonoBehaviour,
    IPointerEnterHandler,
    IPointerExitHandler,
    IPointerClickHandler
{
    [Header("Event References")]
    [SerializeField] private EventManager eventManager;

    [Header("Choice Number")]
    [SerializeField, Range(1, 3)]
    private int choiceNumber = 1;

    [Header("Tooltip UI")]
    [SerializeField] private TMP_Text tooltipText;

    private void Awake()
    {
        HideTooltip();
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (eventManager == null || tooltipText == null)
            return;

        string description =
            eventManager.GetChoiceTooltip(choiceNumber);

        if (string.IsNullOrEmpty(description))
            return;

        tooltipText.text = description;
        tooltipText.gameObject.SetActive(true);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        HideTooltip();
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        HideTooltip();
    }

    private void OnDisable()
    {
        HideTooltip();
    }

    private void HideTooltip()
    {
        if (tooltipText != null)
        {
            tooltipText.text = "";
            tooltipText.gameObject.SetActive(false);
        }
    }
}
