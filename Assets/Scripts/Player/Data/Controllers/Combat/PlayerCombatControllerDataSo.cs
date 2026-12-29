using UnityEngine;
using System.Collections.Generic;

namespace Game.Data
{
    [CreateAssetMenu(fileName = "PlayerCombatControllerDataSo", menuName = "Scriptable Objects/PlayerCombatControllerDataSo")]
    public class PlayerCombatControllerDataSo : ScriptableObject
    {
        [SerializeField] private List<AimPositionSo> _aimPositions;
        public List<AimPositionSo> AimPositions => _aimPositions;

        [SerializeField] private LayerMask _enemyLayer;
        public LayerMask EnemyLayer => _enemyLayer;        

        [SerializeField] private WeaponDataSo _initialWeaponData;
        public WeaponDataSo InitialWeaponData => _initialWeaponData;
    }

}

