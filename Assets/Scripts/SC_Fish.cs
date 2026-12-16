using System.Collections.Generic;
using UnityEngine;

public class SC_Fish : MonoBehaviour
{
    [Header("Events")]
    [SerializeField] private List<SC_EventData> _events;

    public void Fish()
    {
        if (SC_EventManager.Instance == null)
            return;

        if (_events == null || _events.Count == 0)
            return;

        SC_EventData eventData = _events[Random.Range(0, _events.Count)];

        SC_EventManager.Instance.ShowEvent(eventData);
    }
}