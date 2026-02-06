using System.Collections.Generic;
using UnityEngine;

namespace FoxAndChiks.UI.Menu
{
    public class LevelSelectorUI : MonoBehaviour
    {
        [SerializeField]
        private GameObject levelSelectorButtonsHandler;
        [SerializeField]
        private LevelDetailUI levelDetail;

        [SerializeField]
        private GameObject levelPreviewPrefab;
        private LevelSelectorHandler levelSelectorHandler;
        private void Start()
        {
            levelSelectorHandler = GetComponent<LevelSelectorHandler>();
            GenerateButtons(levelSelectorHandler.GetLevelsInfo());
        }
        public void GenerateButtons(List<LevelInfo> levelsInfo)
        {
            foreach (var info in levelsInfo)
            {
                GameObject levelButton = Instantiate(levelPreviewPrefab, levelSelectorButtonsHandler.transform);
                LevelPreviewUI preview = levelButton.GetComponent<LevelPreviewUI>();
                preview.SetData(info.LevelName, info.Image);
                preview.DetailButton.onClick.AddListener(() => ShowLevelDetail(info.LevelId));
            }
        }
        private void ShowLevelDetail(int id)
        {
            gameObject.SetActive(false);
            levelDetail.gameObject.SetActive(true);
            levelDetail.SetLoadedDetailData(levelSelectorHandler.GetLevelData(id));
            levelDetail.SetStaticDetailData(levelSelectorHandler.GetLevelInfo(id));
        }
    }
}
