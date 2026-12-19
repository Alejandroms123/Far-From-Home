using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;
using UnityEngine.Events;
using UnityEngine.EventSystems;

public class SC_AudioSlider : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private AudioMixer _audioMixer;
    [SerializeField] private Slider _slider;

    [Header("Audio Mixer")]
    [SerializeField] private string _parameterName;

    [Header("Events")]
    public UnityEvent OnStepChanged;

    private string _saveKey;
    private float _lastStepValue;

    private void Awake()
    {
        _saveKey = "Audio_" + _parameterName;
    }

    private void Start()
    {
        LoadVolume();

        _slider.onValueChanged.AddListener(SetVolume);
    }

    private void LoadVolume()
    {
        float savedVolume = PlayerPrefs.GetFloat(
            _saveKey,
            _slider.value
        );

        savedVolume = Mathf.Clamp(
            Mathf.Round(savedVolume * 10f) / 10f,
            _slider.minValue,
            _slider.maxValue
        );

        _slider.SetValueWithoutNotify(savedVolume);

        _lastStepValue = savedVolume;

        ApplyVolume(savedVolume);
    }

    private void SetVolume(float value)
    {
        float roundedValue = Mathf.Clamp(
            Mathf.Round(value * 10f) / 10f,
            _slider.minValue,
            _slider.maxValue
        );

        if (Mathf.Approximately(roundedValue, _lastStepValue))
            return;

        _lastStepValue = roundedValue;

        ApplyVolume(roundedValue);

        PlayerPrefs.SetFloat(_saveKey, roundedValue);
        PlayerPrefs.Save();

        OnStepChanged?.Invoke();
    }

    private void ApplyVolume(float value)
    {
        float volume = value > 0f
            ? Mathf.Log10(value) * 20f
            : -80f;

        _audioMixer.SetFloat(_parameterName, volume);
    }

    private void OnDestroy()
    {
        if (_slider != null)
            _slider.onValueChanged.RemoveListener(SetVolume);
    }
}