using UnityEngine;

namespace Game.Data
{
    [CreateAssetMenu(fileName = "EnemyBrainDataSo", menuName = "Scriptable Objects/EnemyBrainDataSo")]
    public class EnemyBrainDataSo : ScriptableObject
    {
        [SerializeField] private AnimationsControllerDataSo _animationsData;
        public AnimationsControllerDataSo AnimationsData => _animationsData;

        [SerializeField] private DirectionControllerDataSo _directionData;
        public DirectionControllerDataSo DirectionData => _directionData;

        [SerializeField] private EnemyTargetingControllerDataSo _targetingData;
        public EnemyTargetingControllerDataSo TargetingData => _targetingData;

    }

}

