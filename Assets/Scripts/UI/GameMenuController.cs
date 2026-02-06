using FoxAndChiks.Constants;
using FoxAndChiks.DataManagament;
using FoxAndChiks.Game;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace FoxAndChiks.UI.Menu
{
    public class GameMenuController : MonoBehaviour, IGameStateListener
    {
        [SerializeField]
        private GameObject menuMasterCanvas, gameCanvas, endGameCanvas, settingsCanvas;
        [SerializeField]
        private bool isToggleAllowed = true;
        private void Start()
        {
            GameStateManager.Instance.GameStateChanged += OnGameStateChanged;
            menuMasterCanvas.SetActive(false);
            gameCanvas.SetActive(true);
            endGameCanvas.SetActive(false);
        }
        private void OnDestroy()
        {
            GameStateManager.Instance.GameStateChanged -= OnGameStateChanged;
        }
        private void Update()
        {
            if (!isToggleAllowed) return;
            if (Input.GetKeyDown(ConstPlayerKeyCodes.MENU_KEY))
            {
                ToggleMenuCanvasMaster();
            }
        }
        public void ToggleMenuCanvasMaster()
        {
            GameStateManager.Instance.SetGameState(menuMasterCanvas.activeSelf ? GameState.Play : GameState.Pause);
            menuMasterCanvas.SetActive(!menuMasterCanvas.activeSelf);
        }
        public void ReturnToMainMenu()
        {
            SceneLoader.Instance.LoadScene(0);
        }
        public void Restart()
        {
            SceneLoader.Instance.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
        public void OnGameStateChanged(GameState state)
        {
            switch (state)
            {
                case GameState.End:
                    isToggleAllowed = false;
                    StartCoroutine(OpenGameEndMenu());
                    break;
                case GameState.Start:
                    isToggleAllowed = true;
                    break;
                default: break;
            }
        }
        IEnumerator OpenGameEndMenu()
        {
            yield return new WaitForSeconds(1.5f);
            settingsCanvas.SetActive(false);
            menuMasterCanvas.SetActive(true);
            gameCanvas.SetActive(false);
            endGameCanvas.SetActive(true);
        }
    }
}
