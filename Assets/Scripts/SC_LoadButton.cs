using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class SC_LoadButton : MonoBehaviour
{
    [SerializeField] private int _sceneToLoad;
    [SerializeField] private Animator _animator;

    public void LoadScene()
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

        SceneManager.LoadScene(_sceneToLoad);
    }
}