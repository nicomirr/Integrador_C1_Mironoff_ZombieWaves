using UnityEngine;
using System;
using System.Collections.Generic;
using Game.Core;
using Game.Data;

namespace Game.Animations
{
    public class AnimationsController
    {
        private readonly Dictionary<(AnimationStateType, Direction), int> _animations = new();

        private readonly Animator _animator;

        private (AnimationStateType, Direction) _currentState;

        public AnimationsController(AnimationsControllerDataSo data, Animator animator)
        {
            _animator = animator;  

            foreach(AnimationStateType animationState in data.AnimationStates)
            {
                for(int i = 1; i <(int)Direction.End; i++)
                {
                    Direction currentDirection = (Direction)i;
                    string currentAnimationName = animationState.ToString() + currentDirection.ToString();

                    if (!_animations.TryAdd((animationState, currentDirection), Animator.StringToHash(currentAnimationName)))
                        throw new ArgumentException($"Se intentó agregar la animación {currentAnimationName}, " +
                            $"la cual ya existe en {_animator.gameObject.transform.parent.name}. Revisar AnimationControllerDataSo " +
                            $"{data.name}");
                }
            }
        }

        public void ChangeAnimation((AnimationStateType, Direction) newState)
        {
            if (newState == _currentState) return;

            float normalizedTime = 0f;

            if (newState.Item1 == _currentState.Item1)
                normalizedTime = _animator.GetCurrentAnimatorStateInfo(0).normalizedTime % 1f;

            _currentState = newState;

            _animator.Play(_animations[_currentState], 0, normalizedTime);
        }

        public bool HasAnimationFinished()
        {
            AnimatorStateInfo info = _animator.GetCurrentAnimatorStateInfo(0);

            return info.shortNameHash == _animations[_currentState] && !info.loop
                && info.normalizedTime >= 1f;
        }
    }

}
