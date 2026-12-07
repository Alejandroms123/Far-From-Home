using UnityEngine;

public class SC_CellButtons : MonoBehaviour
{
    [SerializeField] private Animator _animator;

    private const string AnimationName = "CellButtons_Appear";

    private float _animationTime;
    private bool _isPlayingForward;

    private void Awake()
    {
        gameObject.SetActive(false);
    }

    private void Update()
    {
        if (!_animator || _animationTime <= 0f && !_isPlayingForward)
            return;

        float duration = _animator.GetCurrentAnimatorStateInfo(0).length;

        _animationTime += (_isPlayingForward ? 1f : -1f) * Time.deltaTime;

        _animationTime = Mathf.Clamp(_animationTime, 0f, duration);

        _animator.Play(AnimationName, 0, _animationTime / duration);

        if (!_isPlayingForward && _animationTime <= 0f)
        {
            gameObject.SetActive(false);
        }
    }

    public void ShowButtons()
    {
        gameObject.SetActive(true);
        _isPlayingForward = true;
    }

    public void HideButtons()
    {
        _isPlayingForward = false;
    }
}