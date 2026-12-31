using UnityEngine;
using Script;

public class WeaponController : MonoBehaviour
{
    [Header("Reference Settings")]
    public Transform gunTransform;
    public SpriteRenderer gunRenderer;
    public Transform firePoint;

    [Header("Weapon Data")]
    public WeaponData currentWeapon;

    private Camera mainCam;
    private float nextFireTime = 0f;

    void Start()
    {
        mainCam = Camera.main;
        ApplyWeaponData();
    }

    // 切换武器时调用此方法即可
    public void EquipWeapon(WeaponData newWeapon)
    {
        currentWeapon = newWeapon;
        ApplyWeaponData();
    }

    private void ApplyWeaponData()
    {
        if (currentWeapon == null) return;
        if (gunRenderer != null && currentWeapon.weaponSprite != null)
        {
            gunRenderer.sprite = currentWeapon.weaponSprite;
        }
    }

    void Update()
    {
        if (currentWeapon == null) return;

        AimAtMouse();

        if (Input.GetMouseButton(0) && Time.time >= nextFireTime)
        {
            Shoot();
            nextFireTime = Time.time + currentWeapon.fireRate;
        }
    }

    void AimAtMouse()
    {
        Vector3 mousePos = mainCam.ScreenToWorldPoint(Input.mousePosition);
        mousePos.z = 0f;

        Vector2 direction = (mousePos - gunTransform.position).normalized;
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

        gunTransform.rotation = Quaternion.Euler(0, 0, angle);

        Vector3 scale = gunTransform.localScale;
        scale.y = (angle > 90f || angle < -90f) ? -1f : 1f;
        gunTransform.localScale = scale;
    }

    void Shoot()
    {
        int count = currentWeapon.bulletsPerShot;
        float spread = currentWeapon.spreadAngle;

        for (int i = 0; i < count; i++)
        {
            float randomOffset = Random.Range(-spread / 2f, spread / 2f);
            Quaternion bulletRotation = gunTransform.rotation * Quaternion.Euler(0, 0, randomOffset);

            GameObject bulletObj = Instantiate(currentWeapon.bulletPrefab, firePoint.position, bulletRotation);

            if (bulletObj.TryGetComponent<Bullet>(out var bullet))
            {
                bullet.Init(currentWeapon.damage, currentWeapon.bulletSpeed);
            }
        }
    }
}