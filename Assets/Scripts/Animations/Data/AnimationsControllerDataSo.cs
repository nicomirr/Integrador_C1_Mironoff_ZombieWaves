using UnityEngine;
using System.Collections.Generic;
using Game.Core;

namespace Game.Data
{
    [CreateAssetMenu(fileName = "AnimationsControllerDataSo", menuName = "Scriptable Objects/AnimationsControllerDataSo")]
    public class AnimationsControllerDataSo : ScriptableObject
    {
        [SerializeField] private List<AnimationStateType> _animationStates;
        public List<AnimationStateType> AnimationStates => _animationStates;
    }
}

