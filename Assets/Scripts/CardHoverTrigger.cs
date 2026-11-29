using UnityEngine;
using UnityEngine.EventSystems;

public class CardHoverTrigger : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    private string description;
    private RectTransform rectTransform;

    void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
    }

    public void Initialize(string cardDescription)
    {
        description = cardDescription;
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        cardSpawner.Instance?.ShowTooltip(description, rectTransform);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        cardSpawner.Instance?.HideTooltip();
    }

    void OnDisable()
    {
        cardSpawner.Instance?.HideTooltip();
    }
}