using UnityEngine;

public class SC_Rest : MonoBehaviour
{
    [Header("Time")]
    [SerializeField, Min(0f)] private float _timeCost = 2f;
    [SerializeField, Range(0f, 24f)] private float _sunsetHour = 20f;
    [SerializeField, Range(0f, 24f)] private float _sunriseHour = 6f;

    public void Rest()
    {
        if (SC_EventManager.Instance == null)
            return;

        if (SC_DayNight.Instance != null)
        {
            float currentHour = SC_DayNight.Instance.TimeOfDay;

            bool isNight = currentHour >= _sunsetHour || currentHour < _sunriseHour;

            float timeToAdd = _timeCost;

            if (isNight)
            {
                timeToAdd = currentHour < _sunriseHour
                    ? _sunriseHour - currentHour
                    : 24f - currentHour + _sunriseHour;
            }

            SC_DayNight.Instance.AddTime(timeToAdd);
        }

        SC_EventManager.Instance.ShowRestEvent();
    }
}