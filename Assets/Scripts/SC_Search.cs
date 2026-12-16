using System.Collections.Generic;
using UnityEngine;

public class SC_Search : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private SC_StatsSliders _statsSliders;

    [Header("Events")]
    [SerializeField] private List<SC_EventData> _events;

    [Header("Time")]
    [SerializeField, Min(0f)] private float _timeCost = 1f;

    [Header("Energy")]
    [SerializeField, Range(0f, 1f)] private float _energyCost = 0.05f;

    public void Search()
    {
        if (SC_EventManager.Instance == null)
            return;

        if (SC_DayNight.Instance != null)
            SC_DayNight.Instance.AddTime(_timeCost);

        if (_statsSliders != null)
            _statsSliders.ApplyChanges(0f, 0f, 0f, -_energyCost);

        if (_events == null || _events.Count == 0)
            return;

        SC_EventData eventData = _events[Random.Range(0, _events.Count)];

        SC_EventManager.Instance.ShowEvent(eventData);
    }
}