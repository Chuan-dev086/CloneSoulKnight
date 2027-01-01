using System;
using UnityEngine;

public class PlayerEnergy : MonoBehaviour
{
    [Header("Energy Settings")]
    [SerializeField] private int maxEnergy = 180;

    public event Action<int, int> OnEnergyChanged;

    public int CurrentEnergy => currentEnergy;
    public int MaxEnergy => maxEnergy;

    private int currentEnergy;

    private void Awake()
    {
        currentEnergy = maxEnergy;
    }

    private void Start()
    {
        OnEnergyChanged?.Invoke(currentEnergy, maxEnergy);
    }

    public bool TrySpendEnergy(int amount)
    {
        if (amount <= 0) return true;
        if (currentEnergy < amount) return false;

        currentEnergy -= amount;
        OnEnergyChanged?.Invoke(currentEnergy, maxEnergy);
        return true;
    }

    public void RestoreEnergy(int amount)
    {
        if (amount <= 0) return;

        currentEnergy = Mathf.Min(maxEnergy, currentEnergy + amount);
        OnEnergyChanged?.Invoke(currentEnergy, maxEnergy);
    }
}