using UnityEngine;

public class SC_ToggleFullscreen : MonoBehaviour
{
    public void SetFullscreen(bool fullscreen)
    {
        Screen.fullScreen = fullscreen;
    }
}