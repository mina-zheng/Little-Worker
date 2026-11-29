using UnityEngine;
using UnityEngine.InputSystem;

public class menuController : MonoBehaviour
{
    public GameObject menuCanvas;

    public GameObject referenceMenu;
    private bool currentState = false;
    void Start()
    {
        menuCanvas.SetActive(false);
        referenceMenu.SetActive(false);
    }

    void Update()
    {
        if (Keyboard.current != null && Keyboard.current.tabKey.wasPressedThisFrame)
        {
            menuCanvas.SetActive(!menuCanvas.activeSelf);
        }
        if (Keyboard.current != null && Keyboard.current.hKey.wasPressedThisFrame)
        {
            referenceMenu.SetActive(!referenceMenu.activeSelf);
        }
    }

}