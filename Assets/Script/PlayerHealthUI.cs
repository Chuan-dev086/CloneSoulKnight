using UnityEngine;

public class PlayerHealthUI : MonoBehaviour
{
    [SerializeField] private PlayerHealth playerHealth;
    [SerializeField] private HealthBar hpBar;
    [SerializeField] private HealthBar shieldBar;

    private void OnEnable()
    {
        if (playerHealth == null) return;
        playerHealth.OnHpChanged += UpdateHP;
        playerHealth.OnShieldChanged += UpdateShield;
    }

    private void OnDisable()
    {
        if (playerHealth == null) return;
        playerHealth.OnHpChanged -= UpdateHP;
        playerHealth.OnShieldChanged -= UpdateShield;
    }

    private void Start()
    {
        if (playerHealth == null) return;
        UpdateHP(playerHealth.CurrentHp, playerHealth.MaxHp);
        UpdateShield(playerHealth.CurrentShield, playerHealth.MaxShield);
    }

    private void UpdateHP(int current, int max)
    {
        if (hpBar != null) hpBar.UpdateBar(current, max);
    }

    private void UpdateShield(int current, int max)
    {
        if (shieldBar != null) shieldBar.UpdateBar(current, max);
    }
}