using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;
using Game.Core;
using Game.Data;

namespace Game.Player
{
    public class PlayerDirectionController
    {
        private readonly Dictionary<Vector2Int, Direction> _directions = new();

        private readonly Transform _playerTransform;

        private Direction _currentDirection;
        public Direction CurrentDirection => _currentDirection;

        private Vector2 _aimDirection;
        public Vector2 AimDirection => _aimDirection;

        public PlayerDirectionController(DirectionControllerDataSo data, Transform playerTransform)
        {
            foreach(DirectionDataSo directionData in data.Directions)
            {
                _directions.Add(directionData.Vector, directionData.Direction);            
            }

            _currentDirection = Direction.S;

            _playerTransform = playerTransform;
        }

        public void ChangeMovementDirection(Vector2Int direction)
        {
            if (direction == Vector2.zero)
                return;

            _aimDirection = direction;

            _currentDirection = _directions[direction];           
        }

        public void CalculateAimDirection()
        {
            Vector2 mousePos = Mouse.current.position.ReadValue();
            Vector2 mouseWorldPos = Camera.main.ScreenToWorldPoint(mousePos);

            Vector2 mousePositionRelativeToPlayer = (mouseWorldPos - (Vector2)_playerTransform.position).normalized;

            int x = mousePositionRelativeToPlayer.x > 0.33f ? 1 :
                    mousePositionRelativeToPlayer.x < -0.33f ? -1 : 0;

            int y = mousePositionRelativeToPlayer.y > 0.15f ? 1 :
                    mousePositionRelativeToPlayer.y < -0.15f ? -1 : 0;

            ChangeMovementDirection(new Vector2Int(x, y));
        }

    }
}
