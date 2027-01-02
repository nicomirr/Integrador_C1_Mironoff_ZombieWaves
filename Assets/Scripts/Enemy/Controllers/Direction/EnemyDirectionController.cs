using Game.Core;
using Game.Data;
using System.Collections.Generic;
using UnityEngine;

namespace Game.Enemy
{
    public class EnemyDirectionController
    {
        private readonly Dictionary<Vector2Int, Direction> _directions = new();

        private Direction _currentDirection;
        public Direction CurrentDirection => _currentDirection;

        public EnemyDirectionController(DirectionControllerDataSo data)
        {
            foreach (DirectionDataSo directionData in data.Directions)
            {
                _directions.Add(directionData.Vector, directionData.Direction);
            }

            _currentDirection = Direction.S;
        }

        public void ChangeMovementDirection(Vector2Int direction)
        {
            if (direction == Vector2.zero)
                return;

            _currentDirection = _directions[direction];
        }
    }

}
