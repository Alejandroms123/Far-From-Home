using System.Collections.Generic;
using UnityEngine;

public class SC_CellEventTrigger : MonoBehaviour
{
    [Header("Events")]
    [SerializeField] private List<SC_EventData> _events;

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player"))
            return;

        if (SC_EventManager.Instance == null)
            return;

        if (SC_EventManager.Instance.IsEventActive)
            return;

        if (_events == null || _events.Count == 0)
            return;

        List<SC_EventData> availableEvents = new List<SC_EventData>();

        foreach (SC_EventData eventData in _events)
        {
            if (eventData == null)
                continue;

            if (SC_EventManager.Instance.CheckEventCondition(eventData))
                availableEvents.Add(eventData);
        }

        if (availableEvents.Count == 0)
            return;

        SC_EventData selectedEvent =
            availableEvents[Random.Range(0, availableEvents.Count)];

        SC_EventManager.Instance.ShowEvent(selectedEvent);
    }

}