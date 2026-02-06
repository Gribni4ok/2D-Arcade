using UnityEngine;
using UnityEngine.Events;

namespace FoxAndChiks.Game
{
    public class GameStateManager : MonoBehaviour
    {
        public static GameStateManager Instance { get; private set; }
        public GameState CurrentGameState { get; private set; }

        public event UnityAction<GameState> GameStateChanged;

        private void Awake()
        {
            if (Instance == null)
                Instance = this;
            else
                Destroy(gameObject);
            CurrentGameState = GameState.End;
        }
        public void SetGameState(GameState newGameState)
        {
            if (newGameState == CurrentGameState)
                return;
            CurrentGameState = newGameState;
            GameStateChanged?.Invoke(newGameState);
        }
    }
    public enum GameState
    {
        Init,
        Start,
        Play,
        Pause,
        End
    }
}
