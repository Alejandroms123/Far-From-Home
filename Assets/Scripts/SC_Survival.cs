using UnityEngine;

public class SC_Survival : MonoBehaviour
{
    [Header("Stats")]
    [SerializeField] private SC_StatsSliders _statsSliders;

    [Header("Hunger")]
    [SerializeField, Min(0f)] private float _hungerDecayPerHour = 0.02f;

    [Header("Thirst")]
    [SerializeField, Min(0f)] private float _thirstDecayPerHour = 0.035f;

    [Header("Health")]
    [SerializeField, Min(0f)] private float _healthRecoveryPerHour = 0.05f;
    [SerializeField, Min(0f)] private float _healthDecayPerEmptyStat = 0.05f;

    private float _lastTime;

    private void Start()
    {
        if (SC_DayNight.Instance != null)
            _lastTime = SC_DayNight.Instance.TimeOfDay;
    }

    private void Update()
    {
        if (SC_DayNight.Instance == null || _statsSliders == null)
            return;

        float currentTime = SC_DayNight.Instance.TimeOfDay;

        float elapsedTime = currentTime - _lastTime;

        if (elapsedTime < 0f)
            elapsedTime += 24f;

        if (elapsedTime <= 0f)
            return;

        UpdateSurvival(elapsedTime);

        _lastTime = currentTime;
    }

    private void UpdateSurvival(float elapsedTime)
    {
        // Hunger and thirst decay.
        float hungerLoss = _hungerDecayPerHour * elapsedTime;
        float thirstLoss = _thirstDecayPerHour * elapsedTime;

        _statsSliders.ApplyChanges(
            0f,
            -hungerLoss,
            -thirstLoss,
            0f
        );

        // Count empty survival stats.
        int emptyStats = 0;

        if (_statsSliders.Hunger <= 0f)
            emptyStats++;

        if (_statsSliders.Thirst <= 0f)
            emptyStats++;

        if (_statsSliders.Energy <= 0f)
            emptyStats++;

        // Health recovery or decay.
        float healthChange;

        if (emptyStats == 0)
        {
            healthChange = _healthRecoveryPerHour * elapsedTime;
        }
        else
        {
            healthChange = -_healthDecayPerEmptyStat * emptyStats * elapsedTime;
        }

        _statsSliders.ApplyChanges(
            healthChange,
            0f,
            0f,
            0f
        );
    }
}