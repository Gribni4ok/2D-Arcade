using FoxAndChiks.Creatures.Stats;
using UnityEngine;

namespace FoxAndChiks.Fsm.States
{
    public abstract class FsmStatePlayerMovement : FsmStatePlayer
    {
        protected Vector2 direction;
        public FsmStatePlayerMovement(FsmController fsm) : base(fsm) { }
        public override void Update()
        {
            base.Update();
            direction = ReadInput();
            if (direction.sqrMagnitude == 0f)
            {
                fsm.SetState<FsmStatePlayerIdle>();
                return;
            }
            if (creature.GetStat(CreatureStatType.Speed, out var speedValue))
                creature.MovementController.SetRigidbodyVelocity(direction * speedValue);
            else
                CustomDebugger.LogError("Отсутствует характеристика " + CreatureStatType.Speed);
        }
    }
}
