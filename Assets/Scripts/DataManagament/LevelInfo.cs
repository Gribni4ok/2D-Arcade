using UnityEngine;

[CreateAssetMenu(menuName = "Levels/Info")]
public class LevelInfo : ScriptableObject
{
    [SerializeField]
    private string levelName;
    [SerializeField]
    private string levelDescription;
    [SerializeField]
    private int levelId;
    [SerializeField]
    private Sprite image;
    [SerializeField]
    private GameObject levelPrefab;
    public string LevelName { get => levelName; }
    public string LevelDescription { get => levelDescription; }
    public int LevelId { get => levelId; }
    public Sprite Image { get => image;  }
    public GameObject LevelPrefab { get => levelPrefab; }
}
