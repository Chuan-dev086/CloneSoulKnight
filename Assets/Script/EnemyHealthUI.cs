using System;
using UnityEngine;

public class EnemyHealthUi : MonoBehaviour
{
    [SerializeField] private Enemy enemy;
    [SerializeField] private HealthBar hpBar;

    private void Awake()
    {
        if (enemy == null)
        {
            enemy = GetComponentInParent<Enemy>();
        }
    }

    private void OnEnable()
    {
        if (enemy != null)
        {
            enemy.OnHpChanged += UpdateHp;
        }
    }

    private void OnDisable()
    {
        if (enemy != null)
        {
            enemy.OnHpChanged -= UpdateHp;
        }
    }

    private void Start()
    {
        if (enemy != null)
        {
            UpdateHp(enemy.CurrentHp, enemy.MaxHp);
        }
    }

    private void UpdateHp(int current, int max)
    {
        if (hpBar != null)
        {
            hpBar.UpdateBar(current, max);
        }
    }
}