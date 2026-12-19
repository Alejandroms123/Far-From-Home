using TMPro;
using UnityEngine;
using System.Collections;

public class SC_TimeAddedUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private TMP_Text _text;
    [SerializeField] private Animator _animator;

    [Header("Audio")]
    [SerializeField] private AudioSource _audioSource;

    private static readonly int AnimationHash =
        Animator.StringToHash("Base Layer.AC_TimeAdded");

    private void Awake()
    {
        if (_audioSource != null)
        {
            _audioSource.playOnAwake = false;
            _audioSource.loop = false;
        }
    }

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

        if (_audioSource != null)
            _audioSource.Play();

        StopAllCoroutines();
        StartCoroutine(HideAfterAnimation());
    }

    private IEnumerator HideAfterAnimation()
    {
        yield return null;

        while (_animator.GetCurrentAnimatorStateInfo(0).normalizedTime < 1f)
        {
            yield return null;
        }

        gameObject.SetActive(false);
    }
}