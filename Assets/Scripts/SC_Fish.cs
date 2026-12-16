using UnityEngine;

public class SC_Fish : MonoBehaviour
{
    public void Fish()
    {
        if (SC_EventManager.Instance != null)
            SC_EventManager.Instance.ShowFishEvent();
    }
}