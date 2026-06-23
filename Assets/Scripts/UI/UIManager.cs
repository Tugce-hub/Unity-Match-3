using UnityEngine;
using UnityEngine.UI;
using MatchThree.Gameplay;

namespace MatchThree.UI
{
    public class UIManager : MonoBehaviour
    {
        [SerializeField] private Text scoreText;
        [SerializeField] private Text movesText;
        [SerializeField] private GameObject gameOverPanel;
        [SerializeField] private Text gameOverTitle;

        public void OnScoreChanged(int score)
        {
            if (scoreText != null)
                scoreText.text = $"Puan: {score}";
        }

        public void OnMovesChanged(int moves)
        {
            if (movesText != null)
                movesText.text = $"Hamle: {moves}";
        }

        public void OnGameStateChanged(GameState state)
        {
            if (state == GameState.Playing) return;

            if (gameOverPanel != null)
                gameOverPanel.SetActive(true);

            if (gameOverTitle != null)
                gameOverTitle.text = state == GameState.Won ? "Kazandın!" : "Hamlen Kalmadı";
        }

        public void OnRestartButtonPressed()
        {
            GameManager.Instance.RestartLevel();
        }
    }
}
