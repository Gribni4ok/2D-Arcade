using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace FoxAndChiks.UI.Menu
{
    public class LevelDetailUI : MonoBehaviour
    {
        [SerializeField]
        private TextMeshProUGUI levelName, levelTime, levelBestScore, levelSumScore, levelDescription;
        [SerializeField]
        private Image image;
        // Вывод неизменяемой информации
        public void SetStaticDetailData(LevelInfo info)
        {
            levelDescription.text = info.LevelDescription;
            levelName.text = info.LevelName;
            image.sprite = info.Image;

        }
        // Вывод информации из файла
        public void SetLoadedDetailData(LevelLoadSaveData data)
        {
            if (data == null)
            {
                levelTime.text = "0";
                levelBestScore.text = "0";
                levelSumScore.text = "0";
                return;
            }
            int minutes = data.Time / 60;
            int seconds = data.Time % 60;

            levelTime.text = Convert.ToString(minutes) + ":" + Convert.ToString(seconds);
            levelBestScore.text = Convert.ToString(data.BestScore);
            levelSumScore.text = Convert.ToString(data.SumScore);
        }
    }
}