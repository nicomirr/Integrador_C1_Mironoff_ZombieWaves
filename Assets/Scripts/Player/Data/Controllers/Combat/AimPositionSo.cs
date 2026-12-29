using UnityEngine;

namespace Game.Data
{
    [CreateAssetMenu(fileName = "AimPositionSo", menuName = "Scriptable Objects/AimPositionSo")]
    public class AimPositionSo : ScriptableObject
    {
        [SerializeField] private Vector2Int _aimDirection;
        public Vector2Int AimDirection => _aimDirection;

        [SerializeField] private Vector2 _aimPosition;
        public Vector2 AimPosition => _aimPosition;
    }

}

