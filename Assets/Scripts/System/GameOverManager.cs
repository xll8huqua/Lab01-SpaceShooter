using UnityEngine;
using UnityEngine.SceneManagement;

namespace Lab01
{
    public class GameOverManager : MonoBehaviour
    {
        public static GameOverManager Instance;

        [SerializeField] private GameOverUI gameOverUI;

        private bool isGameOver = false;

        private void Awake()
        {
            Instance = this;
            Time.timeScale = 1f;
        }

        public void GameOver()
        {
            if (isGameOver) return;

            isGameOver = true;

            Debug.Log("GAME OVER!");

            if (gameOverUI != null)
            {
                gameOverUI.ShowGameOver();
            }
            else
            {
                Debug.LogError("Chua gan GameOverUI!");
            }

            Time.timeScale = 0f;
        }

        public void RestartGame()
        {
            Time.timeScale = 1f;

            SceneManager.LoadScene(
                SceneManager.GetActiveScene().buildIndex
            );
        }
    }
}
