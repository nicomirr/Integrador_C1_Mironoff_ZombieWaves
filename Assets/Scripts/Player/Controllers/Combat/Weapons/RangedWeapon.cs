using UnityEngine;
using Game.Data;

namespace Game.Player
{
    public class RangedWeapon : Weapon
    {
        private readonly float _reloadTime;

        public RangedWeapon(RangedWeaponDataSo data, Transform playerTransform) 
            : base(playerTransform, data.Damage, data.Range, data.CooldownTime)
        {
            _reloadTime = data.ReloadTime;
        }

        public override void Attack(Vector2 direction, LayerMask enemyLayer)
        {
            RaycastHit2D hit = Physics2D.Raycast(_playerTransform.position, direction.normalized, _range, enemyLayer);

            if (hit)
                Debug.Log("Enemigo golpeado");
        }

        public void Reload()
        {
            
        }
    }

}
