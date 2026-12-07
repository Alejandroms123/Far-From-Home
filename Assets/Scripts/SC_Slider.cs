using UnityEngine;
using UnityEngine.UI;

public class SC_HealthUI : MonoBehaviour
{
    [SerializeField] private Slider _slider;
    [SerializeField] private Image _fillImage;

    [Header("Colors")]
    [SerializeField] private Color _colorValue1 = Color.green;
    [SerializeField] private Color _colorValue05 = Color.yellow;
    [SerializeField] private Color _colorValue0 = Color.red;

    [Header("Color Levels")]
    [SerializeField, Range(0f, 1f)] private float _colorMax = 1;
    [SerializeField, Range(0f, 1f)] private float _colorMiddle = 0.5f;
    [SerializeField, Range(0f, 1f)] private float _colorMin = 0f;

    private void Awake()
    {
        _slider.onValueChanged.AddListener(UpdateHealth);
        UpdateHealth(_slider.value);
    }

    private void UpdateHealth(float _value)
    {
        if (_value >= _colorMax)
        {
            _fillImage.color = _colorValue1;
        }
        else if (_value >= _colorMiddle)
        {
            float t = Mathf.InverseLerp(_colorMiddle, _colorMax, _value);
            _fillImage.color = Color.Lerp(_colorValue05, _colorValue1, t);
        }
        else if (_value > _colorMin)
        {
            float t = Mathf.InverseLerp(_colorMin, _colorMiddle, _value);
            _fillImage.color = Color.Lerp(_colorValue0, _colorValue05, t);
        }
        else
        {
            _fillImage.color = _colorValue0;
        }
    }

    private void OnDestroy()
    {
        _slider.onValueChanged.RemoveListener(UpdateHealth);
    }
}