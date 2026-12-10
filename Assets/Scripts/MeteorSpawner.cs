using System.Collections.Generic;
using UnityEngine;

namespace LanternHollow
{
    // Plain C# logic (no MonoBehaviour): owns meteor spawning, falling,
    // despawn, and hit/lives rules. All movement uses MeteorFallSpeed * dt.
    public class MeteorSpawner
    {
        readonly List<Vector2> meteors = new List<Vector2>();
        float spawnTimer;

        public int Lives { get; private set; }

        // Live backing list of meteor positions (Y points up).
        public IReadOnlyList<Vector2> Meteors => meteors;

        public MeteorSpawner()
        {
            Lives = Tuning.StartingLives;
        }

        // Deterministic test hook: spawn one meteor at the given position,
        // bypassing the timer and random X.
        public void SpawnAt(float x, float y)
        {
            meteors.Add(new Vector2(x, y));
        }

        public void Step(float dt)
        {
            // Advance the spawn timer and emit new meteors at the top edge.
            spawnTimer += dt;
            while (spawnTimer >= Tuning.MeteorSpawnInterval)
            {
                spawnTimer -= Tuning.MeteorSpawnInterval;
                float x = Random.Range(Tuning.MeteorMinX, Tuning.MeteorMaxX);
                meteors.Add(new Vector2(x, Tuning.MeteorSpawnY));
            }

            // Move every meteor straight down.
            for (int i = 0; i < meteors.Count; i++)
            {
                var p = meteors[i];
                p.y -= Tuning.MeteorFallSpeed * dt;
                meteors[i] = p;
            }

            // Despawn meteors below the bottom edge.
            meteors.RemoveAll(p => p.y < Tuning.MeteorDespawnY);
        }

        // Remove meteors that hit within HitRadius of `position` and subtract
        // one life per hit (clamped at 0). Returns the number hit this frame.
        // Reset the run: clear active meteors, spawn timer, and restore starting lives.
        public void Reset()
        {
            meteors.Clear();
            spawnTimer = 0f;
            Lives = Tuning.StartingLives;
        }

        public int CheckHits(Vector2 position)
        {
            float radiusSq = Tuning.HitRadius * Tuning.HitRadius;
            int hit = 0;
            for (int i = meteors.Count - 1; i >= 0; i--)
            {
                var d = meteors[i] - position;
                if (d.sqrMagnitude <= radiusSq)
                {
                    meteors.RemoveAt(i);
                    hit++;
                    Lives = Mathf.Max(0, Lives - 1);
                }
            }
            return hit;
        }
    }
}
