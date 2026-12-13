using UnityEngine;
using System.Collections;

public class SC_ToggleButton : MonoBehaviour
{
    [SerializeField] private GameObject _object;
    [SerializeField] private Animator _animator;

    public void Toggle()
    {
        StartCoroutine(WaitForAnimation());
    }

    private IEnumerator WaitForAnimation()
    {
        if (_animator != null)
        {
            yield return new WaitForSeconds(
                _animator.GetCurrentAnimatorStateInfo(0).length / 2.5f
            );
        }

        _object.SetActive(!_object.activeSelf);
    }

}