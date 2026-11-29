using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class cardSpawner : MonoBehaviour
{
    public static cardSpawner Instance;

    [Header("Card Slots")]
    [SerializeField] private Transform container;
    [SerializeField] private GameObject cardSlotPrefab;

    [SerializeField] private TMP_Text cardTitle;

    [Header("Hover Tooltip")]
    [SerializeField] private RectTransform tooltipPanel;
    [SerializeField] private TMP_Text tooltipText;
    [SerializeField] private float verticalOffset = 12f;

    private readonly List<CardEntry> cards = new List<CardEntry>();
    private Canvas rootCanvas;

    private struct CardEntry
    {
        public Sprite Sprite;
        public string Title;
        public string Description;
    }

    void Awake()
    {
        Instance = this;
        if (tooltipPanel != null)
        {
            rootCanvas = tooltipPanel.GetComponentInParent<Canvas>();
            tooltipPanel.gameObject.SetActive(false);
        }
    }

    public void AddCard(Sprite sprite, string cardDescription = "", string cardTitle = "")
    {
        if (sprite == null) return;
        cards.Add(new CardEntry { Sprite = sprite, Description = cardDescription });

        GameObject slot = Instantiate(cardSlotPrefab, container);
        slot.GetComponent<Image>().sprite = sprite;

        CardHoverTrigger trigger = slot.GetComponent<CardHoverTrigger>();

        TMP_Text label = slot.GetComponentInChildren<TMP_Text>(true);
        if (label != null) label.text = cardTitle;

        if (trigger == null)
        {
            trigger = slot.AddComponent<CardHoverTrigger>();
        }
        trigger.Initialize(cardDescription);
    }

    public void ShowTooltip(string cardDescription, RectTransform targetCard)
    {
        Debug.Log($"Hovering card, desc='{cardDescription}'");
        if (tooltipPanel == null || tooltipText == null || targetCard == null) return;
        if (string.IsNullOrWhiteSpace(cardDescription))
        {
            HideTooltip();
            return;
        }

        tooltipText.text = cardDescription;
        tooltipPanel.gameObject.SetActive(true);
        tooltipPanel.SetAsLastSibling();

        PositionAboveCard(targetCard);
    }

    public void HideTooltip()
    {
        if (tooltipPanel != null)
        {
            tooltipPanel.gameObject.SetActive(false);
        }
    }

    private void PositionAboveCard(RectTransform targetCard)
    {
        LayoutRebuilder.ForceRebuildLayoutImmediate(tooltipPanel);

        Vector3[] corners = new Vector3[4];
        targetCard.GetWorldCorners(corners);
        Vector3 topCenterWorld = (corners[1] + corners[2]) * 0.5f;
        topCenterWorld.y += verticalOffset;

        Camera eventCam = (rootCanvas != null && rootCanvas.renderMode != RenderMode.ScreenSpaceOverlay)
            ? rootCanvas.worldCamera
            : null;

        RectTransform parentRect = tooltipPanel.parent as RectTransform;
        if (parentRect != null && RectTransformUtility.ScreenPointToLocalPointInRectangle(
                parentRect,
                RectTransformUtility.WorldToScreenPoint(eventCam, topCenterWorld),
                eventCam,
                out Vector2 localPoint))
        {
            tooltipPanel.anchoredPosition = localPoint;
        }
        else
        {
            tooltipPanel.position = topCenterWorld;
        }
    }
}