using System.Collections.Generic;

namespace FoxAndChiks.DataManagament
{
    public class GameData
    {
        public Dictionary<int, LevelLoadSaveData> LevelScores { get; private set; } = new(); // LevelId, score
    }
}