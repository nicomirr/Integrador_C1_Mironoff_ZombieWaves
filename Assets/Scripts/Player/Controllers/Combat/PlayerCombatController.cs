using UnityEngine;
using System.Collections.Generic;
using Game.Data;

namespace Game.Player
{
    public class PlayerCombatController
    {
        private readonly Dictionary<Vector2, Vector2> _aimPositions = new();

        private readonly LayerMask _enemyLayer;
        private readonly LineRenderer _aimLine;

        private Weapon _currentWeapon;

        public PlayerCombatController(PlayerCombatControllerDataSo data, LineRenderer aimLine)
        {
            foreach (AimPositionSo aimPosition in data.AimPositions)
            {
                _aimPositions.Add(aimPosition.AimDirection, aimPosition.AimPosition);
            }

            _enemyLayer = data.EnemyLayer;
            _aimLine = aimLine;

            //el arma tendria que crearse en el inventario, y del inventario llegar aca
            _currentWeapon = WeaponFactory.CreateWeapon(data.InitialWeaponData, _aimLine.transform);
        }

        public void Attack(Vector2 direction)
        {
            _currentWeapon.Attack(direction, _enemyLayer);
        }

        public void UpdateAimLine(Vector2 direction)
        {
            if (!(_currentWeapon is RangedWeapon rangedWeapon))
                return;

            _aimLine.transform.localPosition = _aimPositions[Vector2Int.RoundToInt(direction)];

            Vector2 origin = _aimLine.transform.position;

            RaycastHit2D hit = Physics2D.Raycast(origin, direction, _currentWeapon.Range, 
                _enemyLayer);

            Vector2 end = hit ? hit.point : origin + direction.normalized * _currentWeapon.Range;

            _aimLine.enabled = true;
            _aimLine.SetPosition(0, origin);
            _aimLine.SetPosition(1, end);
        }

        public void HideAimLine()
        {
            _aimLine.enabled = false;
        }

        public void Reload()
        {
            if(_currentWeapon is RangedWeapon rangedWeapon)
                rangedWeapon.Reload();
        }
    }

}

