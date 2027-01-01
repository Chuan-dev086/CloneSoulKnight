using UnityEngine;

public class PlayerHealthUI : MonoBehaviour
{
    [SerializeField] private PlayerHealth playerHealth;
    [SerializeField] private PlayerEnergy playerEnergy;

    [SerializeField] private HealthBar hpBar;
    [SerializeField] private HealthBar shieldBar;
    [SerializeField] private HealthBar energyBar;

    private void OnEnable()
    {
        if (playerHealth != null)
        {
            playerHealth.OnHpChanged += UpdateHp;
            playerHealth.OnShieldChanged += UpdateShield;
        }

        if (playerEnergy != null)
        {
            playerEnergy.OnEnergyChanged += UpdateEnergy;
        }
    }

    private void OnDisable()
    {
        if (playerHealth != null)
        {
            playerHealth.OnHpChanged -= UpdateHp;
            playerHealth.OnShieldChanged -= UpdateShield;
        }

        if (playerEnergy != null)
        {
            playerEnergy.OnEnergyChanged -= UpdateEnergy;
        }
    }

    private void Start()
    {
        if (playerHealth != null)
        {
            UpdateHp(playerHealth.CurrentHp, playerHealth.MaxHp);
            UpdateShield(playerHealth.CurrentShield, playerHealth.MaxShield);
        }

        if (playerEnergy != null)
        {
            UpdateEnergy(playerEnergy.CurrentEnergy, playerEnergy.MaxEnergy);
        }
    }

    private void UpdateHp(int current, int max)
    {
        if (hpBar != null) hpBar.UpdateBar(current, max);
    }

    private void UpdateShield(int current, int max)
    {
        if (shieldBar != null) shieldBar.UpdateBar(current, max);
    }

    private void UpdateEnergy(int current, int max)
    {
        if (energyBar != null) energyBar.UpdateBar(current, max);
    }
}