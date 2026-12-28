using UnityEngine;
using Game.Data;

namespace Game.Player
{
    public class PlayerMovement
    {
        private readonly PlayerMovementDataSo _data;

        private readonly Rigidbody2D _rb;

        public PlayerMovement(PlayerMovementDataSo data, Rigidbody2D rb)
        {
            _data = data;
            _rb = rb;
        }

        public void UpdateMovement(Vector2 direction, bool isRunning)
        {
            if(isRunning)
            {
                _rb.linearVelocity = direction * _data.RunSpeed;
                return;
            }

            _rb.linearVelocity = direction * _data.WalkSpeed;
        }
    }

}
