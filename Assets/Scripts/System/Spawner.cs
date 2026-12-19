using UnityEngine;

namespace Lab01
{
    public class Spawner : MonoBehaviour
    {
        [Header("Asteroid Settings")]
        [SerializeField] private GameObject[] _asteroidPrefabs;
        [SerializeField] private float _asteroidSpawnRate = 2f;

        [Header("Enemy Settings")]
        [SerializeField] private GameObject _enemyPrefab;
        [SerializeField] private float _enemySpawnRate = 6f;

        [Header("Spawn Boundaries")]
        [SerializeField] private float _minX = -8f;
        [SerializeField] private float _maxX = 8f;
        [SerializeField] private float _spawnZ = 10f;

        private float _asteroidTimer;
        private float _enemyTimer;

        private void Update()
        {
            SpawnAsteroids();
            SpawnEnemies();
        }

        private void SpawnAsteroids()
        {
            _asteroidTimer += Time.deltaTime;

            if (_asteroidTimer >= _asteroidSpawnRate)
            {
                CreateAsteroid();
                _asteroidTimer = 0f;
            }
        }

        private void CreateAsteroid()
        {
            if (_asteroidPrefabs == null ||
                _asteroidPrefabs.Length == 0)
            {
                return;
            }

            int randomIndex =
                Random.Range(0, _asteroidPrefabs.Length);

            float randomX = Random.Range(_minX, _maxX);

            Vector3 spawnPosition =
                new Vector3(randomX, 0f, _spawnZ);

            Instantiate(
                _asteroidPrefabs[randomIndex],
                spawnPosition,
                Random.rotation
            );
        }

        private void SpawnEnemies()
        {
            if (_enemyPrefab == null)
            {
                return;
            }

            _enemyTimer += Time.deltaTime;

            if (_enemyTimer >= _enemySpawnRate)
            {
                CreateEnemy();
                _enemyTimer = 0f;
            }
        }

        private void CreateEnemy()
        {
            float randomX = Random.Range(_minX, _maxX);

            Vector3 spawnPosition =
                new Vector3(randomX, 0f, _spawnZ);

            Instantiate(
                _enemyPrefab,
                spawnPosition,
                Quaternion.identity
            );
        }
    }
}
