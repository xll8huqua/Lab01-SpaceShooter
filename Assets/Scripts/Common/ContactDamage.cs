using UnityEngine;

namespace Lab01
{
    public class ContactDamage : MonoBehaviour
    {
        [Header("Damage Settings")]
        [SerializeField] private int damage = 20;

        private void OnTriggerEnter(Collider other)
        {
            if (other.CompareTag("Player"))
            {
                PlayerHealth health =
                    other.GetComponentInParent<PlayerHealth>();

                if (health != null)
                {
                    health.TakeDamage(damage);
                }

                Destroy(gameObject);
            }
        }
    }
}
