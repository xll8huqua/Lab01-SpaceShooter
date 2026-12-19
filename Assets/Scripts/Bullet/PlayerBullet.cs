using UnityEngine;

namespace Lab01
{
    public class PlayerBullet : MonoBehaviour
    {
        [Header("Bullet Settings")]
        [SerializeField] private float _bulletSpeed = 20f;

        [SerializeField] private float _lifeTime = 5f;

        private Camera _mainCamera;

        private void Awake()
        {
            _mainCamera = Camera.main;
        }

        private void Start()
        {
            Destroy(gameObject, _lifeTime);
        }

        private void Update()
        {
            MoveBullet();
            CheckScreenBoundary();
        }

        private void MoveBullet()
        {
            transform.position +=
                transform.forward * _bulletSpeed * Time.deltaTime;
        }

        private void CheckScreenBoundary()
        {
            if (_mainCamera == null)
            {
                return;
            }

            Vector3 viewportPosition =
                _mainCamera.WorldToViewportPoint(transform.position);

            bool isOutsideScreen =
                viewportPosition.z < 0f ||
                viewportPosition.x < 0f ||
                viewportPosition.x > 1f ||
                viewportPosition.y < 0f ||
                viewportPosition.y > 1f;

            if (isOutsideScreen)
            {
                Destroy(gameObject);
            }
        }
    }
}
