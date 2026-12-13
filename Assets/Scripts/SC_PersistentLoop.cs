using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SC_PersistentLoop : MonoBehaviour
{
    public static SC_PersistentLoop Instance { get; private set; }

    private enum AudioCategory
    {
        Menu,
        Day,
        Night
    }

    [Header("Audio Categories")]
    [SerializeField] private AudioSource[] _menuAudio;
    [SerializeField] private AudioSource[] _dayAudio;
    [SerializeField] private AudioSource[] _nightAudio;

    [Header("Day / Night")]
    [SerializeField, Range(0f, 24f)] private float _startDayHour = 6f;
    [SerializeField, Range(0f, 24f)] private float _startNightHour = 20f;

    [Header("Fade")]
    [SerializeField, Min(0.01f)] private float _fadeDuration = 2f;

    private readonly Dictionary<AudioSource, float> _initialVolumes = new();
    private readonly Dictionary<AudioSource, float> _targetVolumes = new();

    private AudioCategory _currentCategory;
    private bool _hasCategory;
    private bool _isGameplay;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        DontDestroyOnLoad(gameObject);

        InitializeAudio();

        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void Start()
    {
        UpdateSceneCategory(SceneManager.GetActiveScene());
    }

    private void Update()
    {
        if (_isGameplay)
            UpdateDayNightCategory();

        UpdateAudio();
    }

    private void InitializeAudio()
    {
        HashSet<AudioSource> audioSources = new();

        AddSourcesToSet(audioSources, _menuAudio);
        AddSourcesToSet(audioSources, _dayAudio);
        AddSourcesToSet(audioSources, _nightAudio);

        foreach (AudioSource audioSource in audioSources)
        {
            if (audioSource == null)
                continue;

            float initialVolume = audioSource.volume;

            _initialVolumes.Add(audioSource, initialVolume);
            _targetVolumes.Add(audioSource, 0f);

            audioSource.loop = true;
            audioSource.playOnAwake = false;
            audioSource.Stop();

            // Empieza sin volumen para permitir el fade in.
            audioSource.volume = 0f;
        }
    }

    private void AddSourcesToSet(
        HashSet<AudioSource> audioSources,
        AudioSource[] sources)
    {
        if (sources == null)
            return;

        foreach (AudioSource source in sources)
        {
            if (source != null)
                audioSources.Add(source);
        }
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        UpdateSceneCategory(scene);
    }

    private void UpdateSceneCategory(Scene scene)
    {
        if (scene.buildIndex == 0)
        {
            SetMenuMode();
        }
        else
        {
            SetGameplayMode();
        }
    }

    public void SetMenuMode()
    {
        _isGameplay = false;
        SetCategory(AudioCategory.Menu);
    }

    public void SetGameplayMode()
    {
        _isGameplay = true;
        UpdateDayNightCategory();
    }

    private void UpdateDayNightCategory()
    {
        if (SC_DayNight.Instance == null)
            return;

        float currentHour = SC_DayNight.Instance.TimeOfDay;

        bool isNight = currentHour >= _startNightHour ||
                       currentHour < _startDayHour;

        SetCategory(isNight ? AudioCategory.Night : AudioCategory.Day);
    }

    private void SetCategory(AudioCategory category)
    {
        if (_hasCategory && _currentCategory == category)
            return;

        _currentCategory = category;
        _hasCategory = true;

        HashSet<AudioSource> activeSources = new();

        AudioSource[] selectedSources = category switch
        {
            AudioCategory.Menu => _menuAudio,
            AudioCategory.Day => _dayAudio,
            AudioCategory.Night => _nightAudio,
            _ => null
        };

        AddSourcesToSet(activeSources, selectedSources);

        foreach (AudioSource audioSource in _initialVolumes.Keys)
        {
            if (audioSource == null)
                continue;

            float targetVolume = activeSources.Contains(audioSource)
                ? _initialVolumes[audioSource]
                : 0f;

            _targetVolumes[audioSource] = targetVolume;

            if (targetVolume > 0f && !audioSource.isPlaying)
                audioSource.Play();
        }
    }

    private void UpdateAudio()
    {
        foreach (var pair in _targetVolumes)
        {
            AudioSource audioSource = pair.Key;

            if (audioSource == null)
                continue;

            float targetVolume = pair.Value;

            float fadeSpeed = _fadeDuration > 0f
                ? _initialVolumes[audioSource] / _fadeDuration
                : float.MaxValue;

            audioSource.volume = Mathf.MoveTowards(
                audioSource.volume,
                targetVolume,
                fadeSpeed * Time.unscaledDeltaTime
            );

            if (targetVolume <= 0f && audioSource.volume <= 0f)
            {
                if (audioSource.isPlaying)
                    audioSource.Stop();
            }
        }
    }

    private void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;

        if (Instance == this)
            Instance = null;
    }
}