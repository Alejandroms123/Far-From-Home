using UnityEngine;

public class SC_DayNight : MonoBehaviour
{
    public static SC_DayNight Instance { get; private set; }

    [Header("Time")]
    [Range(0f, 24f)] public float TimeOfDay = 12f;
    [SerializeField] private float _timeSpeed = 12f;

    [Space(20)]
    [Header("Skybox")]
    [SerializeField] private Material _skybox;

    [Space(10)]
    [SerializeField] private Color _skyboxSunriseColor1;
    [SerializeField] private Color _skyboxSunriseColor2;

    [Space(10)]
    [SerializeField] private Color _skyboxDayColor1;
    [SerializeField] private Color _skyboxDayColor2;

    [Space(10)]
    [SerializeField] private Color _skyboxSunsetColor1;
    [SerializeField] private Color _skyboxSunsetColor2;

    [Space(10)]
    [SerializeField] private Color _skyboxNightColor1;
    [SerializeField] private Color _skyboxNightColor2;

    [Space(20)]
    [Header("Water")]
    [SerializeField] private Material _waterMaterial;

    [Space(20)]
    [Header("Sun Hours")]
    [SerializeField, Range(0f, 24f)] private float _sunriseHour = 6f;
    [SerializeField, Range(0f, 24f)] private float _sunsetHour = 18f;

    [Space(20)]
    [Header("Day/Night Change (hours)")]
    [SerializeField, Range(0f, 24f)] private float _lowerIntensityHour = 18f;
    [SerializeField, Range(0f, 24f)] private float _raiseIntensityHour = 6f;

    [Space(20)]
    [Header("Sunrise Colour Transition (hours)")]
    [SerializeField, Min(0f)] private float _nightToSunriseLength = 1f;
    [SerializeField, Min(0f)] private float _sunriseToDayLength = 1f;

    [Space(10)]
    [Header("Sunset Colour Transition (hours)")]
    [SerializeField, Min(0f)] private float _dayToSunsetLength = 1f;
    [SerializeField, Min(0f)] private float _sunsetToNightLength = 1f;

    [Space(20)]
    [Header("Time UI")]
    [SerializeField] private SC_TimeAddedUI _timeAddedUI;

    public int Hours => TotalMinutes / 60;
    public int Minutes => TotalMinutes % 60;
    public int TotalMinutes => Mathf.FloorToInt(TimeOfDay * 60f) % 1440;
    public string TimeText => $"{Hours:00}:{Minutes:00}";

    public bool IsDayTime => IsDay();
    public float LowerIntensityHour => _lowerIntensityHour;
    public float RaiseIntensityHour => _raiseIntensityHour;

    private const float HoursPerDay = 24f;

    private static readonly int Color1Id = Shader.PropertyToID("_Color1");
    private static readonly int Color2Id = Shader.PropertyToID("_Color2");
    private static readonly int SpumeColorId = Shader.PropertyToID("_SpumeColor");

