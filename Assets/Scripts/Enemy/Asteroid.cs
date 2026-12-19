using UnityEngine;

namespace Lab01
{
    public class Asteroid : MonoBehaviour
    {
        [Header("Movement Settings")]
        [SerializeField] private float _moveSpeed = 5f;

        [Header("Rotation Settings")]
        [SerializeField] private Vector3 _rotationSpeed =
            new Vector3(20f, 30f, 15f);

        [Header("Lifetime Settings")]
        [SerializeField] private float _lifeTime = 20f;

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
            MoveAsteroid();
            RotateAsteroid();
            CheckScreenBoundary();
        }

        private void MoveAsteroid()
        {
            // Move toward the player's direction
            transform.position +=
                Vector3.back * _moveSpeed * Time.deltaTime;
        }

        private void RotateAsteroid()
        {
            transform.Rotate(
                _rotationSpeed * Time.deltaTime,
                Space.Self
            );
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
                viewportPosition.x < -0.2f ||
                viewportPosition.x > 1.2f ||
                viewportPosition.y < -0.2f ||
                viewportPosition.y > 1.2f;

            if (isOutsideScreen)
            {
                Destroy(gameObject);
            }
        }
    }
}
