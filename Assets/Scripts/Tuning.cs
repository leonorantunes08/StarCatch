using UnityEngine;

namespace LanternHollow
{
    // All game numbers live here. Units: Unity units and seconds. Y points UP.
    // 1 unit = 100 pixels of the original design, so every number is the pixel number divided by 100.
    // With these values the jump peak is JumpSpeed^2 / (2 * Gravity) = 0.96 units.
    public static class Tuning
    {
        public const float MoveSpeed = 6f;   // units per second
        public const float MinX = -7.5f;     // horizontal clamp left
        public const float MaxX = 7.5f;      // horizontal clamp right
        public const float FloorY = -3.5f;   // y of the floor / player line
        public const float Gravity = 18f;      // units per second, per second
        public const float JumpSpeed = 5.88f;  // units per second, upwards

        public const float StarFallSpeed = 3.5f;      // units per second, downwards
        public const float StarSpawnInterval = 1.2f;   // seconds between spawns
        public const float StarSpawnY = 5.5f;         // y where stars enter (top edge)
        public const float StarDespawnY = -5.5f;      // y where stars leave (bottom edge)
        public const float StarMinX = -7.5f;          // leftmost spawn x
        public const float StarMaxX = 7.5f;           // rightmost spawn x
        public const int StarPoints = 10;             // points per caught star
        public const float CatchRadius = 0.8f;        // catch radius around player

        // Meteor rules.
        public const int StartingLives = 3;           // lives the player starts with
        public const float MeteorFallSpeed = 4.5f;    // units per second, downwards
        public const float MeteorSpawnInterval = 1.6f; // seconds between spawns
        public const float MeteorSpawnY = 5.5f;       // y where meteors enter (top edge)
        public const float MeteorDespawnY = -5.5f;    // y where meteors leave (bottom edge)
        public const float MeteorMinX = -7.5f;        // leftmost spawn x
        public const float MeteorMaxX = 7.5f;         // rightmost spawn x
        public const float HitRadius = 0.8f;          // hit radius around player
        public const KeyCode RestartKey = KeyCode.R;   // key pressed to restart after Game Over
    }
}
