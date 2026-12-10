using UnityEngine;

namespace LanternHollow
{
    // MonoBehaviour bridge: reads Horizontal input (arrows or A/D), steps the
    // plain C# Player, and applies the result to the Transform.
    public class PlayerController : MonoBehaviour
    {
        Player player;

        // When true (set by StarGameController during Game Over), movement stops.
        public bool Paused { get; set; }

        // Expose the plain C# player so GameState can reset it on restart.
        public Player Player => player;

        void Awake()
        {
            player = new Player(0f, Tuning.FloorY);
            transform.position = new Vector3(player.Position.x, player.Position.y, transform.position.z);
        }

        void Update()
        {
            if (Paused)
            {
                return;
            }

            float dir = Input.GetAxisRaw("Horizontal");
            player.Step(Time.deltaTime, dir);
            transform.position = new Vector3(player.Position.x, player.Position.y, transform.position.z);
        }
    }
}
