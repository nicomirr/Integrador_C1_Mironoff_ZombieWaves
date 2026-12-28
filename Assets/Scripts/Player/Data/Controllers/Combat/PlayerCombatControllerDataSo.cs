using UnityEngine;

namespace Game.Data
{
    [CreateAssetMenu(fileName = "PlayerCombatControllerDataSo", menuName = "Scriptable Objects/PlayerCombatControllerDataSo")]
    public class PlayerCombatControllerDataSo : ScriptableObject
    {
        [SerializeField] private LayerMask _enemyLayer;
        public LayerMask EnemyLayer => _enemyLayer;

        [SerializeField] private WeaponDataSo _initialWeaponData;
        public WeaponDataSo InitialWeaponData => _initialWeaponData;
    }

}

