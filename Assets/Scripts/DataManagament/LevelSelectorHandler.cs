using FoxAndChiks.DataManagament;
using System.Collections.Generic;
using UnityEngine;

public class LevelSelectorHandler : MonoBehaviour
{
    private GameData gameData;
    [SerializeField]
    private List<LevelInfo> levelsInfo;
    [SerializeField]
    private PlayingLevelData playingLevelData;
    private int curId = 0;
    private void Start()
    {
        gameData = DataSaveLoadManager.Instance.GetGameData();
    }
    public List<LevelInfo> GetLevelsInfo()
    {
        return levelsInfo;
    }
    public LevelLoadSaveData GetLevelData(int id)
    {
        if(gameData != null && gameData.LevelScores.ContainsKey(id)) 
            return gameData.LevelScores[id];
        else 
            return null;
    }
    public LevelInfo GetLevelInfo(int id)
    {
        curId = id;
        foreach (LevelInfo level in levelsInfo)
            if(level.LevelId == id) 
                return level;
        return null;
    }
    public void StartLevel()
    {
        foreach (LevelInfo level in levelsInfo)
            if (level.LevelId == curId) 
                playingLevelData.LevelInfo = level;
        SceneLoader.Instance.LoadScene(1);
    }
}
