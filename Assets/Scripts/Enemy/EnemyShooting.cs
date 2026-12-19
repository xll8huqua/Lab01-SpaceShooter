using UnityEngine;

namespace Lab01
{
    public class EnemyShooting : MonoBehaviour
    {
        [Header("Shooting Settings")]
        [SerializeField] private GameObject _bulletPrefab;
        [SerializeField] private Transform _firePoint;
        [SerializeField] private float _fireRate = 2f;

        private Transform _player;
        private float _fireTimer;

        private void Start()
        {
            GameObject playerObject =
                GameObject.FindGameObjectWithTag("Player");

            if (playerObject != null)
            {
                _player = playerObject.transform;
            }

            _fireTimer = _fireRate;
        }

        private void Update()
        {
            if (_player == null || _bulletPrefab == null)
            {
                return;
            }

            _fireTimer -= Time.deltaTime;

            if (_fireTimer <= 0f)
            {
                Shoot();
                _fireTimer = _fireRate;
            }
        }

        private void Shoot()
        {
            Vector3 spawnPosition = _firePoint != null
                ? _firePoint.position
                : transform.position;

            Vector3 direction =
                _player.position - spawnPosition;

            direction.y = 0f;

            if (direction.sqrMagnitude < 0.001f)
            {
                return;
            }

            direction.Normalize();

            GameObject bullet = Instantiate(
                _bulletPrefab,
                spawnPosition,
                Quaternion.LookRotation(direction)
            );

            EnemyBullet bulletScript =
                bullet.GetComponent<EnemyBullet>();

            if (bulletScript != null)
            {
                bulletScript.Initialize(direction);
            }
        }
    }
}
