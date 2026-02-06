using UnityEngine;

namespace FoxAndChiks.Fsm.States
{
    public class FsmStatePlayerIdle : FsmStatePlayer
    {
        public FsmStatePlayerIdle(FsmController fsm) : base(fsm) { }
        public override void Enter()
        {
            base.Enter();
            creature.SetAnimatorState("Idle");
            creature.MovementController.StopMovement();
        }
        public override void Update()
        {
            base.Update();
            if (ReadInput() != Vector2.zero)
                fsm.SetState<FsmStatePlayerWalk>();
        }
    }
}
