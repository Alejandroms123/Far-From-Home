using UnityEngine;

public class SC_Search : MonoBehaviour
{
    [SerializeField] private float searchTime;

    public void Search()
    {
        SC_DayNight.Instance.AddTime(searchTime);

        if (SC_EventManager.Instance != null)
            SC_EventManager.Instance.ShowSearchEvent();
    }
}