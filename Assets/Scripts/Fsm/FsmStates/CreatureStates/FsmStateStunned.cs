using FoxAndChiks.Creatures.Stats;
using UnityEngine;

namespace FoxAndChiks.Fsm.States
{
    public class FsmStateStunned : FsmCreatureState
    {
        private float stunTimer;
        public FsmStateStunned(FsmController fsm) : base(fsm)
        {

        }

        public override void Enter()
        {
            creature.SetAnimatorState("Idle");
            if (creature.GetStat(CreatureStatType.TimeBtwAttacks, out var attackSpeedValue))
                stunTimer = attackSpeedValue;
            else
                CustomDebugger.LogError("Отсутствует характеристика " + CreatureStatType.TimeBtwAttacks);
        }
        public override void Update()
        {
            if (stunTimer > 0)
            {
                stunTimer -= Time.deltaTime;
                return;
            }
            fsm.SetState<FsmStateWander>();
        }
        public override void Exit()
        {
            creature.MovementController.StopMovement();
        }
    }
}