    private Transform _sunTr;
    private Light _sunLight;
    private Vector3 _initialSunEuler;
    private Color _originalSpumeColor;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        if (_waterMaterial != null)
            _originalSpumeColor = _waterMaterial.GetColor(SpumeColorId);
    }

    private void Start()
    {
        _sunTr = transform;
        _sunLight = GetComponent<Light>();
        _initialSunEuler = _sunTr.localEulerAngles;

        Apply();
    }

    private void Update()
    {
        TimeOfDay += Time.deltaTime * _timeSpeed / 60f;
        Apply();
    }

    private void OnDestroy()
    {
        if (Instance != this)
            return;

        Instance = null;

        if (_skybox != null)
        {
            _skybox.SetColor(Color1Id, _skyboxDayColor1);
            _skybox.SetColor(Color2Id, _skyboxDayColor2);
        }

        if (_waterMaterial != null)
            _waterMaterial.SetColor(SpumeColorId, _originalSpumeColor);
    }

    public void AddTime(float hours)
    {
        if (hours == 0f)
            return;

        TimeOfDay += hours;
        Apply();

        if (_timeAddedUI != null)
            _timeAddedUI.Show(hours);
    }

    private void Apply()
    {
        TimeOfDay = Mathf.Repeat(TimeOfDay, HoursPerDay);

        RotateSun();
        UpdateSunIntensity();
        UpdateSkyboxColors();
        UpdateWaterSpume();
    }

    private void RotateSun()
    {
        float dayHours = Mathf.Clamp(
            Mathf.Repeat(_sunsetHour - _sunriseHour, HoursPerDay),
            0.01f,
            HoursPerDay - 0.01f
        );

        float nightHours = HoursPerDay - dayHours;
        float hoursSinceSunrise = Mathf.Repeat(TimeOfDay - _sunriseHour, HoursPerDay);

        float angle = hoursSinceSunrise < dayHours
            ? hoursSinceSunrise / dayHours * 180f
            : 180f + (hoursSinceSunrise - dayHours) / nightHours * 180f;

        _sunTr.localRotation = Quaternion.Euler(
            angle,
            _initialSunEuler.y,
            _initialSunEuler.z
        );
    }

    private bool IsDay()
    {
        if (_raiseIntensityHour <= _lowerIntensityHour)
            return TimeOfDay >= _raiseIntensityHour && TimeOfDay < _lowerIntensityHour;

        return TimeOfDay >= _raiseIntensityHour || TimeOfDay < _lowerIntensityHour;
    }

    private void UpdateSunIntensity()
    {
        if (_sunLight == null)
            return;

        _sunLight.intensity = IsDay() ? 1f : 0f;
    }

    private float GetHourOffset(float hour)
    {
        float halfDay = HoursPerDay * 0.5f;

        return Mathf.Repeat(TimeOfDay - hour + halfDay, HoursPerDay) - halfDay;
    }

    private static Color Blend(
        Color from,
        Color peak,
        Color to,
        float offset,
        float before,
        float after)
    {
        if (offset < 0f)
            return Color.Lerp(from, peak, Mathf.InverseLerp(-before, 0f, offset));

        return Color.Lerp(peak, to, Mathf.InverseLerp(0f, after, offset));
    }

    private float GetWaterFactor()
    {
        float sunriseOffset = GetHourOffset(_raiseIntensityHour);
        float sunsetOffset = GetHourOffset(_lowerIntensityHour);

        if (sunriseOffset > -_nightToSunriseLength && sunriseOffset < 0f)
        {
            return Mathf.InverseLerp(
                -_nightToSunriseLength,
                0f,
                sunriseOffset
            );
        }

        if (sunsetOffset >= 0f && sunsetOffset < _sunsetToNightLength)
        {
            return Mathf.InverseLerp(
                _sunsetToNightLength,
                0f,
                sunsetOffset
            );
        }

        return IsDay() ? 1f : 0f;
    }

    private void UpdateWaterSpume()
    {
        if (_waterMaterial == null)
            return;

        Color color = _originalSpumeColor * GetWaterFactor();
        color.a = _originalSpumeColor.a;

        _waterMaterial.SetColor(SpumeColorId, color);
    }

    private void UpdateSkyboxColors()
    {
        if (_skybox == null)
            return;

        float sunriseOffset = GetHourOffset(_raiseIntensityHour);
        float sunsetOffset = GetHourOffset(_lowerIntensityHour);

        Color color1;
        Color color2;

        if (sunriseOffset > -_nightToSunriseLength &&
            sunriseOffset < _sunriseToDayLength)
        {
            color1 = Blend(
                _skyboxNightColor1,
                _skyboxSunriseColor1,
                _skyboxDayColor1,
                sunriseOffset,
                _nightToSunriseLength,
                _sunriseToDayLength
            );

            color2 = Blend(
                _skyboxNightColor2,
                _skyboxSunriseColor2,
                _skyboxDayColor2,
                sunriseOffset,
                _nightToSunriseLength,
                _sunriseToDayLength
            );
        }
        else if (sunsetOffset > -_dayToSunsetLength &&
                 sunsetOffset < _sunsetToNightLength)
        {
            color1 = Blend(
                _skyboxDayColor1,
                _skyboxSunsetColor1,
                _skyboxNightColor1,
                sunsetOffset,
                _dayToSunsetLength,
                _sunsetToNightLength
            );

            color2 = Blend(
                _skyboxDayColor2,
                _skyboxSunsetColor2,
                _skyboxNightColor2,
                sunsetOffset,
                _dayToSunsetLength,
                _sunsetToNightLength
            );
        }
        else if (IsDay())
        {
            color1 = _skyboxDayColor1;
            color2 = _skyboxDayColor2;
        }
        else
        {
            color1 = _skyboxNightColor1;
            color2 = _skyboxNightColor2;
        }

        _skybox.SetColor(Color1Id, color1);
        _skybox.SetColor(Color2Id, color2);
    }
}