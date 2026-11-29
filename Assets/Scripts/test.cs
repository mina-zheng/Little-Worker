using UnityEngine;

public class CamDebug : MonoBehaviour
{
    void OnGUI()
    {
        var cam = Camera.main;
        GUI.Label(new Rect(10, 10, 800, 60),
            $"ortho={cam.orthographicSize:F2}  aspect={cam.aspect:F2}  screen={Screen.width}x{Screen.height}  cams={Camera.allCamerasCount}");
    }
}