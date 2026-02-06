using FoxAndChiks.Creatures;
using FoxAndChiks.Creatures.Stats;
using FoxAndChiks.SoundFX;
using UnityEngine;

namespace FoxAndChiks.Fsm.States
{
    public class FsmStateAttackDash : FsmCreatureState
    {
        private float prepareAttackTimer;
        private Transform target;
        public FsmStateAttackDash(FsmController fsm) : base(fsm)
        {
            target = Player.PlayerTransform;
        }

        public override void Enter()
        {
            creature.MovementController.SetTransformToLookAt(target);
            if (creature.GetStat(CreatureStatType.TimeBtwAttacks, out var attackSpeedValue))
                prepareAttackTimer = attackSpeedValue;
            else
                CustomDebugger.LogError("Отсутствует характеристика " + CreatureStatType.TimeBtwAttacks);
            creature.MovementController.StopAgentMovement();
            creature.PlaySound(SoundType.DetectTarget);
            creature.SetAnimatorState("Idle");
        }
        public override void Update()
        {

            if (prepareAttackTimer <= 0)
            {
                Dash(target.position);
                fsm.SetState<FsmStateStunned>();
                return;
            }
            else
                prepareAttackTimer -= Time.deltaTime;
        }
        public override void Exit()
        {
            creature.MovementController.SetTransformToLookAt(null);
        }
        public void Dash(Vector2 position)
        {
            position += Random.insideUnitCircle;
            if (creature.GetStat(CreatureStatType.AttackStrength, out var attackStrengthValue))
                creature.MovementController.AddRigidbodyForce((position - (Vector2)creature.transform.position).normalized * attackStrengthValue, ForceMode2D.Impulse);
            else
                CustomDebugger.LogError("Отсутствует характеристика" + CreatureStatType.AttackStrength);
        }
    }
}