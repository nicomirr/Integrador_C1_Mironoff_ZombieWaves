using UnityEngine;
using Game.Data;

namespace Game.Player
{
    public class PlayerLocomotionController
    {
        private readonly PlayerMovement _movement;

        public PlayerLocomotionController(PlayerLocomotionControllerDataSo data, Rigidbody2D rb)
        {
            _movement = new PlayerMovement(data.MovementData, rb);
        }

        public void UpdateMovement(Vector2 direction, bool isRunning)
        {
            _movement.UpdateMovement(direction, isRunning);
        }
    }

}
