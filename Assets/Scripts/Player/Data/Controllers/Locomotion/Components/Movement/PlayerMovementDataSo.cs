using UnityEngine;

namespace Game.Data
{
    [CreateAssetMenu(fileName = "PlayerMovementDataSo", menuName = "Scriptable Objects/PlayerMovementDataSo")]
    public class PlayerMovementDataSo : ScriptableObject
    {
        [SerializeField] private float _walkSpeed;
        public float WalkSpeed => _walkSpeed;

        [SerializeField] private float _runSpeed;
        public float RunSpeed => _runSpeed;
    }
}

