namespace FoxAndChiks.Fsm.States
{
    public interface IFsmState<T> where T : FsmState
    {
        public void DefaultStartFsmState(T state) => state.Enter();
        public void DefaultUpdateFsmState(T state) => state.Update();
        public void DefaultExitFsmState(T state) => state.Exit();
        public void StartFsmState(T state) => state.Enter();
        public void UpdateFsmState(T state) => state.Update();
        public void ExitFsmState(T state) => state.Exit();
    }
}