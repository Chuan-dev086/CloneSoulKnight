using UnityEngine;

public class WeaponController : MonoBehaviour
{
    [Header("Reference Settings")]
    public Transform gunTransform;
    public Transform firePoint;
    public GameObject bulletPrefab;
    
    [Header("Weapon Stats")]
    public float fireRate = 0.2f;
    private float nextFireTime = 0f;

    void Update()
    {
        AimAtMouse();

        // Fire continuously while holding left mouse button, respecting cooldown
        if (Input.GetMouseButton(0) && Time.time >= nextFireTime)
        {
            Shoot();
            nextFireTime = Time.time + fireRate;
        }
    }

    void AimAtMouse()
    {
        // Convert mouse screen position to 2D world position
        Vector3 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        mousePos.z = 0f;

        // Calculate direction and rotation angle toward the mouse
        Vector2 direction = (mousePos - transform.position).normalized;
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

        // Rotate the gun around the Z-axis
        gunTransform.rotation = Quaternion.Euler(0, 0, angle);
    }

    void Shoot()
    {
        // Spawn bullet at firePoint with the gun's current rotation
        Instantiate(bulletPrefab, firePoint.position, gunTransform.rotation);
    }
}