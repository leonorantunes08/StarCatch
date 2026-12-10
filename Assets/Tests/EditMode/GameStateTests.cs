using LanternHollow;
using NUnit.Framework;
using UnityEngine;

namespace LanternHollow.Tests
{
    public class GameStateTests
    {
        const float Dt = 1f / 60f;

        [Test]
        public void EndRun_WhenLivesZero_SetsGameOverAndBestScore()
        {
            var stars = new StarSpawner();
            var meteors = new MeteorSpawner();

            // Force lives to zero so a run can end.
            meteors.SpawnAt(0f, 0f);
            meteors.CheckHits(Vector2.zero);
            meteors.SpawnAt(0f, 0f);
            meteors.CheckHits(Vector2.zero);
            meteors.SpawnAt(0f, 0f);
            meteors.CheckHits(Vector2.zero);
            Assert.That(meteors.Lives, Is.EqualTo(0));

            var gameState = new GameState();
            Assert.That(gameState.IsGameOver, Is.False);
            Assert.That(gameState.BestScore, Is.EqualTo(0));

            // Earn Score = 30 (3 stars × 10 points).
            stars.SpawnAt(0f, 0f);
            stars.SpawnAt(0f, 0f);
            stars.SpawnAt(0f, 0f);
            stars.CheckCatches(Vector2.zero);
            Assert.That(stars.Score, Is.EqualTo(30));

            // First run ends with Score = 30.
            gameState.EndRun(stars.Score);
            Assert.That(gameState.IsGameOver, Is.True);
            Assert.That(gameState.BestScore, Is.EqualTo(30));

            // A second run ends with Score = 10: BestScore must stay 30.
            gameState.EndRun(10);
            Assert.That(gameState.IsGameOver, Is.True);
            Assert.That(gameState.BestScore, Is.EqualTo(30));
        }

        [Test]
        public void Restart_ResetsPlayerScoreLivesAndClearsActiveItems()
        {
            var player = new Player(5f, Tuning.FloorY);
            var stars = new StarSpawner();
            var meteors = new MeteorSpawner();

            // Earn Score = 30 and put meteors on screen, then zero lives.
            stars.SpawnAt(0f, 0f);
            stars.SpawnAt(0f, 0f);
            stars.SpawnAt(0f, 0f);
            stars.CheckCatches(Vector2.zero);
            Assert.That(stars.Score, Is.EqualTo(30));

            stars.SpawnAt(0f, 2f);
            stars.SpawnAt(3f, 4f);
            meteors.SpawnAt(0f, 0f);
            meteors.CheckHits(Vector2.zero);
            meteors.SpawnAt(0f, 0f);
            meteors.CheckHits(Vector2.zero);
            meteors.SpawnAt(0f, 0f);
            meteors.CheckHits(Vector2.zero);
            Assert.That(meteors.Lives, Is.EqualTo(0));
            Assert.That(stars.Stars.Count, Is.EqualTo(2));
            Assert.That(meteors.Meteors.Count, Is.EqualTo(0));

            var gameState = new GameState();
            gameState.EndRun(stars.Score);
            Assert.That(gameState.IsGameOver, Is.True);

            // Restart.
            gameState.Restart(player, stars, meteors);

            Assert.That(gameState.IsGameOver, Is.False);
            Assert.That(stars.Score, Is.EqualTo(0));
            Assert.That(meteors.Lives, Is.EqualTo(3));
            Assert.That(player.Position.x, Is.EqualTo(0f));
            Assert.That(player.Position.y, Is.EqualTo(Tuning.FloorY));
            Assert.That(stars.Stars.Count, Is.EqualTo(0));
            Assert.That(meteors.Meteors.Count, Is.EqualTo(0));
        }
    }
}
