using UnityEngine;

public enum EventCondition
{
    Always,
    Night,
    Search
}

[CreateAssetMenu(fileName = "EV_NewEvent", menuName = "Far From Home/Event")]
public class SC_EventData : ScriptableObject
{
    [Header("Event")]
    public string Title;

    [TextArea(3, 6)]
    public string Description;

    public Sprite Image;

    [Header("Background")]
    public Color BackgroundColor = Color.white;

    [Header("Condition")]
    public EventCondition Condition;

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
}