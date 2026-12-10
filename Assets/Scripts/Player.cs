using UnityEngine;

namespace LanternHollow
{
    // Plain C# logic (no MonoBehaviour): owns the player's horizontal position
    // and advances it frame-rate independently, clamped to the screen bounds.
    public class Player
    {
        public Vector2 Position { get; private set; }

        public Player(float startX, float startY)
        {
            Position = new Vector2(startX, startY);
        }

        public void Step(float dt, float dir)
        {
            var pos = Position;
            pos.x += Tuning.MoveSpeed * dt * dir;
            pos.x = Mathf.Clamp(pos.x, Tuning.MinX, Tuning.MaxX);
            Position = pos;
        }

        public void Reset()
        {
            Position = new Vector2(0f, Tuning.FloorY);
        }
    }
}
