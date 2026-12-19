using UnityEngine;

namespace Lab01
{
    public class EnemyShip : MonoBehaviour
    {
        [Header("Movement Settings")]
        [SerializeField] private float _moveSpeed = 4f;

        [Header("Rotation Settings")]
        [SerializeField] private float _rotationSpeed = 180f;

        [Header("Target Settings")]
        [SerializeField] private Transform _player;

        [Header("Lifetime Settings")]
        [SerializeField] private float _lifeTime = 25f;

        private void Start()
        {
            Destroy(gameObject, _lifeTime);

            if (_player == null)
            {
                GameObject playerObject =
                    GameObject.FindGameObjectWithTag("Player");

                if (playerObject != null)
                {
                    _player = playerObject.transform;
                }
            }
        }

        private void Update()
        {
            MoveTowardsPlayer();
            CheckScreenBoundary();
        }

        private void MoveTowardsPlayer()
        {
            Vector3 direction;

            if (_player != null)
            {
                direction = _player.position - transform.position;
            }
            else
            {
                direction = Vector3.back;
            }

            direction.y = 0f;

            if (direction.sqrMagnitude < 0.0001f)
            {
                return;
            }

            direction.Normalize();

            Quaternion targetRotation =
                Quaternion.LookRotation(direction, Vector3.up);

            transform.rotation = Quaternion.RotateTowards(
                transform.rotation,
                targetRotation,
                _rotationSpeed * Time.deltaTime
            );

            transform.position +=
                direction * _moveSpeed * Time.deltaTime;
        }

        private void CheckScreenBoundary()
        {
            Camera mainCamera = Camera.main;

            if (mainCamera == null)
            {
                return;
            }

            Vector3 viewportPosition =
                mainCamera.WorldToViewportPoint(transform.position);

            bool outsideScreen =
                viewportPosition.z < 0f ||
                viewportPosition.x < -0.2f ||
                viewportPosition.x > 1.2f ||
                viewportPosition.y < -0.2f ||
                viewportPosition.y > 1.2f;

            if (outsideScreen)
            {
                Destroy(gameObject);
            }
        }
    }
}
