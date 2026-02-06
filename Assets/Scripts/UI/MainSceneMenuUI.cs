using UnityEngine;
using UnityEngine.UI;

namespace FoxAndChiks.UI.Menu
{
    public class MainSceneMenuUI : MonoBehaviour
    {
        [SerializeField]
        private Button closeGameButton;

        private void Awake()
        {
            closeGameButton.onClick.AddListener(() => Application.Quit());
        }
    }
}