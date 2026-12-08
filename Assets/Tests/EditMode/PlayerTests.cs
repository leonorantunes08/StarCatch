using LanternHollow;
using NUnit.Framework;

namespace LanternHollow.Tests
{
    public class PlayerTests
    {
        const float Dt = 1f / 60f;

        [Test]
        public void MovingRight_For30Frames_MovesExpectedDistance()
        {
            var player = new Player(0f, Tuning.FloorY);
            for (int i = 0; i < 30; i++)
            {
                player.Step(Dt, 1f);
            }

            Assert.That(player.Position.x, Is.EqualTo(Tuning.MoveSpeed * 0.5f).Within(0.001f));
            Assert.That(player.Position.y, Is.EqualTo(Tuning.FloorY));
        }

        [Test]
        public void MovingPastBounds_ClampsPositionInsideRange()
        {
            // Start past the right edge and keep stepping right: must stay at MaxX.
            var right = new Player(Tuning.MaxX, Tuning.FloorY);
            for (int i = 0; i < 60; i++)
            {
                right.Step(Dt, 1f);
            }
            Assert.That(right.Position.x, Is.EqualTo(Tuning.MaxX));
            Assert.That(right.Position.x, Is.InRange(Tuning.MinX, Tuning.MaxX));

            // Start past the left edge and keep stepping left: must stay at MinX.
            var left = new Player(Tuning.MinX, Tuning.FloorY);
            for (int i = 0; i < 60; i++)
            {
                left.Step(Dt, -1f);
            }
            Assert.That(left.Position.x, Is.EqualTo(Tuning.MinX));
            Assert.That(left.Position.x, Is.InRange(Tuning.MinX, Tuning.MaxX));
        }
    }
}
