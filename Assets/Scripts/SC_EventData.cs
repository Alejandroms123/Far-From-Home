using System;
using System.Collections.Generic;
using UnityEngine;

public enum EventTimeCondition
{
    Any,
    Day,
    Night
}

public enum EventChoiceAction
{
    None,
    ReloadLevel,
    LoadMenu
}

[Serializable]
public class EventStats
{
    public float Health;
    public float Thirst;
    public float Hunger;
    public float Energy;
    public float Time;
}

[Serializable]
public class EventResolution
{
    public SC_EventData Event;

    [Min(0f)]
    public float Weight = 50f;
}

[Serializable]
public class EventChoice
{
    public string Text;
    public EventStats Stats = new EventStats();
    public List<EventResolution> Resolutions = new List<EventResolution>();

    [Header("Audio")]
    public List<AudioClip> ExitSounds = new List<AudioClip>();

    [Header("Action")]
    public EventChoiceAction Action;
}

[CreateAssetMenu(fileName = "EV_NewEvent", menuName = "Far From Home/Event")]
public class SC_EventData : ScriptableObject
{
    [Header("Event")]
    public string Title;
    [TextArea(3, 6)] public string Description;
    public Sprite Image;

    [Header("Appearance")]
    public Color BackgroundColor = Color.white;
    public Color TextColor = Color.black;
    public float ImageYOffset;
    public float ImageHeight;

    [Header("Audio")]
    public AudioClip EntrySound;

    [Header("Conditions")]
    public EventTimeCondition TimeCondition = EventTimeCondition.Any;

    [Space(20)]
    [Header("Choices")]
    public EventChoice Left = new EventChoice();
    public EventChoice Right = new EventChoice();
}