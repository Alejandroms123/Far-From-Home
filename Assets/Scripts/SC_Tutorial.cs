using System.Collections;
using UnityEngine;

public class SC_Tutorial : MonoBehaviour
{
    [Header("Tutorial")]
    [SerializeField] private SC_EventData _tutorialEvent;
    [SerializeField, Min(0f)] private float _delay = 1f;

    private IEnumerator Start()
    {
        yield return new WaitForSeconds(_delay);

        if (SC_EventManager.Instance != null && _tutorialEvent != null)
            SC_EventManager.Instance.ShowEvent(_tutorialEvent);
    }
}