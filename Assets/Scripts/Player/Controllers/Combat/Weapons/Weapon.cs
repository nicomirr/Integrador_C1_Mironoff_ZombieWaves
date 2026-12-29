using UnityEngine;

namespace Game.Player
{
    public abstract class Weapon
    {
        protected readonly Transform _playerTransform;

        protected readonly float _damage;
        protected readonly float _range;
        protected readonly float _cooldownTime;

        public float Range => _range;

        public Weapon(Transform playerTransform, float damage, float range, float cooldownTime)
        {
            _playerTransform = playerTransform;
            _damage = damage;
            _range = range;
            _cooldownTime = cooldownTime;
        }

        public abstract void Attack(Vector2 direction, LayerMask enemyLayer);
    }

}
