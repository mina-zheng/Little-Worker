using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

public class CardClickDetail : MonoBehaviour, IPointerClickHandler
{
    private string cardTitle;
    private string cardDescription;
    private GameObject detailPanel;
    private TMP_Text detailTitleText;
    private TMP_Text detailDescriptionText;

    public void Initialize(
        string title,
        string description,
        GameObject panel,
        TMP_Text titleText,
        TMP_Text descriptionText)
    {
        cardTitle = title;
        cardDescription = description;
        detailPanel = panel;
        detailTitleText = titleText;
        detailDescriptionText = descriptionText;
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (detailPanel == null || detailDescriptionText == null) return;

        bool isSameCardOpen = detailPanel.activeSelf && detailDescriptionText.text == cardDescription;
        if (isSameCardOpen)
        {
            detailPanel.SetActive(false);
            return;
        }

        if (detailTitleText != null)
        {
            detailTitleText.text = cardTitle;
        }
        detailDescriptionText.text = cardDescription;
        detailPanel.SetActive(true);
    }
}