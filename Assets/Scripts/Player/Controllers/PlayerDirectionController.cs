using UnityEngine;
using UnityEngine.InputSystem;
using Game.Core;

namespace Game.Player
{
    public class PlayerDirectionController
    {
        private readonly Transform _playerTransform;

        private Direction _currentDirection;
        public Direction CurrentDirection => _currentDirection;

        public PlayerDirectionController(Transform playerTransform)
        {
            _playerTransform = playerTransform;
        }

        public void Tick()
        {
            CalculateCurrentDirection();
        }

        private void CalculateCurrentDirection()
        {            
            Vector2 mousePos = Mouse.current.position.ReadValue();
            Vector2 mouseWorldPos = Camera.main.ScreenToWorldPoint(mousePos);

            Vector2 mousePositionRelativeToPlayer = (mouseWorldPos - (Vector2)_playerTransform.position).normalized;

            bool isNorth = (mousePositionRelativeToPlayer.x >= -0.33f && mousePositionRelativeToPlayer.x <= 0.33f) && mousePositionRelativeToPlayer.y > 0.15f;
            bool isNorthEast = (mousePositionRelativeToPlayer.x >= 0.34f && mousePositionRelativeToPlayer.x <= 0.66f) && mousePositionRelativeToPlayer.y > 0.15f;
            bool isNorthWest = (mousePositionRelativeToPlayer.x <= -0.34f && mousePositionRelativeToPlayer.x >= -0.66f) && mousePositionRelativeToPlayer.y > 0.15f;
            bool isSouth = (mousePositionRelativeToPlayer.x >= -0.33f && mousePositionRelativeToPlayer.x <= 0.33f) && mousePositionRelativeToPlayer.y < -0.15f;
            bool isSouthEast = (mousePositionRelativeToPlayer.x >= 0.34f && mousePositionRelativeToPlayer.x <= 0.66f) && mousePositionRelativeToPlayer.y < -0.15f;
            bool isSouthWest = (mousePositionRelativeToPlayer.x <= -0.34f && mousePositionRelativeToPlayer.x >= -0.66f) && mousePositionRelativeToPlayer.y < -0.15f;
            bool isEast = mousePositionRelativeToPlayer.x >= 0.67f && (mousePositionRelativeToPlayer.y >= -0.15f && mousePositionRelativeToPlayer.y <= 0.15f);
            bool isWest = mousePositionRelativeToPlayer.x <= -0.67f && (mousePositionRelativeToPlayer.y >= -0.15f && mousePositionRelativeToPlayer.y <= 0.15f);


            if (isNorth)
                _currentDirection = Direction.N;
            else if (isSouth)
                _currentDirection = Direction.S;
            else if (isEast)
                _currentDirection = Direction.E;
            else if (isWest)
                _currentDirection = Direction.W;
            else if (isNorthEast)
                _currentDirection = Direction.NE;
            else if (isNorthWest)
                _currentDirection = Direction.NW;
            else if (isSouthEast)
                _currentDirection = Direction.SE;
            else if (isSouthWest)
                _currentDirection = Direction.SW;
        }
    }
}
