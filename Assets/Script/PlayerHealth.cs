using System.Collections;
using System;
using Script;
using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class PlayerHealth : MonoBehaviour, IDamageable
{
    [Header("Health & Shield")]
    [SerializeField] private int maxHp = 5;
    [SerializeField] private int maxShield = 5;

    [Header("Shield Regen")]
    [SerializeField] private float shieldRegenDelay = 3.0f;    // 脱战多久开始回盾
    [SerializeField] private float shieldRegenInterval = 1.0f; // 每隔几秒回 1 点盾

    [Header("Invincibility & Hit Feedback")]
    [SerializeField] private float invincibleDuration = 1.0f;  // 受击无敌时间
    [SerializeField] private Color hitColor = Color.red;
    [SerializeField] private float blinkInterval = 0.1f;

    public int CurrentHp => currentHp;
    public int MaxHp => maxHp;
    public int CurrentShield => currentShield;
    public int MaxShield => maxShield;
    public bool IsDead => currentHp <= 0;

    private int currentHp;
    private int currentShield;
    private float lastDamageTime;
    private float nextShieldRegenTime;
    private bool isInvincible;
    
    public event Action<int, int> OnHpChanged;
    public event Action<int, int> OnShieldChanged; 

    private SpriteRenderer sr;
    private Color originalColor;
    private Coroutine invincibleCoroutine;

    private void Start()
    {
        OnHpChanged?.Invoke(currentHp, maxHp);
        OnShieldChanged?.Invoke(currentShield, maxShield);
    }

    private void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        originalColor = sr.color;
        currentHp = maxHp;
        currentShield = maxShield;
    }

    private void Update()
    {
        if (IsDead || currentShield >= maxShield) return;

        // 脱战超过延迟时间后，每隔固定间隔恢复 1 点护盾
        if (Time.time - lastDamageTime >= shieldRegenDelay && Time.time >= nextShieldRegenTime)
        {
            currentShield++;
            OnShieldChanged?.Invoke(currentShield, maxShield);
            nextShieldRegenTime = Time.time + shieldRegenInterval;
            Debug.Log($"[PlayerHealth] 护盾恢复 -> Shield: {currentShield}/{maxShield}, HP: {currentHp}/{maxHp}");
        }
    }

    public void TakeDamage(int damage)
    {
        if (IsDead || isInvincible || damage <= 0) return;

        lastDamageTime = Time.time;
        nextShieldRegenTime = Time.time + shieldRegenDelay;

        // 优先扣护盾，溢出部分再扣血
        int remainingDamage = damage;
        if (currentShield > 0)
        {
            int shieldAbsorbed = Mathf.Min(currentShield, remainingDamage);
            currentShield -= shieldAbsorbed;
            remainingDamage -= shieldAbsorbed;
        }

        if (remainingDamage > 0)
        {
            currentHp = Mathf.Max(0, currentHp - remainingDamage);
        }

        Debug.Log($"[PlayerHealth] 受到 {damage} 点伤害 -> Shield: {currentShield}/{maxShield}, HP: {currentHp}/{maxHp}");
        OnShieldChanged?.Invoke(currentShield, maxShield);
        OnHpChanged?.Invoke(currentHp, maxHp);
        if (currentHp <= 0)
        {
            Die();
            return;
        }

        if (invincibleCoroutine != null)
        {
            StopCoroutine(invincibleCoroutine);
        }
        invincibleCoroutine = StartCoroutine(InvincibleFlash());
    }

    private IEnumerator InvincibleFlash()
    {
        isInvincible = true;
        float elapsed = 0f;

        while (elapsed < invincibleDuration)
        {
            sr.color = hitColor;
            yield return new WaitForSeconds(blinkInterval);
            sr.color = originalColor;
            yield return new WaitForSeconds(blinkInterval);
            elapsed += blinkInterval * 2f;
        }

        sr.color = originalColor;
        isInvincible = false;
        invincibleCoroutine = null;
    }

    private void Die()
    {
        Debug.Log("[PlayerHealth] 玩家阵亡！");
        // 先禁用控制和碰撞，避免死了还能移动或开枪
        if (TryGetComponent(out PlayerController controller)) controller.enabled = false;
        if (TryGetComponent(out WeaponController weapon)) weapon.enabled = false;
        if (TryGetComponent(out Collider2D col)) col.enabled = false;
        if (TryGetComponent(out Rigidbody2D rb)) rb.linearVelocity = Vector2.zero;

        sr.color = new Color(0.3f, 0.3f, 0.3f, 0.5f);
    }
}