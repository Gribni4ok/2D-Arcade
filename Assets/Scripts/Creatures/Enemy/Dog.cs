using FoxAndChiks.Fsm.States;

namespace FoxAndChiks.Creatures
{
    public class Dog : Enemy, IFsmState<FsmStateWander>, IFsmState<FsmStateChase>,
    IFsmState<FsmStateAttackDash>, IFsmState<FsmStateStunned>
    {
        protected override void FsmInit()
        {
            fsm.SetState<FsmStateWander>();
        }
        public void UpdateFsmState(FsmStateWander state)
        {
            if (FlagsHandler.IsPlayerVisible)
            {
                fsm.SetState<FsmStateChase>();
                return;
            }
            IFsmState<FsmStateWander> creature = this;
            creature.DefaultUpdateFsmState(state);
        }
        public void UpdateFsmState(FsmStateChase state)
        {
            // Если атакует вблизи и кулдаун на повторную атаку отсутствует, переход в MeleeAttack
            if (FlagsHandler.IsAttackingMelee && state.IsAttackAttemptTimerOver())
            {
                if (!Raycaster.RaycastToPoint(transform.position, state.Target.position, 7))
                {
                    fsm.SetState<FsmStateAttackDash>();
                    return;
                }
                else
                    state.ResetAttackAttemptTimer();
            }
            IFsmState<FsmStateChase> creature = this;
            creature.DefaultUpdateFsmState(state);
        }
    }
}
