using System.Collections.Generic;
using UnityEngine;
using Script;

public class WeaponController : MonoBehaviour
{
    [Header("Reference Settings")]
    public Transform gunTransform;
    public SpriteRenderer gunRenderer;
    public Transform firePoint;
    public PlayerEnergy playerEnergy; // 用于扣除射击蓝耗

    [Header("Weapon Inventory")]
    public List<WeaponData> weapons = new List<WeaponData>(); // 把 Pistol 和 Shotgun 都拖进来
    public WeaponData currentWeapon;

    private Camera mainCam;
    private int currentWeaponIndex = 0;
    private float nextFireTime = 0f;

    void Start()
    {
        mainCam = Camera.main;

        // 如果武器列表不为空，默认装备第 1 把
        if (weapons != null && weapons.Count > 0)
        {
            currentWeaponIndex = 0;
            EquipWeapon(weapons[currentWeaponIndex]);
        }
        else
        {
            ApplyWeaponData();
        }
    }

    public void EquipWeapon(WeaponData newWeapon)
    {
        currentWeapon = newWeapon;
        ApplyWeaponData();
        if (currentWeapon != null)
        {
            Debug.Log($"[WeaponController] 切换武器 -> {currentWeapon.weaponName}");
        }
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
        HandleWeaponSwitch();

        if (currentWeapon == null) return;

        AimAtMouse();

        if (Input.GetMouseButton(0) && Time.time >= nextFireTime)
        {
            if (playerEnergy == null || playerEnergy.TrySpendEnergy(currentWeapon.energyCost))
            {
                Shoot();
                nextFireTime = Time.time + currentWeapon.fireRate;
            }
        }
    }

    private void HandleWeaponSwitch()
    {
        if (weapons == null || weapons.Count <= 1) return;

        // 按 Q 键切换下一把武器
        if (Input.GetKeyDown(KeyCode.Q))
        {
            currentWeaponIndex = (currentWeaponIndex + 1) % weapons.Count;
            EquipWeapon(weapons[currentWeaponIndex]);
        }

        // 支持鼠标滚轮切换
        float scroll = Input.GetAxis("Mouse ScrollWheel");
        if (scroll > 0f)
        {
            currentWeaponIndex = (currentWeaponIndex + 1) % weapons.Count;
            EquipWeapon(weapons[currentWeaponIndex]);
        }
        else if (scroll < 0f)
        {
            currentWeaponIndex = (currentWeaponIndex - 1 + weapons.Count) % weapons.Count;
            EquipWeapon(weapons[currentWeaponIndex]);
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