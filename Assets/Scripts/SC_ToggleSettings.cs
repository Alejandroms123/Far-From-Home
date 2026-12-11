using UnityEngine;
using UnityEngine.InputSystem;

public class SC_ToggleSettings : MonoBehaviour
{
    [SerializeField] private GameObject _settingsPanel;

    private void Update()
    {
        if (Keyboard.current != null &&
            Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            _settingsPanel.SetActive(!_settingsPanel.activeSelf);
        }
    }
}