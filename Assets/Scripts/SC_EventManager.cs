using System;
using System.Collections.Generic;
using UnityEngine;

public class SC_EventManager : MonoBehaviour
{
    public static SC_EventManager Instance { get; private set; }

    [Header("Events")]
    [SerializeField] private List<SC_EventData> _events;

    [Header("Night Condition")]
    [SerializeField, Range(0f, 24f)] private float _nightStartHour = 20f;
    [SerializeField, Range(0f, 24f)] private float _nightEndHour = 6f;

    [Header("UI")]
    [SerializeField] private GameObject _eventPanel;
    [SerializeField] private SC_EventCard _eventCard;
    [SerializeField] private SC_StatsSliders _statsSliders;

    public bool IsEventActive { get; private set; }

    public event Action<SC_EventData, bool> OnDecisionMade;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        _eventPanel.SetActive(false);
    }

    public void ShowRandomEvent()
    {
        ShowRandomEvent(false);
    }

    public void ShowSearchEvent()
    {
        ShowRandomEvent(true);
    }

    private void ShowRandomEvent(bool search)
    {
        if (IsEventActive)
            return;

        List<SC_EventData> validEvents = new List<SC_EventData>();

        foreach (SC_EventData eventData in _events)
        {
            if (eventData == null)
                continue;

            if (search)
            {
                if (eventData.Condition == EventCondition.Search)
                    validEvents.Add(eventData);
            }
            else if (CheckCondition(eventData))
            {
                validEvents.Add(eventData);
            }
        }

        if (validEvents.Count == 0)
            return;

        SC_EventData selectedEvent =
            validEvents[UnityEngine.Random.Range(0, validEvents.Count)];

        ShowEvent(selectedEvent);
    }

    private bool CheckCondition(SC_EventData eventData)
    {
        switch (eventData.Condition)
        {
            case EventCondition.Always:
                return true;

            case EventCondition.Night:
                return IsNight();

            default:
                return false;
        }
    }

    private bool IsNight()
    {
        if (SC_DayNight.Instance == null)
            return false;

        float currentHour = SC_DayNight.Instance.TimeOfDay;

        if (_nightStartHour > _nightEndHour)
        {
            return currentHour >= _nightStartHour ||
                   currentHour < _nightEndHour;
        }

        return currentHour >= _nightStartHour &&
               currentHour < _nightEndHour;
    }

    private void ShowEvent(SC_EventData eventData)
    {
        IsEventActive = true;

        _eventPanel.SetActive(true);
        _eventCard.Show(eventData, MakeDecision);
    }

    private void MakeDecision(bool left)
    {
        SC_EventData eventData = _eventCard.CurrentEvent;

        if (eventData == null)
            return;

        float health = left ? eventData.LeftHealth : eventData.RightHealth;
        float hunger = left ? eventData.LeftHunger : eventData.RightHunger;
        float thirst = left ? eventData.LeftThirst : eventData.RightThirst;
        float energy = left ? eventData.LeftEnergy : eventData.RightEnergy;
        float time = left ? eventData.LeftTime : eventData.RightTime;

        if (_statsSliders != null)
        {
            _statsSliders.ApplyChanges(
                health,
                hunger,
                thirst,
                energy
            );
        }

        OnDecisionMade?.Invoke(eventData, left);

        if (SC_DayNight.Instance != null)
            SC_DayNight.Instance.AddTime(time);

        _eventPanel.SetActive(false);

        IsEventActive = false;
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }
}