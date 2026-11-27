using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class cardSpawner : MonoBehaviour
{
    public static cardSpawner Instance;

    [SerializeField] private Transform container;      // drag the yellow panel here
    [SerializeField] private GameObject cardSlotPrefab; // the CardSlot prefab

    private readonly List<Sprite> cards = new List<Sprite>();

    void Awake() { Instance = this; }

    public void AddCard(Sprite sprite)
    {
        if (sprite == null) return;
        cards.Add(sprite);

        GameObject slot = Instantiate(cardSlotPrefab, container);
        slot.GetComponent<Image>().sprite = sprite;
    }
}