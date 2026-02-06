using FoxAndChiks.Constants;
using UnityEngine;

namespace FoxAndChiks.Fsm.States
{
    public class FsmStatePlayerRun : FsmStatePlayerMovement
    {
        public FsmStatePlayerRun(FsmController fsm) : base(fsm) { }
        public override void Enter()
        {
            base.Enter();
            creature.SetAnimatorState("Run");
            creature.ApplyRunModificator();
        }
        public override void Update()
        {
            base.Update();
            if (Input.GetKeyUp(ConstPlayerKeyCodes.RUN_KEY) || creature.FlagsHandler.IsCrouching)
            {
                fsm.SetState<FsmStatePlayerWalk>();
                return;
            }
        }
        public override void Exit()
        {
            base.Exit();
            creature.RemoveRunModificator();
        }
    }
}
