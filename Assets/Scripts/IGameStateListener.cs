namespace FoxAndChiks.Game
{ 
    public interface IGameStateListener
    {
        public void OnGameStateChanged(GameState state);
    }
}