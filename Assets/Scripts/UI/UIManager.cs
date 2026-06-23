using UnityEngine;
using MatchThree.Gameplay;

namespace MatchThree.UI
{
    // Legacy uGUI Text/Canvas font kurulumu bu projede güvenilir render etmediği için
    // skor/hamle/oyun-sonu arayüzünü doğrudan OnGUI ile çiziyoruz.
    public class UIManager : MonoBehaviour
    {
        private int _score;
        private int _bestScore;
        private int _moves;
        private GameState _state = GameState.Playing;
        private GUIStyle _labelStyle;
        private GUIStyle _titleStyle;
        private GUIStyle _buttonStyle;

        private void Start()
        {
            if (GameManager.Instance == null) return;

            GameManager.Instance.OnScoreChanged.AddListener(OnScoreChanged);
            GameManager.Instance.OnMovesChanged.AddListener(OnMovesChanged);
            GameManager.Instance.OnGameStateChanged.AddListener(OnGameStateChanged);

            OnScoreChanged(GameManager.Instance.Score);
            OnMovesChanged(GameManager.Instance.MovesLeft);
        }

        private void Update()
        {
            if (GameManager.Instance != null)
                _bestScore = GameManager.Instance.BestScore;
        }

        public void OnScoreChanged(int score) => _score = score;

        public void OnMovesChanged(int moves) => _moves = moves;

        public void OnGameStateChanged(GameState state) => _state = state;

        public void OnRestartButtonPressed()
        {
            GameManager.Instance.RestartLevel();
        }

        private void EnsureStyles()
        {
            if (_labelStyle != null) return;

            _labelStyle = new GUIStyle { fontSize = 28, normal = { textColor = Color.white }, fontStyle = FontStyle.Bold };
            _titleStyle = new GUIStyle { fontSize = 48, normal = { textColor = Color.white }, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter };
            _buttonStyle = new GUIStyle(GUI.skin.button) { fontSize = 24 };
        }

        private void OnGUI()
        {
            EnsureStyles();

            GUI.Label(new Rect(20, 20, 300, 40), $"Puan: {_score}", _labelStyle);
            GUI.Label(new Rect(Screen.width / 2f - 150, 20, 300, 40), $"En İyi Skor: {_bestScore}", _labelStyle);
            GUI.Label(new Rect(Screen.width - 240, 20, 220, 40), $"Hamle: {_moves}", _labelStyle);

            if (_state == GameState.Playing) return;

            GUI.Box(new Rect(0, 0, Screen.width, Screen.height), GUIContent.none);

            string title = _state == GameState.Won ? "Kazandın!" : "Hamlen Kalmadı";
            GUI.Label(new Rect(Screen.width / 2f - 200, Screen.height / 2f - 100, 400, 80), title, _titleStyle);

            if (GUI.Button(new Rect(Screen.width / 2f - 100, Screen.height / 2f, 200, 50), "Yeniden Başla", _buttonStyle))
                OnRestartButtonPressed();
        }
    }
}
