using Cinemachine;
using FoxAndChiks.Creatures;
using FoxAndChiks.Game;
using System.Collections;
using UnityEngine;

namespace FoxAndChiks.Camera
{
        public class CameraController : MonoBehaviour, IGameStateListener
    {
        [SerializeField]
        private float startingSize = 30f, endingSize = 3f;
        [SerializeField]
        private float transitionTime = 3f;
        private CinemachineVirtualCamera cinemachineCamera;
        private void Start()
        {
            cinemachineCamera = GetComponent<CinemachineVirtualCamera>();
            cinemachineCamera.m_Lens.OrthographicSize = startingSize;
            GameStateManager.Instance.GameStateChanged += OnGameStateChanged;
        }
        private void OnDestroy()
        {
            GameStateManager.Instance.GameStateChanged -= OnGameStateChanged;
        }
        public void OnGameStateChanged(GameState state)
        {
            switch (state)
            {
                case GameState.Init:
                    cinemachineCamera.Follow = Player.PlayerTransform;
                    StartCoroutine(ZoomToPlayer());
                    break;
                default: break;
            }
        }
        // Изменение зума камеры от startingSize до endingSize в течение transitionTime
        IEnumerator ZoomToPlayer()
        {
            float timer = transitionTime;
            while (timer > 0)
            {
                timer -= Time.deltaTime;
                cinemachineCamera.m_Lens.OrthographicSize = endingSize + (startingSize - endingSize) * (timer / transitionTime);
                yield return new WaitForEndOfFrame();
            }
            GameStateManager.Instance.SetGameState(GameState.Start);
        }
    }
}