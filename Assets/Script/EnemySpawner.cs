using UnityEngine;

namespace Script
{
    public class EnemySpawner : MonoBehaviour
    {
        [SerializeField] private GameObject enemyPrefab;
        [SerializeField] private Transform[] spawnPoints;
        [SerializeField] private float spawnInterval = 2f;
        [SerializeField] private int maxEnemies = 10;

        private float spawnTimer;

        private void Start()
        {
            spawnTimer = spawnInterval;
        }

        private void Update()
        {
            if (enemyPrefab == null)
            {
                return;
            }

            if (GameObject.FindGameObjectsWithTag("Enemy").Length >= maxEnemies)
            {
                return;
            }

            spawnTimer -= Time.deltaTime;
            if (spawnTimer <= 0f)
            {
                SpawnEnemy();
                spawnTimer = spawnInterval;
            }
        }

        private void SpawnEnemy()
        {
            Vector3 spawnPos = GetSpawnPosition();
            Instantiate(enemyPrefab, spawnPos, Quaternion.identity);
        }

        private Vector3 GetSpawnPosition()
        {
            if (spawnPoints != null && spawnPoints.Length > 0)
            {
                int index = Random.Range(0, spawnPoints.Length);
                if (spawnPoints[index] != null)
                {
                    return spawnPoints[index].position;
                }
            }

            return transform.position;
        }
    }
}