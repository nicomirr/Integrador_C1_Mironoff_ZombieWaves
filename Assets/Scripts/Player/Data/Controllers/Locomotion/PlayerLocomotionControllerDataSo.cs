using UnityEngine;

namespace Game.Data
{
    [CreateAssetMenu(fileName = "PlayerLocomotionDataSo", menuName = "Scriptable Objects/PlayerLocomotionDataSo")]
    public class PlayerLocomotionControllerDataSo : ScriptableObject
    {
        [SerializeField] private PlayerMovementDataSo _movementData;
        public PlayerMovementDataSo MovementData => _movementData;
    }
}

