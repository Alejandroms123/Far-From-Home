using UnityEngine;

public class SC_EndTrigger : MonoBehaviour
{
    [Header("Final Event")]
    [SerializeField] private SC_EventData _endEvent;

    private bool _hasTriggered;

    private void OnTriggerEnter(Collider other)
    {
        if (_hasTriggered || !other.CompareTag("Player"))
            return;

        if (_endEvent == null)
            return;

        if (SC_EventManager.Instance == null)
            return;

        _hasTriggered = true;

        SC_EventManager.Instance.ShowFinalEvent(_endEvent);
    }
}