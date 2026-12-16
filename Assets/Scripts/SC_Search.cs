using UnityEngine;

public class SC_Search : MonoBehaviour
{
    [Header("Time")]
    [SerializeField, Min(0f)] private float _timeCost = 1f;

    public void Search()
    {
        if (SC_EventManager.Instance == null)
            return;

        if (SC_DayNight.Instance != null)
            SC_DayNight.Instance.AddTime(_timeCost);

        SC_EventManager.Instance.ShowSearchEvent();
    }
}