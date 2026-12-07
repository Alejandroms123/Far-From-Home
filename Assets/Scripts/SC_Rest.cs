using UnityEngine;

public class SC_Rest : MonoBehaviour
{
    [SerializeField] private float restTime;

    public void Rest()
    {
        SC_DayNight.Instance.AddTime(restTime);
    }
}