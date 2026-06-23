using UnityEngine;
using UnityEngine.Events;

namespace MatchThree.Gameplay
{
    public enum GameState
    {
        Playing,
        Won,
        Lost
    }

    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

        [Header("Hedefler")]
        [SerializeField] private int scoreTarget = 500;
        [SerializeField] private int startingMoves = 20;

        public UnityEvent<int> OnScoreChanged;
        public UnityEvent<int> OnMovesChanged;
        public UnityEvent<GameState> OnGameStateChanged;

        private const string BestScoreKey = "MatchThree.BestScore";

        public int Score { get; private set; }
        public int BestScore { get; private set; }
        public int MovesLeft { get; private set; }
        public GameState State { get; private set; }

        private void Awake()
        {
            Instance = this;
        }

        private void Start()
        {
            Score = 0;
            BestScore = PlayerPrefs.GetInt(BestScoreKey, 0);
            MovesLeft = startingMoves;
            State = GameState.Playing;

            OnScoreChanged?.Invoke(Score);
            OnMovesChanged?.Invoke(MovesLeft);
        }

        public void AddScore(int matchedTileCount)
        {
            if (State != GameState.Playing) return;

            // Basit bir puanlama: her taş 10 puan, 3'ten büyük zincirler bonus alır.
            int basePoints = matchedTileCount * 10;
            int bonus = matchedTileCount > 3 ? (matchedTileCount - 3) * 5 : 0;

            Score += basePoints + bonus;

            if (Score > BestScore)
            {
                BestScore = Score;
                PlayerPrefs.SetInt(BestScoreKey, BestScore);
            }

            OnScoreChanged?.Invoke(Score);
        }

        public void ConsumeMove()
        {
            if (State != GameState.Playing) return;

            MovesLeft = Mathf.Max(0, MovesLeft - 1);
            OnMovesChanged?.Invoke(MovesLeft);

            if (MovesLeft == 0 && State == GameState.Playing)
                SetState(Score >= scoreTarget ? GameState.Won : GameState.Lost);
        }

        private void SetState(GameState newState)
        {
            State = newState;
            OnGameStateChanged?.Invoke(newState);
        }

        public void RestartLevel()
        {
            UnityEngine.SceneManagement.SceneManager.LoadScene(
                UnityEngine.SceneManagement.SceneManager.GetActiveScene().name);
        }
    }
}
