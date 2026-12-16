using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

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

    private bool _isFinalEvent;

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

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }

    // GENERAL EVENTS

    public void ShowSearchEvent()
    {
        ShowEventByCondition(EventCondition.Search);
    }

    public void ShowRestEvent()
    {
        ShowEventByCondition(EventCondition.Rest);
    }

    public void ShowFishEvent()
    {
        ShowEventByCondition(EventCondition.Fish);
    }

    // EVENT SELECTION

    private void ShowEventByCondition(EventCondition condition)
    {
        if (IsEventActive)
            return;

        List<SC_EventData> validEvents = new List<SC_EventData>();

        foreach (SC_EventData eventData in _events)
        {
            if (eventData == null)
                continue;

            if ((eventData.Conditions & condition) == 0)
                continue;

            if (!CheckTimeCondition(eventData))
                continue;

            validEvents.Add(eventData);
        }

        ShowRandomEventFromList(validEvents);
    }

    private void ShowRandomEventFromList(List<SC_EventData> validEvents)
    {
        if (validEvents.Count == 0)
            return;

        SC_EventData eventData = validEvents[UnityEngine.Random.Range(0, validEvents.Count)];

        ShowEvent(eventData);
    }

    // DIRECT EVENT

    public void ShowEvent(SC_EventData eventData)
    {
        if (IsEventActive || eventData == null)
            return;

        if (!CheckTimeCondition(eventData))
            return;

        _isFinalEvent = false;

        DisplayEvent(eventData);
    }

    // FINAL EVENT

    public void ShowFinalEvent(SC_EventData eventData)
    {
        if (IsEventActive || eventData == null)
            return;

        _isFinalEvent = true;

        DisplayEvent(eventData);
    }

    // DISPLAY EVENT

    private void DisplayEvent(SC_EventData eventData)
    {
        IsEventActive = true;

        _eventPanel.SetActive(true);

        _eventCard.Show(eventData, MakeDecision);
    }

    // DECISION

    private void MakeDecision(bool left)
    {
        SC_EventData currentEvent = _eventCard.CurrentEvent;

        if (currentEvent == null)
            return;

        if (_isFinalEvent)
        {
            _isFinalEvent = false;

            if (left)
                SceneManager.LoadScene(0);
            else
                SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);

            return;
        }

        float health = left ? currentEvent.LeftHealth : currentEvent.RightHealth;
        float hunger = left ? currentEvent.LeftHunger : currentEvent.RightHunger;
        float thirst = left ? currentEvent.LeftThirst : currentEvent.RightThirst;
        float energy = left ? currentEvent.LeftEnergy : currentEvent.RightEnergy;
        float time = left ? currentEvent.LeftTime : currentEvent.RightTime;

        _statsSliders.ApplyChanges(health, hunger, thirst, energy);

        OnDecisionMade?.Invoke(currentEvent, left);

        if (time != 0f && SC_DayNight.Instance != null)
            SC_DayNight.Instance.AddTime(time);

        List<EventResolution> resolutions = left
            ? currentEvent.LeftResolutions
            : currentEvent.RightResolutions;

        SC_EventData nextEvent = GetRandomResolution(resolutions);

        if (nextEvent != null)
        {
            if (CheckTimeCondition(nextEvent))
            {
                DisplayEvent(nextEvent);
                return;
            }
        }

        CloseEvent();
    }

    // WEIGHTED RESOLUTION

    private SC_EventData GetRandomResolution(List<EventResolution> resolutions)
    {
        if (resolutions == null || resolutions.Count == 0)
            return null;

        float totalWeight = 0f;

        foreach (EventResolution resolution in resolutions)
        {
            if (resolution == null || resolution.Event == null)
                continue;

            if (resolution.Weight <= 0f)
                continue;

            totalWeight += resolution.Weight;
        }

        if (totalWeight <= 0f)
            return null;

        float randomValue = UnityEngine.Random.Range(0f, totalWeight);

        foreach (EventResolution resolution in resolutions)
        {
            if (resolution == null || resolution.Event == null)
                continue;

            if (resolution.Weight <= 0f)
                continue;

            randomValue -= resolution.Weight;

            if (randomValue <= 0f)
                return resolution.Event;
        }

        return null;
    }

    // TIME CONDITIONS

    private bool CheckTimeCondition(SC_EventData eventData)
    {
        if (eventData.TimeCondition == EventTimeCondition.Any)
            return true;

        bool isNight = IsNight();

        if (eventData.TimeCondition == EventTimeCondition.Night)
            return isNight;

        if (eventData.TimeCondition == EventTimeCondition.Day)
            return !isNight;

        return true;
    }

    private bool IsNight()
    {
        if (SC_DayNight.Instance == null)
            return false;

        float currentHour = SC_DayNight.Instance.TimeOfDay;

        if (_nightStartHour > _nightEndHour)
            return currentHour >= _nightStartHour || currentHour < _nightEndHour;

        return currentHour >= _nightStartHour && currentHour < _nightEndHour;
    }

    // CLOSE EVENT

    private void CloseEvent()
    {
        _eventPanel.SetActive(false);

        IsEventActive = false;
        _isFinalEvent = false;
    }
}