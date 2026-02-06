using UnityEngine;

namespace FoxAndChiks.DataManagament
{
    public class DataSaveLoadManager : MonoBehaviour
    {
        public static DataSaveLoadManager Instance { get; private set; }
        private GameData gameData;
        private FileDataHandler fileDataHandler;
        [SerializeField]
        private string fileName = "LevelData.json";
        private void Awake()
        {
            if (Instance == null)
                Instance = this;
            else
                Destroy(gameObject);
            DontDestroyOnLoad(gameObject);
            CustomDebugger.Log(Application.persistentDataPath);
            fileDataHandler = new FileDataHandler(Application.persistentDataPath, fileName);
            LoadData();
        }
        public ref GameData GetGameDataRef()
        {
            return ref gameData;
        }
        public GameData GetGameData()
        {
            return gameData;
        }
        private void NewData()
        {
            gameData = new GameData();
        }
        private void LoadData()
        {
            gameData = fileDataHandler.Load();
            if (gameData == null)
            {
                NewData();
                return;
            }
        }
        private void SaveData()
        {
            fileDataHandler.Save(gameData);
        }
        private void OnApplicationQuit()
        {
            SaveData();
        }
    }
}
