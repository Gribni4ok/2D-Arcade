using FoxAndChiks.Constants;
using UnityEngine;

namespace FoxAndChiks.Fsm.States
{
    public class FsmStatePlayerWalk : FsmStatePlayerMovement
    {
        public FsmStatePlayerWalk(FsmController fsm) : base(fsm) { }
        public override void Enter()
        {
            base.Enter();
            creature.SetAnimatorState("Walk");
        }
        public override void Update()
        {
            base.Update();
            if (Input.GetKey(ConstPlayerKeyCodes.RUN_KEY) && !creature.FlagsHandler.IsCrouching)
            {
                fsm.SetState<FsmStatePlayerRun>();
                return;
            }
        }
    }
}
