using UnityEngine;

public class SC_Search : MonoBehaviour
{
    [SerializeField] private float searchTime;

    public void Search()
    {
        SC_DayNight.Instance.AddTime(searchTime);
    }
}