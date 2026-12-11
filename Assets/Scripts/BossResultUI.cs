using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class BossResultUI : MonoBehaviour
{
    public static BossResultUI Instance;

    [SerializeField] private GameObject panel;
    [SerializeField] private TMP_Text titleText;
    [SerializeField] private TMP_Text detailText;

    void Awake()
    {
        Instance = this;
        panel.SetActive(false);
    }

    public void Show(bool won, int score, int needed)
    {
        score -= CardChoiceUI.Instance.lostPoints;
        titleText.text = won ? "VICTORY!" : "FAILURE\n BIG CORP WINS. AGAIN.";
        detailText.text = $"Score {score} / {needed} needed";
        panel.SetActive(true);
    }

    public void Restart()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}