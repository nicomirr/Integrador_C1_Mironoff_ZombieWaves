using UnityEngine;
using Game.Data;

namespace Game.Player
{
    public class PlayerCombatController
    {
        private readonly LayerMask _enemyLayer;
        private Weapon _currentWeapon;

        public PlayerCombatController(PlayerCombatControllerDataSo data, Transform playerTransform)
        {
            _enemyLayer = data.EnemyLayer;
            //luego tendria que suceder en inventario, y del inventario llegar aca
            _currentWeapon = WeaponFactory.CreateWeapon(data.InitialWeaponData, playerTransform);
        }

        public void Attack(Vector2 direction)
        {
            _currentWeapon.Attack(direction, _enemyLayer);
        }

        public void Reload()
        {
            if(_currentWeapon is RangedWeapon rangedWeapon)
                rangedWeapon.Reload();
        }
    }

}

