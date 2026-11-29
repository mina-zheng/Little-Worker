using UnityEngine;
using UnityEngine.EventSystems;
using TMPro; 

public class HoverTextColor : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public TMP_Text textComponent;
    public Color normalColor = Color.white;
    public Color hoverColor = Color.yellow;

    void Awake()
    {
        if (textComponent == null)
            textComponent = GetComponent<TMP_Text>();

        textComponent.color = normalColor;
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        textComponent.color = hoverColor;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        textComponent.color = normalColor;
    }
}