using UnityEngine;

namespace Lab01
{
    public class PlayerHealth : MonoBehaviour
    {
        [SerializeField] private int maxHealth = 100;

        private int currentHealth;

        private void Start()
        {
            currentHealth = maxHealth;
            Debug.Log("Player Health: " + currentHealth);
        }

        public void TakeDamage(int damage)
        {
            if (currentHealth <= 0) return;

            currentHealth -= damage;
            currentHealth = Mathf.Max(currentHealth, 0);

            Debug.Log("Player HP: " + currentHealth);

            if (currentHealth <= 0)
            {
                Die();
            }
        }

        private void Die()
        {
            Debug.Log("PlayerShip Destroyed!");

            if (GameOverManager.Instance != null)
            {
                GameOverManager.Instance.GameOver();
            }

            Destroy(gameObject);
        }
    }
}
