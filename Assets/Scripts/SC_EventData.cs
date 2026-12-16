using System;
using System.Collections.Generic;
using UnityEngine;

[Flags]
public enum EventCondition
{
    None = 0,

    // General events
    Search = 1 << 0,
    Rest = 1 << 1,
    Fish = 1 << 2,

    // Cell events
    Cave01 = 1 << 3,
    Cave02 = 1 << 4,
    Cave03 = 1 << 5,

    City = 1 << 6,

    Forest01 = 1 << 7,
    Forest02 = 1 << 8,

    Grassland01 = 1 << 9,
    Grassland02 = 1 << 10,

    Oakwood01 = 1 << 11,
    Oakwood02 = 1 << 12,

    Stonefield01 = 1 << 13,
    Stonefield02 = 1 << 14,

    Translucent = 1 << 15,

    TreeGrove01 = 1 << 16,
    TreeGrove02 = 1 << 17,

    Water = 1 << 18,
    WaterPath01 = 1 << 19
}

public enum EventTimeCondition
{
    Any,
    Day,
    Night
}

[Serializable]
public class EventResolution
{
    public SC_EventData Event;

    [Min(0f)]
    public float Weight = 50f;
}

[CreateAssetMenu(fileName = "EV_NewEvent", menuName = "Far From Home/Event")]
public class SC_EventData : ScriptableObject
{
    [Header("Event")]
    public string Title;

    [TextArea(3, 6)]
    public string Description;

    public Sprite Image;

    [Header("Appearance")]
    public Color BackgroundColor = Color.white;
    public Color TextColor = Color.black;

    [Min(0f)]
    public float ImageYOffset;

    [Min(0f)]
    public float ImageHeight;

    [Header("Conditions")]
    public EventCondition Conditions;
    public EventTimeCondition TimeCondition = EventTimeCondition.Any;

    [Space(20)]
    [Header("Left Choice")]
    public string LeftChoice;

    [TextArea(2, 4)]
    public string LeftConsequence;

    public float LeftHealth;
    public float LeftHunger;
    public float LeftThirst;
    public float LeftEnergy;
    public float LeftTime;

    public List<EventResolution> LeftResolutions = new List<EventResolution>();

    [Space(20)]
    [Header("Right Choice")]
    public string RightChoice;

    [TextArea(2, 4)]
    public string RightConsequence;

    public float RightHealth;
    public float RightHunger;
    public float RightThirst;
    public float RightEnergy;
    public float RightTime;

    public List<EventResolution> RightResolutions = new List<EventResolution>();
}