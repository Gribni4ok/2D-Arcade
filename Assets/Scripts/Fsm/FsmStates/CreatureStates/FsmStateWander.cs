using FoxAndChiks.Creatures.Stats;
using UnityEngine;

namespace FoxAndChiks.Fsm.States
{
    public class FsmStateWander : FsmCreatureState
    {
        public Vector2 TargetPos { get; private set; }
        private float distanceTolerance = 0.65f;
        public FsmStateWander(FsmController fsm) : base(fsm) { }
        public override void Enter()
        {
            creature.MovementController.AllowAgentMovement();
            if (creature.GetStat(CreatureStatType.Speed, out var speedValue))
            {
                creature.MovementController.SetAgentSpeed(speedValue);
            }
            else
                CustomDebugger.LogError("Отсутствует характеристика " + CreatureStatType.Speed);
            TargetPos = GetRandomPoint();
            MoveTo(TargetPos);
            creature.SetAnimatorState("Walk");
        }
        public override void Exit()
        {
            creature.MovementController.StopAgentMovement();
        }
        public override void Update()
        {
            if (Vector2.Distance(TargetPos, creature.transform.position) <= distanceTolerance)
            {
                TargetPos = GetRandomPoint();
                MoveTo(TargetPos);
            }
        }
        protected void MoveTo(Vector2 pos)
        {
            TargetPos = creature.MovementController.SetAgentDestination(pos);
        }
        private Vector2 GetRandomPoint()
        {
            Vector2 guardPoint = creature.MovementController.GetRandomZonePosition();

            if (guardPoint == null)
                if (creature.GetStat(CreatureStatType.WanderRange, out var rangeValue))
                    guardPoint = (Vector2)creature.transform.position + Random.insideUnitCircle * rangeValue;
                else
                    CustomDebugger.LogError("Отсутствует характеристика " + CreatureStatType.WanderRange);
            return guardPoint;
        }
    }
}