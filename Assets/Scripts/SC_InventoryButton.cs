using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class SC_InventoryUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private RectTransform _inventoryPanel;
    [SerializeField] private Image _backpackImage;

    [Header("Sprites")]
    [SerializeField] private Sprite _backpackOpen;
    [SerializeField] private Sprite _backpackClosed;

    [Header("Animation")]
    [SerializeField] private float _animationDuration = 0.25f;
    [SerializeField]
    private AnimationCurve _animationCurve =
        AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);

    private Coroutine _animationCoroutine;
    private bool _isOpen;

    private void Awake()
    {
        _inventoryPanel.gameObject.SetActive(false);
        _inventoryPanel.localScale = Vector3.zero;
        _backpackImage.sprite = _backpackClosed;
    }

    public void ToggleInventory()
    {
        if (_animationCoroutine != null)
            StopCoroutine(_animationCoroutine);

        _isOpen = !_isOpen;

        _backpackImage.sprite = _isOpen
            ? _backpackOpen
            : _backpackClosed;

        if (_isOpen)
            _inventoryPanel.gameObject.SetActive(true);

        _animationCoroutine = StartCoroutine(AnimatePanel(_isOpen));
    }

    private IEnumerator AnimatePanel(bool opening)
    {
        Vector3 startScale = _inventoryPanel.localScale;
        Vector3 targetScale = opening ? Vector3.one : Vector3.zero;

        float elapsed = 0f;

        while (elapsed < _animationDuration)
        {
            elapsed += Time.unscaledDeltaTime;

            float t = Mathf.Clamp01(elapsed / _animationDuration);
            t = _animationCurve.Evaluate(t);

            _inventoryPanel.localScale = Vector3.Lerp(
                startScale,
                targetScale,
                t
            );

            yield return null;
        }

        _inventoryPanel.localScale = targetScale;

        if (!opening)
            _inventoryPanel.gameObject.SetActive(false);

        _animationCoroutine = null;
    }
}