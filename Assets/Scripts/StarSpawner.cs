using System.Collections.Generic;
using UnityEngine;

namespace LanternHollow
{
    // Plain C# logic (no MonoBehaviour): owns star spawning, falling,
    // despawn, and catch/score rules. All movement uses StarFallSpeed * dt.
    public class StarSpawner
    {
        readonly List<Vector2> stars = new List<Vector2>();
        float spawnTimer;

        public int Score { get; private set; }

        // Live backing list of star positions (Y points up).
        public IReadOnlyList<Vector2> Stars => stars;

        // Deterministic test hook: spawn one star at the given position,
        // bypassing the timer and random X.
        public void SpawnAt(float x, float y)
        {
            stars.Add(new Vector2(x, y));
        }

        public void Step(float dt)
        {
            // Advance the spawn timer and emit new stars at the top edge.
            spawnTimer += dt;
            while (spawnTimer >= Tuning.StarSpawnInterval)
            {
                spawnTimer -= Tuning.StarSpawnInterval;
                float x = Random.Range(Tuning.StarMinX, Tuning.StarMaxX);
                stars.Add(new Vector2(x, Tuning.StarSpawnY));
            }

            // Move every star straight down.
            for (int i = 0; i < stars.Count; i++)
            {
                var p = stars[i];
                p.y -= Tuning.StarFallSpeed * dt;
                stars[i] = p;
            }

            // Despawn stars below the bottom edge.
            stars.RemoveAll(p => p.y < Tuning.StarDespawnY);
        }

        // Remove stars caught within CatchRadius of `position` and award
        // StarPoints per catch. Returns the number caught this frame.
        // Reset the run: clear active stars, spawn timer, and score.
        public void Reset()
        {
            stars.Clear();
            spawnTimer = 0f;
            Score = 0;
        }

        public int CheckCatches(Vector2 position)
        {
            float radiusSq = Tuning.CatchRadius * Tuning.CatchRadius;
            int caught = 0;
            for (int i = stars.Count - 1; i >= 0; i--)
            {
                var d = stars[i] - position;
                if (d.sqrMagnitude <= radiusSq)
                {
                    stars.RemoveAt(i);
                    caught++;
                    Score += Tuning.StarPoints;
                }
            }
            return caught;
        }
    }
}
