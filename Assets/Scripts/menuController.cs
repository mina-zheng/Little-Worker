using UnityEngine;
using UnityEngine.InputSystem;

public class menuController : MonoBehaviour
{
    public GameObject menuCanvas;
    public GameObject handCanvas;

    private int currentState = 0;
    void Start()
    {
        UpdateUI();
    }

    public void cycle()
    {
        currentState = (currentState + 1) % 3;
        UpdateUI();
    }

    void Update()
    {
        if (Keyboard.current != null &&
            Keyboard.current.tabKey.wasPressedThisFrame)
        {
            cycle();
        }
    }
    void UpdateUI()
    {

        switch (currentState)
        {
            case 0:
                menuCanvas.SetActive(false);
                handCanvas.SetActive(false);
                break;
            case 1:
                handCanvas.SetActive(true);
                menuCanvas.SetActive(false);
                break;
            case 2:
                handCanvas.SetActive(false);
                menuCanvas.SetActive(true);
                break;
        }
    }

}