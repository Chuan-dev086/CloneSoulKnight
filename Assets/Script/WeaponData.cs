using UnityEngine;

namespace Script
{
    [CreateAssetMenu(fileName = "NewWeaponData", menuName = "Scriptable Objects/Weapon Data")]
    public class WeaponData : ScriptableObject
    {
        [Header("Basic Info")]
        public string weaponName;
        public Sprite weaponSprite;
        public GameObject bulletPrefab;

        [Header("Combat Stats")]
        public int damage = 1;
        public float fireRate = 0.2f;      // 攻击间隔（秒）
        public float bulletSpeed = 12f;
        public int energyCost = 0;         // 蓝耗（元气骑士风格）

        [Header("Spread & Multi-shot")]
        public int bulletsPerShot = 1;     // 单次发射数量（手枪=1，霰弹枪=5）
        public float spreadAngle = 0f;     // 散射角度（度）
    }
}