using FoxAndChiks.Creatures;
using FoxAndChiks.Fsm.States;

namespace FoxAndChiks.Fsm
{
    public abstract class FsmCreatureState : FsmState
    {
        protected Creature creature;
        public FsmCreatureState(FsmController fsm) : base(fsm)
        {
            if (fsm.ControlledObject is Creature)
                creature = fsm.ControlledObject as Creature;
        }
    }
}
