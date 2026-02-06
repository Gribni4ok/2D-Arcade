namespace FoxAndChiks.Fsm.States
{
    public class FsmStatePlayerDisabled : FsmStatePlayer
    {
        public FsmStatePlayerDisabled(FsmController fsm) : base(fsm) { }
        public override void Enter()
        {
            creature.MovementController.StopMovement();
        }
    }
}
