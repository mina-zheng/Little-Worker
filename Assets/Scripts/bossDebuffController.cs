using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class bossDebuffController : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [SerializeField] private GameObject panel;
    [SerializeField] private Image cardImage;
    [SerializeField] private TMP_Text nameText;
    [SerializeField] private TMP_Text descriptionText;
    void Start()
    {
        var blind = GameManager.Instance.currentBlind;
        var all = Resources.LoadAll<Sprite>("bossCards/boss_cards");
        Debug.Log($"loaded {all.Length} sprites: {string.Join(", ", all.Select(s => s.name))}");
        Debug.Log($"looking for '{blind.Name}', found: {blind.Image != null}");
        foreach (var s in all)
            Debug.Log($"slice [{s.name}] len={s.name.Length}");
        Debug.Log($"blind [{blind.Name}] len={blind.Name.Length}");
        cardImage.sprite = blind.Image;
        cardImage.preserveAspect = true;
        nameText.text = blind.Name;
        descriptionText.text = blind.Description;

        panel.SetActive(true);
    }

    // Update is called once per frame
    public void Close()
    {
        panel.SetActive(false);
    }
}
