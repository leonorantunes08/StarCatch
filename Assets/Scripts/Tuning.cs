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
    }
}
