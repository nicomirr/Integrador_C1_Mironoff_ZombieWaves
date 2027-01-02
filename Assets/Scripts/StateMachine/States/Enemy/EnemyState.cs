using Game.Core;
using Game.Animations;
using Game.States;

namespace Game.Enemy.States
{
    public abstract class EnemyState : State
    {
        private readonly EnemyTargetingController _targetController;
        private readonly AnimationsController _animationsController;
        protected readonly EnemyDirectionController _directionController;
        protected bool AnimationFinished => _animationsController.HasAnimationFinished();

        protected EnemyState(StateMachine stateMachine, AnimationsController animationsController, 
            EnemyDirectionController directionController, EnemyTargetingController targetController) : base(stateMachine)
        {
            _animationsController = animationsController;
            _directionController = directionController;
            _targetController = targetController;
        }

        public void UpdateMovementDirection()
        {
            if (_targetController.Target == null) return;

            _directionController.ChangeMovementDirection(_targetController.GetDirectionToTarget());
        }

        protected void UpdateAnimation(AnimationStateType stateType)
        {
            Direction direction = _directionController.CurrentDirection;

            if (direction == Direction.None) return;

            _animationsController.ChangeAnimation((stateType, direction));
        }
    }
}
