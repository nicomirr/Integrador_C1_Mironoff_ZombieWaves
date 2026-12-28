using UnityEngine;

namespace Game.Data
{
    [CreateAssetMenu(fileName = "RangedWeaponDataSo", menuName = "Scriptable Objects/RangedWeaponDataSo")]
    public class RangedWeaponDataSo : WeaponDataSo
    {
        [SerializeField] private float _reloadTime;
        public float ReloadTime => _reloadTime;
    }

}
