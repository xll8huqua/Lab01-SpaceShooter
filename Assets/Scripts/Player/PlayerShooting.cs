
using UnityEngine;
using UnityEngine.InputSystem;

namespace Lab01
{
    public class PlayerShooting : MonoBehaviour
    {
        [Header("Shooting Settings")]
        [SerializeField] private GameObject _bulletPrefab;
        [SerializeField] private Transform _muzzle;
        [SerializeField] private float _fireRate = 5f;

        [Header("Sound Settings")]
        [SerializeField] private AudioClip _shootSound;

        private float _nextFireTime;

        private void Update()
        {
            HandleShooting();
        }

        private void HandleShooting()
        {
            if (Mouse.current == null)
            {
                return;
            }

            if (Mouse.current.leftButton.isPressed &&
                Time.time >= _nextFireTime)
            {
                Shoot();
                _nextFireTime = Time.time + (1f / _fireRate);
            }
        }

        private void Shoot()
        {
            if (_bulletPrefab == null || _muzzle == null)
            {
                Debug.LogWarning(
                    "PlayerShooting: Bullet Prefab or Muzzle is missing!"
                );
                return;
            }

            Instantiate(
                _bulletPrefab,
                _muzzle.position,
                _muzzle.rotation
            );

            if (_shootSound != null &&
                AudioManager.Instance != null)
            {
                AudioManager.Instance.PlaySFX(_shootSound);
            }
        }
    }
}
