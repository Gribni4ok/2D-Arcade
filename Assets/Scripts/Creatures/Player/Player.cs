using FoxAndChiks.Fsm.States;
using FoxAndChiks.Game;
using System.Collections;
using UnityEngine;

namespace FoxAndChiks.Creatures
{
    public class Player : Creature, IFsmState<FsmStatePlayerIdle>, IFsmState<FsmStatePlayerWalk>,
    IFsmState<FsmStatePlayerRun>, IFsmState<FsmStatePlayerDisabled>, IGameStateListener
    {
        public static Transform PlayerTransform { get; private set; }

        [SerializeField]
        private CollectedObjectsController collectedPreyController;
        public CollectedObjectsController CollectedPreyController { get => collectedPreyController; }
        protected override void Awake()
        {
            PlayerTransform = transform;
            base.Awake();
            collectedPreyController = GetComponent<CollectedObjectsController>();
            if (TryGetComponent<HealthController>(out var healthController))
            {
                healthController.ObjectDied += OnPlayerDeath;
                healthController.HealthChanged += CheckHealthChange;
            }
        }

        protected override void Start()
        {
            base.Start();
            GameStateManager.Instance.GameStateChanged += OnGameStateChanged;
        }
        protected override void FsmInit()
        {
            fsm.SetState<FsmStatePlayerDisabled>();
        }
        private void OnPlayerDeath()
        {
            SetAnimatorState("Dead");
            collectedPreyController.Lose(99);
            GameStateManager.Instance.SetGameState(GameState.End);
        }
        private void CheckHealthChange(int diff)
        {
            if (diff >= 0)
                return;
            VisualEffectController.FlickSprite(2f);
            collectedPreyController.Lose(Mathf.Abs(diff));
        }
        private void OnDestroy()
        {
            if (TryGetComponent<HealthController>(out var healthController))
            {
                healthController.ObjectDied -= OnPlayerDeath;
                healthController.HealthChanged -= CheckHealthChange;
            }
            GameStateManager.Instance.GameStateChanged -= OnGameStateChanged;
        }
        public void OnGameStateChanged(GameState state)
        {
            switch (state)
            {
                case GameState.Init:
                    VisualEffectController.SetTransparency(0f);
                    break;
                case GameState.Start:
                    StartCoroutine(MakePlayerAppear());
                    break;
                case GameState.End:
                    ToggleColliders(false);
                    fsm.SetState<FsmStatePlayerDisabled>();
                    break;
                default:
                    break;
            }
        }
        private void ToggleColliders(bool isActive)
        {
            for (int i = 0; i < transform.childCount; i++)
                if (transform.GetChild(i).gameObject.TryGetComponent<Collider2D>(out var collider))
                    collider.enabled = isActive;
        }

        IEnumerator MakePlayerAppear()
        {
            VisualEffectController.SetTransparency(1f);
            SetAnimatorState("Appear");
            yield return new WaitForSeconds(2f);
            fsm.SetState<FsmStatePlayerIdle>();
            ToggleColliders(true);
        }
    }
}