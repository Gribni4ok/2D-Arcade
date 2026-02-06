using FoxAndChiks.Fsm.States;

namespace FoxAndChiks.Creatures
{
    public class Bunny : Prey, IFsmState<FsmStateWander>, IFsmState<FsmStateEscape>
    {
        protected override void FsmInit()
        {
            fsm.SetState<FsmStateWander>();
        }
        public void UpdateFsmState(FsmStateWander state)
        {
            if (FlagsHandler.IsPlayerVisible)
            {
                fsm.SetState<FsmStateEscape>();
                return;
            }
            IFsmState<FsmStateWander> creature = this;
            creature.DefaultUpdateFsmState(state);
        }
        public void ExitFsmState(FsmStateWander state)
        {
            IFsmState<FsmStateWander> creature = this;
            creature.DefaultExitFsmState(state);
        }
    }
}
