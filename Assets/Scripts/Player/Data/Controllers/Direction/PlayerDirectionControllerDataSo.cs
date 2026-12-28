using UnityEngine;
using System.Collections.Generic;

namespace Game.Data
{
    [CreateAssetMenu(fileName = "PlayerDirectionControllerDataSo", menuName = "Scriptable Objects/PlayerDirectionControllerDataSo")]
    public class PlayerDirectionControllerDataSo : ScriptableObject
    {
        [SerializeField] private List<DirectionDataSo> _directions;
        public List<DirectionDataSo> Directions => _directions;
    }

}

