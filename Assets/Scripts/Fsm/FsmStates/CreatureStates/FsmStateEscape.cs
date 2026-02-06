using FoxAndChiks.Creatures;
using FoxAndChiks.Creatures.Stats;
using FoxAndChiks.SoundFX;
using UnityEngine;

namespace FoxAndChiks.Fsm.States
{
    public class FsmStateEscape : FsmCreatureState
    {
        private float changeDirectionTimer = 0f;
        private readonly float changeDirectionTime = 1f;
        private Vector2 moveDirection;
        private Transform chaserTransform;
        public FsmStateEscape(FsmController fsm) : base(fsm)
        {
            chaserTransform = Player.PlayerTransform;
        }

        public override void Enter()
        {
            changeDirectionTimer = changeDirectionTime;
            moveDirection = (creature.transform.position - chaserTransform.position).normalized;
            creature.ApplyRunModificator();
            creature.SetAnimatorState("Run");
            creature.PlaySound(SoundType.DetectTarget);
        }
        public override void Exit()
        {
            creature.RemoveRunModificator();
            creature.MovementController.StopMovement();
        }
        public override void Update()
        {
            if (!creature.FlagsHandler.IsPlayerVisible)
            {
                changeDirectionTimer -= Time.deltaTime;
                if (changeDirectionTimer <= 0)
                {
                    fsm.SetState<FsmStateWander>();
                    return;
                }
            }
            Move();
        }
        private void Move()
        {
            if (changeDirectionTimer <= 0)
            {
                moveDirection = (creature.transform.position - chaserTransform.position).normalized;
                changeDirectionTimer = Random.Range(changeDirectionTime / 2f, changeDirectionTime);
            }
            else
                changeDirectionTimer -= Time.deltaTime;
            if (creature.GetStat(CreatureStatType.Speed, out var speedValue))
                creature.MovementController.SetRigidbodyVelocity(moveDirection * speedValue);
            else
                CustomDebugger.LogError("Отсутствует характеристика" + CreatureStatType.Speed);
        }
    }
}