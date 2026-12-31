using UnityEngine;

namespace Script
{
    public class EnemySpawner : MonoBehaviour
    {
        [SerializeField] private GameObject enemyPrefab;
        [SerializeField] private Transform[] spawnPoints;
        [SerializeField] private float waveInterval = 2f;
        [SerializeField] private int totalWaves = 4;
        [SerializeField] private int enemiesPerWave = 3;
        [SerializeField] private int maxEnemies = 12;

        private int currentWave;
        private int totalSpawned;
        private float spawnTimer;
        private bool isWaitingForNextWave;
        private bool isFinished;

        private void Start()
        {
            spawnTimer = waveInterval;
            isWaitingForNextWave = true;
        }

        private void Update()
        {
            if (isFinished || enemyPrefab == null)
            {
                return;
            }

            int currentAlive = GameObject.FindGameObjectsWithTag("Enemy").Length;

            if (currentAlive > 0)
            {
                return;
            }

            if (currentWave >= totalWaves || totalSpawned >= maxEnemies)
            {
                isFinished = true;
                return;
            }

            if (!isWaitingForNextWave)
            {
                isWaitingForNextWave = true;
                spawnTimer = waveInterval;
            }

            spawnTimer -= Time.deltaTime;
            if (spawnTimer <= 0f)
            {
                SpawnWave(currentAlive);
                isWaitingForNextWave = false;
            }
        }

        private void SpawnWave(int currentAlive)
        {
            int canSpawn = Mathf.Min(enemiesPerWave, maxEnemies - totalSpawned, maxEnemies - currentAlive);

            for (int i = 0; i < canSpawn; i++)
            {
                Vector3 spawnPos = GetSpawnPosition();
                Instantiate(enemyPrefab, spawnPos, Quaternion.identity);
                totalSpawned++;
            }

            currentWave++;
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