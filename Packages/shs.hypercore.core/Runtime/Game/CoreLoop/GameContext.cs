namespace SHS.HyperCore.Session.Game
{
    public abstract class GameContext
    {
        public abstract void ResetForNewGame();
    }
    
    public class DummyGameContext:GameContext
    {
        public int score = 0;
        public bool hasWon = false;
        public override void ResetForNewGame()
        {
            score = 0;
            hasWon = false;
        }
    }
}