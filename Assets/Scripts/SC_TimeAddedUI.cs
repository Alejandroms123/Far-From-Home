using TMPro;
using UnityEngine;
using System.Collections;

public class SC_TimeAddedUI : MonoBehaviour
{
    [SerializeField] private TMP_Text _text;
    [SerializeField] private Animator _animator;
    [SerializeField] private AnimationClip _animationClip;

    private static readonly int AnimationHash =
        Animator.StringToHash("Base Layer.AC_TimeAdded");

    private void Start()
    {
        gameObject.SetActive(false);
    }

    public void Show(float hours)
    {
        int totalMinutes = Mathf.RoundToInt(Mathf.Abs(hours) * 60f);

        int addedHours = totalMinutes / 60;
        int addedMinutes = totalMinutes % 60;

        string sign = hours > 0f ? "+" : "-";

        _text.text = $"{sign}{addedHours:00}:{addedMinutes:00}";

        gameObject.SetActive(true);
        _animator.Play(AnimationHash, 0, 0f);

        StopAllCoroutines();
        StartCoroutine(HideAfterAnimation());
    }

    private IEnumerator HideAfterAnimation()
    {
        yield return new WaitForSeconds(_animationClip.length);

        gameObject.SetActive(false);
    }
}