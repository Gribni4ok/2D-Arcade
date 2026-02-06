using UnityEngine;

namespace FoxAndChiks.DataManagament
{
    public class LevelPrefabLoader : MonoBehaviour
    {
        [SerializeField]
        private PlayingLevelData levelData;
        [SerializeField]
        private GameObject parent;
        private void Awake()
        {
            Instantiate(levelData.LevelInfo.LevelPrefab, parent.transform);
        }
    }
}
