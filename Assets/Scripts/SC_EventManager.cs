using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SC_EventManager : MonoBehaviour
{
    public static SC_EventManager Instance { get; private set; }

    [Header("References")]
    [SerializeField] private SC_EventCard _eventCard;
    [SerializeField] private GameObject _eventPanel;
    [SerializeField] private SC_StatsSliders _statsSliders;

    public bool IsEventActive { get; private set; }
    public bool EventsEnabled { get; private set; }

    public event System.Action<SC_EventData, bool> OnDecisionMade;

    private SC_EventData _currentEvent;
    private SC_EventData _pendingDeathEvent;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    private void Start()
    {
        EventsEnabled = false;
        CloseEvent();
    }

    public void EnableEvents()
    {
        EventsEnabled = true;
    }

    public bool ShowEvent(SC_EventData eventData)
    {
        if (!EventsEnabled || IsEventActive || eventData == null)
            return false;

        if (!CheckTimeCondition(eventData))
            return false;

        DisplayEvent(eventData);
        return true;
    }

    public bool CheckEventCondition(SC_EventData eventData)
    {
        return eventData != null && CheckTimeCondition(eventData);
    }

    public bool ShowTutorialEvent(SC_EventData eventData)
    {
        if (IsEventActive || eventData == null)
            return false;

        if (!CheckTimeCondition(eventData))
            return false;

        DisplayEvent(eventData);
        return true;
    }

    public void ShowFinalEvent(SC_EventData eventData)
    {
        if (eventData == null)
            return;

        _pendingDeathEvent = eventData;

        if (!IsEventActive)
            DisplayPendingDeathEvent();
    }

    private void DisplayPendingDeathEvent()
    {
        if (_pendingDeathEvent == null)
            return;

        SC_EventData deathEvent = _pendingDeathEvent;
        _pendingDeathEvent = null;

        CloseEvent();
        DisplayEvent(deathEvent);
    }

    private void DisplayEvent(SC_EventData eventData)
    {
        _currentEvent = eventData;
        IsEventActive = true;

        _eventPanel.SetActive(true);
        _eventCard.Show(eventData, MakeDecision);
    }

    private void MakeDecision(bool left)
    {
        if (_currentEvent == null)
            return;

        EventChoice choice = left
            ? _currentEvent.Left
            : _currentEvent.Right;

        if (choice == null)
        {
            CloseEvent();

            if (_pendingDeathEvent != null)
                DisplayPendingDeathEvent();

            return;
        }

        EventStats stats = choice.Stats;

        if (stats != null && _statsSliders != null)
        {
            _statsSliders.ApplyChanges(
                stats.Health,
                stats.Hunger,
                stats.Thirst,
                stats.Energy
            );
        }

        OnDecisionMade?.Invoke(_currentEvent, left);

        if (stats != null && stats.Time != 0f &&
            SC_DayNight.Instance != null)
        {
            SC_DayNight.Instance.AddTime(stats.Time);
        }

        if (_pendingDeathEvent != null)
        {
            DisplayPendingDeathEvent();
            return;
        }

        if (ExecuteAction(choice.Action))
            return;

        SC_EventData nextEvent = GetRandomResolution(choice.Resolutions);

        if (nextEvent != null && CheckTimeCondition(nextEvent))
        {
            DisplayEvent(nextEvent);
            return;
        }

        CloseEvent();
    }

    private bool ExecuteAction(EventChoiceAction action)
    {
        switch (action)
        {
            case EventChoiceAction.ReloadLevel:
                SceneManager.LoadScene(
                    SceneManager.GetActiveScene().buildIndex
                );
                return true;

            case EventChoiceAction.LoadMenu:
                SceneManager.LoadScene(0);
                return true;

            default:
                return false;
        }
    }

    private SC_EventData GetRandomResolution(List<EventResolution> resolutions)
    {
        if (resolutions == null || resolutions.Count == 0)
            return null;

        float totalWeight = 0f;

        foreach (EventResolution resolution in resolutions)
        {
            if (resolution != null && resolution.Event != null)
                totalWeight += Mathf.Max(0f, resolution.Weight);
        }

        if (totalWeight <= 0f)
            return null;

        float randomValue = Random.Range(0f, totalWeight);

        foreach (EventResolution resolution in resolutions)
        {
            if (resolution == null || resolution.Event == null)
                continue;

            randomValue -= Mathf.Max(0f, resolution.Weight);

            if (randomValue <= 0f)
                return resolution.Event;
        }

        return null;
    }

    private bool CheckTimeCondition(SC_EventData eventData)
    {
        if (eventData.TimeCondition == EventTimeCondition.Any)
            return true;

        if (SC_DayNight.Instance == null)
            return true;

        bool isDay = SC_DayNight.Instance.IsDayTime;

        return eventData.TimeCondition switch
        {
            EventTimeCondition.Day => isDay,
            EventTimeCondition.Night => !isDay,
            _ => true
        };
    }

    private void CloseEvent()
    {
        _eventPanel.SetActive(false);

        _currentEvent = null;
        IsEventActive = false;
    }

}