using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CardChoiceUI : MonoBehaviour
{
    public static CardChoiceUI Instance;
    public bool IsOpen { get; private set; }

    [Header("Panel")]
    [SerializeField] private GameObject panel;

    [Header("Card 1")]
    [SerializeField] private Button button1;
    [SerializeField] private Image art1;
    [SerializeField] private TMP_Text name1;
    [SerializeField] private TMP_Text desc1;

    [SerializeField] private TMP_Text policy1;

    [Header("Card 2")]
    [SerializeField] private Button button2;
    [SerializeField] private Image art2;
    [SerializeField] private TMP_Text name2;
    [SerializeField] private TMP_Text desc2;
    [SerializeField] private TMP_Text policy2;

    public GameObject darkOverlay;
    public GameObject cardSelectionPanel;


    void Awake()
    {
        Instance = this;
        panel.SetActive(false);
    }

    public void OpenSelection()
    {
        darkOverlay.SetActive(true);
        cardSelectionPanel.SetActive(true);
    }

    public void CloseSelection()
    {
        darkOverlay.SetActive(false);
        cardSelectionPanel.SetActive(false);
    }

    public void Show(card a, card b)
    {
        Fill(art1, name1, desc1, policy1, a);
        Fill(art2, name2, desc2, policy2, b);

        button1.onClick.RemoveAllListeners();
        button1.onClick.AddListener(() => Pick(a, b));
        button2.onClick.RemoveAllListeners();
        button2.onClick.AddListener(() => Pick(b, a));

        panel.SetActive(true);
        IsOpen = true;
        OpenSelection();
    }

    void Fill(Image art, TMP_Text nameText, TMP_Text descText, TMP_Text policyText, card c)
    {
        art.sprite = c.cardArt;
        art.preserveAspect = true;
        nameText.text = c.cardName;
        descText.text = c.cardDescription;
        policyText.text = c.cardPolicy.ToString();
    }

    void Pick(card chosen, card other)
    {
        cardSpawner.Instance?.HideTooltip();
        GameManager.Instance.AddCard(chosen);
        cardSpawner.Instance?.AddCard(chosen.cardArt, $"{chosen.cardPolicy}\n{chosen.cardDescription}", chosen.cardName);
        GameManager.Instance.Return(other); 
        panel.SetActive(false);
        IsOpen = false;
        CloseSelection();
        Debug.Log(GameManager.Instance.points);

    }
}