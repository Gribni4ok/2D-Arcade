using FoxAndChiks.DataManagament;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace FoxAndChiks.UI.Menu
{
    public class GameEndUI : MonoBehaviour
    {
        [SerializeField]
        private Button restartButton;
        [SerializeField]
        private Button mainSceneButton;

        private void Start()
        {
            restartButton.onClick.AddListener(() => SceneLoader.Instance.LoadScene(SceneManager.GetActiveScene().buildIndex));
            mainSceneButton.onClick.AddListener(() => SceneLoader.Instance.LoadScene(0));
        }
    }
}
