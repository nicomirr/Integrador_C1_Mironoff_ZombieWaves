using UnityEngine;

namespace Game.Data
{
    [CreateAssetMenu(fileName = "PlayerBrainDataSo", menuName = "Scriptable Objects/PlayerBrainDataSo")]
    public class PlayerBrainDataSo : ScriptableObject
    {
        [SerializeField] private AnimationsControllerDataSo _animationsData;
        public AnimationsControllerDataSo AnimationsData => _animationsData;

        [SerializeField] private PlayerLocomotionControllerDataSo _locomotionData;
        public PlayerLocomotionControllerDataSo LocomotionData => _locomotionData;

        [SerializeField] private PlayerDirectionControllerDataSo _directionData;
        public PlayerDirectionControllerDataSo DirectionData => _directionData;

        [SerializeField] private PlayerCombatControllerDataSo _combatData;
        public PlayerCombatControllerDataSo CombatData => _combatData;

    }
}

