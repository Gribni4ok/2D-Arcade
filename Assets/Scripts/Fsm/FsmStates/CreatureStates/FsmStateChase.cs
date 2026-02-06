using FoxAndChiks.Creatures;
using FoxAndChiks.SoundFX;
using UnityEngine;

namespace FoxAndChiks.Fsm.States
{
    public class FsmStateChase : FsmCreatureState
    {
        private readonly float attackAttemptTime = 1f;
        private float attackAttemptTimer = 0;
        public Transform Target { get; private set; }
        private Vector2 lastTargetPosition;
        private float distanceTolerance = 0.65f;
        public FsmStateChase(FsmController fsm) : base(fsm)
        {
            Target = Player.PlayerTransform;
        }

        public override void Enter()
        {
            lastTargetPosition = Target.position;
            creature.MovementController.SetAgentDestination(lastTargetPosition);
            attackAttemptTimer = 0;
            creature.MovementController.AllowAgentMovement();
            creature.ApplyRunModificator();
            creature.SetAnimatorState("Run");
            creature.PlaySound(SoundType.DetectTarget);
        }
        public override void Exit()
        {
            creature.RemoveRunModificator();
            creature.MovementController.StopAgentMovement();

        }
        public override void Update()
        {
            if (!creature.FlagsHandler.IsPlayerVisible)
            {
                if (Vector2.Distance(creature.transform.position, lastTargetPosition) < distanceTolerance)
                {
                    fsm.SetState<FsmStateWander>();
                }
                return;
            }
            else
            {
                lastTargetPosition = Target.position;
                creature.MovementController.SetAgentDestination(lastTargetPosition);
            }
            if (attackAttemptTimer > 0)
                attackAttemptTimer -= Time.deltaTime;
        }
        public bool IsAttackAttemptTimerOver()
        {
            return attackAttemptTimer <= 0;
        }
        public void ResetAttackAttemptTimer()
        {
            attackAttemptTimer = attackAttemptTime;
        }
    }
}