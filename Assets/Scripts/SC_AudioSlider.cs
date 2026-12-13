using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class SC_AudioSlider : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private AudioMixer _audioMixer;
    [SerializeField] private Slider _slider;

    [Header("Audio Mixer")]
    [SerializeField] private string _parameterName;

    private string _saveKey;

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

        _slider.SetValueWithoutNotify(savedVolume);
        ApplyVolume(savedVolume);
    }

    private void SetVolume(float value)
    {
        ApplyVolume(value);

        PlayerPrefs.SetFloat(_saveKey, value);
        PlayerPrefs.Save();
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