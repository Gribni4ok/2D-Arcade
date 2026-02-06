using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace FoxAndChiks.UI.Menu
{
    public class LevelPreviewUI : MonoBehaviour
    {
        [SerializeField]
        private TextMeshProUGUI levelName;
        [SerializeField]
        private Image buttonImage;
        [SerializeField]
        private Button detailButton;

        public Button DetailButton { get => detailButton; }
        public void SetData(string name, Sprite image)
        {
            levelName.text = name;
            buttonImage.sprite = image;
            //detailButton.onClick.AddListener(() => { });
        }
    }
}