using TMPro;
using UnityEngine;

public class SC_Time : MonoBehaviour
{
    [SerializeField] private TMP_Text _clockText;

    private int _lastDisplayedMinute = -1;

    private void Update()
    {
        if (SC_DayNight.Instance == null)
            return;

        int currentMinute = SC_DayNight.Instance.TotalMinutes;

        if (currentMinute == _lastDisplayedMinute)
            return;

        _lastDisplayedMinute = currentMinute;
        _clockText.text = SC_DayNight.Instance.TimeText;
    }
}