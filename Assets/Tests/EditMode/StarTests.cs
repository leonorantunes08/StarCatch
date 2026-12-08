using LanternHollow;
using NUnit.Framework;
using UnityEngine;

namespace LanternHollow.Tests
{
    public class StarTests
    {
        const float Dt = 1f / 60f;

        [Test]
        public void StarFallsFromSpawnY_ToAboutTwoAfter60Frames()
        {
            var spawner = new StarSpawner();
            spawner.SpawnAt(0f, Tuning.StarSpawnY); // 5.5f

            for (int i = 0; i < 60; i++)
            {
                spawner.Step(Dt);
            }

            Assert.That(spawner.Stars.Count, Is.EqualTo(1));
            Assert.That(spawner.Stars[0].y, Is.InRange(1.95f, 2.05f));
        }

        [Test]
        public void CatchingStarWithinCatchRadius_AddsPoints()
        {
            var spawner = new StarSpawner();
            spawner.SpawnAt(0f, 0.4f); // inside CatchRadius of origin

            int caught = spawner.CheckCatches(Vector2.zero);

            Assert.That(caught, Is.EqualTo(1));
            Assert.That(spawner.Score, Is.EqualTo(10));
            Assert.That(spawner.Stars.Count, Is.EqualTo(0));
        }
    }
}
