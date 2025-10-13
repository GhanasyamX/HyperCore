namespace SHS.HyperCore.Session.Game
{
    public abstract class GameContext
    {
        public int score = 0;
        public abstract void ResetForNewGame();
    }
    
    public class DummyGameContext:GameContext
    {
        public bool hasWon = false;
        public bool isNewHighScore = false;
        public override void ResetForNewGame()
        {
            score = 0;
            hasWon = false;
            isNewHighScore = false;
        }
    }
}
