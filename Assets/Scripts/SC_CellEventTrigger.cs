using System.Collections.Generic;
using UnityEngine;

public class SC_CellEventTrigger : MonoBehaviour
{
    [Header("Cell Events")]
    [SerializeField] private List<SC_EventData> _events;

    private bool _hasTriggered;

    private void OnTriggerEnter(Collider other)
    {
        if (_hasTriggered || !other.CompareTag("Player"))
            return;

        if (SC_EventManager.Instance == null)
            return;

        if (SC_EventManager.Instance.IsEventActive)
            return;

        if (_events == null || _events.Count == 0)
            return;

        List<SC_EventData> validEvents = new List<SC_EventData>();

        foreach (SC_EventData eventData in _events)
        {
            if (eventData != null)
                validEvents.Add(eventData);
        }

        if (validEvents.Count == 0)
            return;

        SC_EventData selectedEvent = validEvents[Random.Range(0, validEvents.Count)];

        _hasTriggered = true;

        SC_EventManager.Instance.ShowEvent(selectedEvent);
    }
}