using UnityEngine;
using Game.Core;

namespace Game.Data
{
    [CreateAssetMenu(fileName = "WeaponDataSo", menuName = "Scriptable Objects/WeaponDataSo")]
    public class WeaponDataSo : ScriptableObject
    {
        [SerializeField] private WeaponType _weaponType;
        public WeaponType WeaponType => _weaponType;

        [SerializeField] private float _damage;
        public float Damage => _damage;

        [SerializeField] private float _range;
        public float Range => _range;

        [SerializeField] private float _cooldownTime;
        public float CooldownTime => _cooldownTime; 
    }

}
