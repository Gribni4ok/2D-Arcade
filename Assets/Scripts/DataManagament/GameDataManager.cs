using FoxAndChiks.Game;
using System;
using TMPro;
using UnityEngine;

namespace FoxAndChiks.DataManagament
{
    public class GameDataManager : MonoBehaviour, IGameStateListener
    {
        public static GameDataManager Instance { get; private set; }
        [SerializeField]
        private PlayingLevelData levelData;
        [SerializeField]
        private TextMeshProUGUI finalScoreText;
        private int score = 0;
        private float startTime;
        private float sumTime;

        private void Awake()
        {
            if (Instance == null)
                Instance = this;
            else
                Destroy(gameObject);
            if (levelData == null || levelData.LevelInfo == null)
            {
                CustomDebugger.LogError("Не найден префаб уровня", gameObject);
                SceneLoader.Instance.LoadScene(0);
            }
        }
        private void Start()
        {
            GameStateManager.Instance.GameStateChanged += OnGameStateChanged;
        }
        private void OnDestroy()
        {
            GameStateManager.Instance.GameStateChanged -= OnGameStateChanged;
        }
        public void AddScore(int score)
        {
            if (score <= 0) return;
            this.score += score;
        }
        public void OnGameStateChanged(GameState state)
        {
            switch (state)
            {
                case GameState.Start:
                    GameStart();
                    break;
                case GameState.End:
                    GameEnd();
                    break;
                default:
                    break;
            }
        }
        private void GameStart()
        {
            startTime = Time.time;
        }
        private void GameEnd()
        {
            sumTime = Time.time - startTime;
            finalScoreText.text = Convert.ToString(score);
            Save(ref DataSaveLoadManager.Instance.GetGameDataRef());
        }
        public void Save(ref GameData gameData)
        {
            if (gameData.LevelScores.ContainsKey(levelData.LevelInfo.LevelId))
            {
                LevelLoadSaveData data = gameData.LevelScores[levelData.LevelInfo.LevelId];
                if (data.BestScore < score)
                {
                    data.BestScore = score;
                    data.Time = (int)sumTime;
                }
                else if (data.BestScore == score && data.Time < sumTime)
                {
                    data.Time = (int)sumTime;
                }
                data.SumScore += score;
            }
            else
            {
                LevelLoadSaveData data = new LevelLoadSaveData();
                data.BestScore = score;
                data.Time = (int)sumTime;
                data.SumScore = score;
                data.LevelId = levelData.LevelInfo.LevelId;
                gameData.LevelScores.Add(data.LevelId, data);
            }
        }
    }
}