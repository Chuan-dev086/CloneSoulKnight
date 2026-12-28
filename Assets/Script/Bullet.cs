using Script;
using UnityEngine;

public class Bullet : MonoBehaviour
{
    public float speed = 12f;
    public float lifeTime = 2f;
    public int damage = 1;

    private Rigidbody2D rb;

    void Start()
    {
        // Get Rigidbody2D and move forward along local X-axis
        rb = GetComponent<Rigidbody2D>();
        rb.linearVelocity = transform.right * speed;
        // Destroy bullet automatically after lifeTime expires
        Destroy(gameObject, lifeTime);
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        // Ignore collisions with the player or other bullets
        if (collision.CompareTag("Player") || collision.GetComponent<Bullet>() != null)
            return;

        IDamageable damageable = collision.GetComponent<IDamageable>();
        if (damageable != null)
        {
            damageable.TakeDamage(damage);
        }
        
        // Destroy bullet when hitting anything else (walls, enemies, etc.)
        Destroy(gameObject);
    }
}