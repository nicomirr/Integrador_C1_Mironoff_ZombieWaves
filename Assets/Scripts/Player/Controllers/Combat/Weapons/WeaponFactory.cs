using UnityEngine;
using Game.Core;
using Game.Data;

namespace Game.Player
{
    public class WeaponFactory
    {
        public static Weapon CreateWeapon(WeaponDataSo data, Transform userTransform)
        {
            switch (data.WeaponType)
            {               
                case WeaponType.Ranged:
                    return new RangedWeapon(data as RangedWeaponDataSo, userTransform);
            }

            return null;
        }
    }
}

