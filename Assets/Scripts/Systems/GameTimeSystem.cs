using System;
using UnityEngine;

public class GameTimeSystem : MonoBehaviour
{
    [Header("Время")]
    [Tooltip("Сколько секунд реального времени = 1 игровая неделя")]
    public float SecondsPerWeek = 120f;

    [Header("Старт")]
    public int Year = 1;
    public int Month = 1;
    public int Week = 1;

    public bool IsPaused { get; private set; } = false;
    public float Speed { get; private set; } = 1f;

    public event Action OnDateChanged;
    public event Action OnSpeedChanged;
    public event Action OnMonthChanged;

    private float _accum;

    private void Update()
    {
        if (IsPaused) return;

        _accum += Time.deltaTime * Speed;

        while (_accum >= SecondsPerWeek)
        {
            _accum -= SecondsPerWeek;
            AdvanceWeek();
        }
    }

    public void PauseToggle()
    {
        IsPaused = !IsPaused;
        OnSpeedChanged?.Invoke();
    }

    public void SetSpeed(float speed)
    {
        Speed = Mathf.Max(0f, speed);
        IsPaused = Speed <= 0f;
        OnSpeedChanged?.Invoke();
    }

    public string GetDateString()
    {
        return $"Г{Year}М{Month}Н{Week}";
    }

    private void AdvanceWeek()
    {
        Week++;

        bool monthChanged = false;

        if (Week > 4)
        {
            Week = 1;
            Month++;
            monthChanged = true;
        }

        if (Month > 12)
        {
            Month = 1;
            Year++;
        }

        if (monthChanged)
            OnMonthChanged?.Invoke();

        OnDateChanged?.Invoke();
    }
}
