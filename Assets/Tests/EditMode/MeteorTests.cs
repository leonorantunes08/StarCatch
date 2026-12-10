using LanternHollow;
using NUnit.Framework;
using UnityEngine;

namespace LanternHollow.Tests
{
    public class MeteorTests
    {
        const float Dt = 1f / 60f;

        [Test]
        public void MeteorFallsFromSpawnY_ToAboutOneAfter60Frames()
        {
            var spawner = new MeteorSpawner();
            spawner.SpawnAt(0f, Tuning.MeteorSpawnY); // 5.5f

            for (int i = 0; i < 60; i++)
            {
                spawner.Step(Dt);
            }

            Assert.That(spawner.Meteors.Count, Is.EqualTo(1));
            Assert.That(spawner.Meteors[0].y, Is.InRange(0.95f, 1.05f));
        }

        [Test]
        public void HitWithinHitRadius_ReducesLives_AndRemovesMeteor()
        {
            var spawner = new MeteorSpawner();
            Assert.That(spawner.Lives, Is.EqualTo(3));

            spawner.SpawnAt(0f, 0f); // inside HitRadius of origin

            int hit = spawner.CheckHits(Vector2.zero);

            Assert.That(hit, Is.EqualTo(1));
            Assert.That(spawner.Lives, Is.EqualTo(2));
            Assert.That(spawner.Meteors.Count, Is.EqualTo(0));
        }
    }
}
