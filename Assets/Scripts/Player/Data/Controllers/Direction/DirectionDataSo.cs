using UnityEngine;
using Game.Core;

namespace Game.Data
{
    [CreateAssetMenu(fileName = "DirectionDataSo", menuName = "Scriptable Objects/DirectionDataSo")]
    public class DirectionDataSo : ScriptableObject
    {
        [SerializeField] private Vector2Int _vector;
        public Vector2Int Vector => _vector;

        [SerializeField] private Direction _direction;
        public Direction Direction => _direction;
    }

}

