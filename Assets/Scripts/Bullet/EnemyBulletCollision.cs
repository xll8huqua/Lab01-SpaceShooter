using UnityEngine;

namespace Lab01
{
    public class EnemyBulletCollision : MonoBehaviour
    {
        [SerializeField] private int damage = 10;

        private void OnTriggerEnter(Collider other)
        {
            if (other.CompareTag("Player"))
            {
                PlayerHealth health =
                    other.GetComponent<PlayerHealth>();

                if (health != null)
                {
                    health.TakeDamage(damage);
                }

                Destroy(gameObject);
            }
        }
    }
}
