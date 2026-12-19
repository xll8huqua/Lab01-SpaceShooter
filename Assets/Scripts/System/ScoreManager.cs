using UnityEngine;
using TMPro;

namespace Lab01
{
    public class ScoreManager : MonoBehaviour
    {
        public static ScoreManager Instance;

        [SerializeField] private TMP_Text scoreText;

        private int score = 0;

        private void Awake()
        {
            Instance = this;
        }

        private void Start()
        {
            UpdateScoreUI();
        }

        public void AddScore(int amount)
        {
            score += amount;
            UpdateScoreUI();
        }

        private void UpdateScoreUI()
        {
            if (scoreText != null)
            {
                scoreText.text = "SCORE: " + score;
            }
        }

        public int GetScore()
        {
            return score;
        }

        public void ResetScore()
        {
            score = 0;
            UpdateScoreUI();
        }
    }
}
