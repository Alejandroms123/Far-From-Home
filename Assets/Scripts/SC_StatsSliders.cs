using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;

public class SC_StatsSliders : MonoBehaviour
{
    [Header("Sliders")]
    [SerializeField] private Slider _healthSlider;
    [SerializeField] private Slider _thirstSlider;
    [SerializeField] private Slider _hungerSlider;
    [SerializeField] private Slider _energySlider;

    [Header("Death Event")]
    [SerializeField] private SC_EventData _deathEvent;

    [Header("Colors")]
    [SerializeField] private Color _colorValue1 = Color.green;
    [SerializeField] private Color _colorValue05 = Color.yellow;
    [SerializeField] private Color _colorValue0 = Color.red;

    [Header("Color Levels")]
    [SerializeField, Range(0f, 1f)] private float _colorMax = 1f;
    [SerializeField, Range(0f, 1f)] private float _colorMiddle = 0.5f;
    [SerializeField, Range(0f, 1f)] private float _colorMin = 0f;

    [Header("Audio")]
    [SerializeField] private AudioSource _damageAudioSource;
    [SerializeField] private AudioSource _eatAudioSource;
    [SerializeField] private AudioSource _drinkAudioSource;

    private Image _healthFill;
    private Image _hungerFill;
    private Image _thirstFill;
    private Image _energyFill;

    private UnityAction<float> _healthListener;
    private UnityAction<float> _hungerListener;
    private UnityAction<float> _thirstListener;
    private UnityAction<float> _energyListener;

    private bool _hasDied;

    public float Health => _healthSlider.value;
    public float Hunger => _hungerSlider.value;
    public float Thirst => _thirstSlider.value;
    public float Energy => _energySlider.value;

    private void Awake()
    {
        _healthFill = _healthSlider.fillRect.GetComponent<Image>();
        _hungerFill = _hungerSlider.fillRect.GetComponent<Image>();
        _thirstFill = _thirstSlider.fillRect.GetComponent<Image>();
        _energyFill = _energySlider.fillRect.GetComponent<Image>();

        _healthListener = value =>
        {
            UpdateSliderColor(_healthFill, value);
            CheckDeath(value);
        };

        _hungerListener = value => UpdateSliderColor(_hungerFill, value);
        _thirstListener = value => UpdateSliderColor(_thirstFill, value);
        _energyListener = value => UpdateSliderColor(_energyFill, value);

        _healthSlider.onValueChanged.AddListener(_healthListener);
        _hungerSlider.onValueChanged.AddListener(_hungerListener);
        _thirstSlider.onValueChanged.AddListener(_thirstListener);
        _energySlider.onValueChanged.AddListener(_energyListener);

        UpdateSliderColor(_healthFill, _healthSlider.value);
        UpdateSliderColor(_hungerFill, _hungerSlider.value);
        UpdateSliderColor(_thirstFill, _thirstSlider.value);
        UpdateSliderColor(_energyFill, _energySlider.value);

        ConfigureAudio(_damageAudioSource);
        ConfigureAudio(_eatAudioSource);
        ConfigureAudio(_drinkAudioSource);
    }

    private void ConfigureAudio(AudioSource audioSource)
    {
        if (audioSource == null)
            return;

        audioSource.playOnAwake = false;
        audioSource.loop = false;
    }

    private void Start()
    {
        CheckDeath(_healthSlider.value);
    }

    public void ApplyChanges(
        float health,
        float hunger,
        float thirst,
        float energy)
    {
        float healthChange = ApplyChange(_healthSlider, health);
        float hungerChange = ApplyChange(_hungerSlider, hunger);
        float thirstChange = ApplyChange(_thirstSlider, thirst);

        ApplyChange(_energySlider, energy);

        if (healthChange < 0f && _damageAudioSource != null)
            _damageAudioSource.Play();

        if (hungerChange > 0f && _eatAudioSource != null)
            _eatAudioSource.Play();

        if (thirstChange > 0f && _drinkAudioSource != null)
            _drinkAudioSource.Play();
    }

    private float ApplyChange(Slider slider, float amount)
    {
        float previousValue = slider.value;

        slider.value = Mathf.Clamp01(slider.value + amount);

        return slider.value - previousValue;
    }

    private void CheckDeath(float health)
    {
        if (_hasDied || health > 0f)
            return;

        _hasDied = true;

        if (SC_EventManager.Instance != null && _deathEvent != null)
            SC_EventManager.Instance.ShowFinalEvent(_deathEvent);
    }

    private void UpdateSliderColor(Image fillImage, float value)
    {
        if (value >= _colorMax)
        {
            fillImage.color = _colorValue1;
        }
        else if (value >= _colorMiddle)
        {
            float t = Mathf.InverseLerp(_colorMiddle, _colorMax, value);
            fillImage.color = Color.Lerp(_colorValue05, _colorValue1, t);
        }
        else if (value > _colorMin)
        {
            float t = Mathf.InverseLerp(_colorMin, _colorMiddle, value);
            fillImage.color = Color.Lerp(_colorValue0, _colorValue05, t);
        }
        else
        {
            fillImage.color = _colorValue0;
        }
    }

    private void OnDestroy()
    {
        if (_healthSlider != null)
            _healthSlider.onValueChanged.RemoveListener(_healthListener);

        if (_hungerSlider != null)
            _hungerSlider.onValueChanged.RemoveListener(_hungerListener);

        if (_thirstSlider != null)
            _thirstSlider.onValueChanged.RemoveListener(_thirstListener);

        if (_energySlider != null)
            _energySlider.onValueChanged.RemoveListener(_energyListener);
    }
}