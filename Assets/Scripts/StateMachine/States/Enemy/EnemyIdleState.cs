using UnityEngine;
using Game.Core;
using Game.Animations;
using Game.States;

namespace Game.Enemy.States
{
    public sealed class EnemyIdleState : EnemyState
    {
        public EnemyIdleState(StateMachine stateMachine, AnimationsController animationsController, EnemyDirectionController directionController,
            EnemyTargetingController targetingController, EnemyMovementController movementController) 
            : base(stateMachine, animationsController, directionController, targetingController, movementController)
        {
        }

        public override void EnterState()
        {
            UpdateAnimation(AnimationStateType.ZombieIdle);            
        }

        public override void UpdateState()
        {
            _targetController.DetectTarget();
            UpdateMovementDirection();

            if(_targetController.Target != null)
            {
                Emit(Signal.Walk);
                return;
            }

            UpdateAnimation(AnimationStateType.ZombieIdle);
        }
    }

}
