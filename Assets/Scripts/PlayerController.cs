using UnityEngine;

namespace LanternHollow
{
    // MonoBehaviour bridge: reads Horizontal input (arrows or A/D), steps the
    // plain C# Player, and applies the result to the Transform.
    public class PlayerController : MonoBehaviour
    {
        Player player;

        void Awake()
        {
            player = new Player(0f, Tuning.FloorY);
            transform.position = new Vector3(player.Position.x, player.Position.y, transform.position.z);
        }

        void Update()
        {
            float dir = Input.GetAxisRaw("Horizontal");
            player.Step(Time.deltaTime, dir);
            transform.position = new Vector3(player.Position.x, player.Position.y, transform.position.z);
        }
    }
}
