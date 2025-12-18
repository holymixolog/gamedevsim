using System;
using UnityEngine;

public class EconomySystem : MonoBehaviour
{
    [Header("Деньги")]
    public long Money = 1000000;

    [Header("Ежемесячно (Проживание)")]
    public long MonthlyLivingCost = 3000;

    public event Action OnMoneyChanged;

    private GameTimeSystem _time;

    private void Awake()
    {
        _time = GetComponent<GameTimeSystem>();
    }

    private void OnEnable()
    {
        if (_time == null) _time = GetComponent<GameTimeSystem>();
        if (_time != null) _time.OnMonthChanged += HandleMonthChanged;
    }

    private void OnDisable()
    {
        if (_time != null) _time.OnMonthChanged -= HandleMonthChanged;
    }

    private void HandleMonthChanged()
    {
        Spend(MonthlyLivingCost);
    }

    public void AddMoney(long amount)
    {
        if (amount == 0) return;

        Money += amount;
        if (Money < 0) Money = 0;

        OnMoneyChanged?.Invoke();
    }

    public void Spend(long amount)
    {
        if (amount <= 0) return;

        Money -= amount;
        if (Money < 0) Money = 0;

        OnMoneyChanged?.Invoke();
    }

    public string GetMoneyString(string prefix = "$")
    {
        return prefix + Money.ToString();
    }
}
