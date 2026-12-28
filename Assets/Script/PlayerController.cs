using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("Movement Settings")]
    public float moveSpeed = 5f;

    private Rigidbody2D rb;
    private Vector2 moveInput;

    void Start()
    {
        // Cache the Rigidbody2D component
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        // Read raw WASD / Arrow key input (-1, 0, or 1)
        moveInput.x = Input.GetAxisRaw("Horizontal");
        moveInput.y = Input.GetAxisRaw("Vertical");

        // Normalize vector to prevent faster diagonal movement
        moveInput = moveInput.normalized;
    }

    void FixedUpdate()
    {
        // Apply 2D physics velocity (Unity 6)
        rb.linearVelocity = moveInput * moveSpeed;
    }
}