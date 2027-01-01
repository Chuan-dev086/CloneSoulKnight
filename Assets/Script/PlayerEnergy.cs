using System;
using UnityEngine;

public class PlayerEnergy : MonoBehaviour
{
    [Header("Energy Settings")]
    [SerializeField] private int maxEnergy = 180;

    [Header("Auto Regen (Optional)")]
    [SerializeField] private bool enableAutoRegen = true;
    [SerializeField] private float regenDelay = 2.0f;    // 停止耗蓝多久后开始回蓝
    [SerializeField] private float regenInterval = 0.5f; // 每隔几秒回一次
    [SerializeField] private int regenAmount = 2;        // 每次回几点蓝

    public event Action<int, int> OnEnergyChanged;

    public int CurrentEnergy => currentEnergy;
    public int MaxEnergy => maxEnergy;

    private int currentEnergy;
    private float lastSpendTime;
    private float nextRegenTime;

    private void Awake()
    {
        currentEnergy = maxEnergy;
    }

    private void Start()
    {
        OnEnergyChanged?.Invoke(currentEnergy, maxEnergy);
    }

    private void Update()
    {
        if (!enableAutoRegen || currentEnergy >= maxEnergy) return;

        if (Time.time - lastSpendTime >= regenDelay && Time.time >= nextRegenTime)
        {
            RestoreEnergy(regenAmount);
            nextRegenTime = Time.time + regenInterval;
        }
    }

    public bool TrySpendEnergy(int amount)
    {
        if (amount <= 0) return true;
        if (currentEnergy < amount)
        {
            Debug.Log($"[PlayerEnergy] 蓝量不足！当前: {currentEnergy}/{maxEnergy}，需要: {amount}");
            return false;
        }

        currentEnergy -= amount;
        lastSpendTime = Time.time;
        nextRegenTime = Time.time + regenDelay;
        OnEnergyChanged?.Invoke(currentEnergy, maxEnergy);
        Debug.Log($"[PlayerEnergy] 消耗 {amount} 点能量 -> Energy: {currentEnergy}/{maxEnergy}");
        return true;
    }

    public void RestoreEnergy(int amount)
    {
        if (amount <= 0) return;

        currentEnergy = Mathf.Min(maxEnergy, currentEnergy + amount);
        OnEnergyChanged?.Invoke(currentEnergy, maxEnergy);
        Debug.Log($"[PlayerEnergy] 恢复 {amount} 点能量 -> Energy: {currentEnergy}/{maxEnergy}");
    }
}