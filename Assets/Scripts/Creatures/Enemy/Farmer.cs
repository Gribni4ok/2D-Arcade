using FoxAndChiks.Fsm.States;

namespace FoxAndChiks.Creatures
{
    public class Farmer : RangeEnemy, IFsmState<FsmStateWander>, IFsmState<FsmStateChase>,
    IFsmState<FsmStateAttackShoot>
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
            //Если атакует вблизи и кулдаун на повторную атаку отсутствует, переход в MeleeAttack
            if (FlagsHandler.IsAttackingRange && state.IsAttackAttemptTimerOver())
            {
                if (!Raycaster.RaycastToPoint(transform.position, state.Target.position, 7))
                {
                    fsm.SetState<FsmStateAttackShoot>();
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