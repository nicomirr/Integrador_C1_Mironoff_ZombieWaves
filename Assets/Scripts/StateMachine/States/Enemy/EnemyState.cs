using UnityEngine;
using Game.Core;
using Game.Animations;
using Game.States;

namespace Game.Enemy.States
{
    public abstract class EnemyState : State
    {
        private readonly AnimationsController _animationsController;
        protected readonly EnemyTargetingController _targetController;
        protected readonly EnemyDirectionController _directionController;
        protected readonly EnemyMovementController _movementController;
        protected bool AnimationFinished => _animationsController.HasAnimationFinished();

        protected EnemyState(StateMachine stateMachine, AnimationsController animationsController, 
            EnemyDirectionController directionController, EnemyTargetingController targetController,
            EnemyMovementController movementController) : base(stateMachine)
        {
            _animationsController = animationsController;
            _directionController = directionController;
            _targetController = targetController;
            _movementController = movementController;
        }

        public void UpdateMovementDirection()
        {
            if (_targetController.Target == null) return;
            _directionController.ChangeMovementDirection(_movementController.AgentDirection);
        }

        public void MoveToTarget()
        {
            _movementController.SetDestination(_targetController.Target.transform);
        }

        protected void UpdateAnimation(AnimationStateType stateType)
        {
            Direction direction = _directionController.CurrentDirection;

            if (direction == Direction.None) return;

            _animationsController.ChangeAnimation((stateType, direction));
        }
    }
}
