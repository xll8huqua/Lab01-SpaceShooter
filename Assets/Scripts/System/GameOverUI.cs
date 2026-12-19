using UnityEngine;
using TMPro;

namespace Lab01
{
    public class GameOverUI : MonoBehaviour
    {
        [SerializeField] private GameObject gameOverPanel;
        [SerializeField] private TMP_Text finalScoreText;

        private void Start()
        {
            if (gameOverPanel != null)
                gameOverPanel.SetActive(false);
            else
                Debug.LogError("Chua gan GameOverPanel!");
        }

        public void ShowGameOver()
        {
            if (gameOverPanel == null)
            {
                Debug.LogError("GameOverPanel dang bi null!");
                return;
            }

            // Hien thi diem cuoi cung
            if (finalScoreText != null)
            {
                int finalScore = 0;

                if (ScoreManager.Instance != null)
                {
                    finalScore = ScoreManager.Instance.GetScore();
                }

                finalScoreText.text = "FINAL SCORE: " + finalScore;
            }

            gameOverPanel.SetActive(true);
            gameOverPanel.transform.SetAsLastSibling();

            Debug.Log("DA HIEN GAME OVER PANEL!");
        }

        public void Restart()
        {
            Time.timeScale = 1f;
            GameOverManager.Instance.RestartGame();
        }
    }
}
