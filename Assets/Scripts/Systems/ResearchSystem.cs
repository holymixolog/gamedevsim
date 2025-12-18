using System;
using UnityEngine;

public class ResearchSystem : MonoBehaviour
{
    public int ResearchPoints = 10000;

    public event Action OnResearchChanged;

    public void Add(int amount)
    {
        if (amount == 0) return;

        ResearchPoints += amount;
        if (ResearchPoints < 0) ResearchPoints = 0;

        OnResearchChanged?.Invoke();
    }

    public bool Spend(int amount)
    {
        if (amount <= 0) return true;
        if (ResearchPoints < amount) return false;

        ResearchPoints -= amount;
        OnResearchChanged?.Invoke();
        return true;
    }

    public string GetResearchString()
    {
        return ResearchPoints.ToString();
    }
}
