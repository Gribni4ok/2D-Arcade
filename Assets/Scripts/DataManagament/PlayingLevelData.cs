using UnityEngine;

[CreateAssetMenu(menuName = "Levels/Data")]
public class PlayingLevelData : ScriptableObject
{
    public LevelInfo LevelInfo { get; set; }

}
