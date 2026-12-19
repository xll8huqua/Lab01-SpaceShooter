using UnityEngine;

namespace Lab01
{
    public class EnemyBullet : MonoBehaviour
    {
        [Header("Bullet Settings")]
        [SerializeField] private float _bulletSpeed = 10f;
        [SerializeField] private float _lifeTime = 5f;

        private Vector3 _moveDirection = Vector3.back;

        private void Start()
        {
            Destroy(gameObject, _lifeTime);
        }

        public void Initialize(Vector3 direction)
        {
            if (direction.sqrMagnitude > 0.001f)
            {
                _moveDirection = direction.normalized;
            }
        }

        private void Update()
        {
            MoveBullet();
        }

        private void MoveBullet()
        {
            transform.position +=
                _moveDirection * _bulletSpeed * Time.deltaTime;
        }
    }
}
