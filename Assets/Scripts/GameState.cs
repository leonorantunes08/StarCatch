namespace LanternHollow
{
    // Plain C# game-state tracker (not a MonoBehaviour). Owns Game Over state,
    // the best score across runs, and restarting a run by resetting the player,
    // star spawner, and meteor spawner.
    public class GameState
    {
        public bool IsGameOver { get; private set; }
        public int BestScore { get; private set; }

        // Mark the run as over and update BestScore if this run beat it.
        public void EndRun(int score)
        {
            IsGameOver = true;
            if (score > BestScore)
            {
                BestScore = score;
            }
        }

        // Reset everything for a new run: Game Over flag, player position,
        // star spawner (stars + timer + score), and meteor spawner (meteors + timer + lives).
        public void Restart(Player player, StarSpawner stars, MeteorSpawner meteors)
        {
            IsGameOver = false;
            player.Reset();
            stars.Reset();
            meteors.Reset();
        }
    }
}
