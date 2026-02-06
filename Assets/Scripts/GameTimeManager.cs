using UnityEngine;

namespace FoxAndChiks.Game
{
    public class GameTimeManager : MonoBehaviour, IGameStateListener
    {
        private const float BASE_TIME = 1f;
        private float curTime = 1f;
        public static GameTimeManager Instance { get; private set; }
        private void Awake()
        {
            if (Instance == null)
                Instance = this;
            else
                Destroy(gameObject);
        }
        private void Start()
        {
            GameStateManager.Instance.GameStateChanged += OnGameStateChanged;
        }
        private void OnDestroy()
        {
            GameStateManager.Instance.GameStateChanged -= OnGameStateChanged;
        }
        public void OnGameStateChanged(GameState state)
        {
            switch (state)
            {
                case GameState.Pause:
                    StopGameTime();
                    break;
                case GameState.Play:
                    ResumeGameTime();
                    break;
                default: break;
            }
        }
        public void StopGameTime()
        {
            Time.timeScale = 0;
        }
        public void ResumeGameTime()
        {
            Time.timeScale = curTime;
        }
        public void ResetGameTimeSpeed()
        {
            curTime = BASE_TIME;
            Time.timeScale = BASE_TIME;
        }
        public void SetGameTimeSpeed(float time)
        {
            curTime = time;
            Time.timeScale = time;
        }
    }
}
