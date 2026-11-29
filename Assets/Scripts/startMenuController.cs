using UnityEngine;
using UnityEngine.SceneManagement;
public class startMenuController : MonoBehaviour
{
   public void OnStartClient()
    {
        SceneManager.LoadScene("gameScene");

    }
}
