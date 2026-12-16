using System.Collections.Generic;
using UnityEngine;

public class SC_Rest : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private SC_StatsSliders _statsSliders;

    [Header("Events")]
    [SerializeField] private List<SC_EventData> _events;

    [Header("Time")]
    [SerializeField, Min(0f)] private float _timeCost = 2f;
    [SerializeField, Range(0f, 24f)] private float _wakeUpHour = 8f;

    [Header("Energy")]
    [SerializeField, Range(0f, 1f)] private float _energyRecovery = 0.25f;
    [SerializeField, Range(0f, 1f)] private float _sleepEnergyRecovery = 0.75f;

    public void Rest()
    {
        if (SC_EventManager.Instance == null || SC_DayNight.Instance == null)
            return;

        SC_DayNight dayNight = SC_DayNight.Instance;

        float currentTime = dayNight.TimeOfDay;
        float nightStart = dayNight.LowerIntensityHour;
        float sunrise = dayNight.RaiseIntensityHour;

        float timeSinceNight = Mathf.Repeat(currentTime - nightStart, 24f);
        float nightDuration = Mathf.Repeat(sunrise - nightStart, 24f);

        bool isNight = timeSinceNight < nightDuration;
        bool canSleep = isNight && timeSinceNight >= 1f / 60f;

        float timeToAdd = canSleep
            ? Mathf.Repeat(_wakeUpHour - currentTime, 24f)
            : _timeCost;

        float energyToRecover = canSleep
            ? _sleepEnergyRecovery
            : _energyRecovery;

        dayNight.AddTime(timeToAdd);

        if (_statsSliders != null)
            _statsSliders.ApplyChanges(0f, 0f, 0f, energyToRecover);

        if (_events == null || _events.Count == 0)
            return;

        SC_EventData eventData = _events[Random.Range(0, _events.Count)];

        SC_EventManager.Instance.ShowEvent(eventData);
    }
}