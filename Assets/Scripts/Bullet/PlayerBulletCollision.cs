using UnityEngine;

namespace Lab01
{
    public class PlayerBulletCollision : MonoBehaviour
    {
        [Header("Score Settings")]
        [SerializeField] private int enemyScore = 100;
        [SerializeField] private int asteroidScore = 50;

        [Header("Sound Settings")]
        [SerializeField] private AudioClip enemyExplosionSound;
        [SerializeField] private AudioClip asteroidExplosionSound;

        private void OnTriggerEnter(Collider other)
        {
            if (other.CompareTag("Enemy"))
            {
                if (ScoreManager.Instance != null)
                    ScoreManager.Instance.AddScore(enemyScore);

                PlayExplosionSound(enemyExplosionSound);

                Destroy(other.gameObject);
                Destroy(gameObject);
            }
            else if (other.CompareTag("Asteroid"))
            {
                if (ScoreManager.Instance != null)
                    ScoreManager.Instance.AddScore(asteroidScore);

                PlayExplosionSound(asteroidExplosionSound);

                Destroy(other.gameObject);
                Destroy(gameObject);
            }
        }

        private void PlayExplosionSound(AudioClip clip)
        {
            if (clip != null && AudioManager.Instance != null)
            {
                AudioManager.Instance.PlaySFX(clip);
            }
        }
    }
}
