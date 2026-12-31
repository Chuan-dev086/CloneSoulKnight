using System;
using System.Collections;
using Script;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(BoxCollider2D), typeof(SpriteRenderer))]
public class Enemy : MonoBehaviour, IDamageable
{
    [Header("Stats")]
    [SerializeField] private int maxHp = 3;
    [SerializeField] private float moveSpeed = 2.5f;
    [SerializeField] private float stopDistance = 1.0f;

    [Header("Attack")]
    [SerializeField] private int contactDamage = 1;
    [SerializeField] private float attackRange = 1.2f;     // 要 >= stopDistance，否则打不到
    [SerializeField] private float attackCooldown = 1.0f;  // 攻击间隔

    [Header("Hit Flash")]
    [SerializeField] private float flashDuration = 0.08f;
    [SerializeField] private Color flashColor = Color.white;

    private int currentHp;
    private float nextAttackTime;
    private Rigidbody2D rb;
    private SpriteRenderer sr;
    private Color originalColor;
    private Transform player;
    private IDamageable playerDamageable;
    private Coroutine flashCoroutine;
    private WaitForSeconds flashWait;

    public event Action<int, int> OnHpChanged;
    public int CurrentHp => currentHp;
    public int MaxHp => maxHp;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();
        originalColor = sr.color;
        currentHp = maxHp;
        flashWait = new WaitForSeconds(flashDuration);

        rb.gravityScale = 0f;
        rb.freezeRotation = true;
    }

    private void Start()
    {
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
        {
            player = playerObj.transform;
            playerDamageable = playerObj.GetComponent<IDamageable>();
        }
    }

    private void FixedUpdate()
    {
        if (player == null)
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }

        Vector2 toPlayer = (Vector2)player.position - rb.position;
        float distance = toPlayer.magnitude;

        // 进入攻击范围且冷却好了，就对玩家造成伤害
        if (distance <= attackRange && Time.time >= nextAttackTime && playerDamageable != null)
        {
            playerDamageable.TakeDamage(contactDamage);
            nextAttackTime = Time.time + attackCooldown;
        }

        if (distance <= stopDistance)
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }

        rb.linearVelocity = toPlayer.normalized * moveSpeed;
    }

    public void TakeDamage(int damage)
    {
        currentHp -= damage;
        OnHpChanged?.Invoke(currentHp, maxHp);

        if (currentHp <= 0)
        {
            Destroy(gameObject);
            return;
        }

        if (flashCoroutine != null)
        {
            StopCoroutine(flashCoroutine);
        }
        flashCoroutine = StartCoroutine(FlashWhite());
    }

    private IEnumerator FlashWhite()
    {
        sr.color = flashColor;
        yield return flashWait;
        sr.color = originalColor;
        flashCoroutine = null;
    }
}