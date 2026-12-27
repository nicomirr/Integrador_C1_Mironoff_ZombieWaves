using Game.Animations;
using Game.Core;
using Game.States;

namespace Game.Player.States
{
    public abstract class PlayerState : State
    {
        protected readonly PlayerDirectionController _directionController;
        private readonly AnimationsController _animationsController;
        protected bool AnimationFinished => _animationsController.HasAnimationFinished();

        protected PlayerState(StateMachine stateMachine, PlayerDirectionController aimController,
            AnimationsController animationsController) : base(stateMachine)
        {
            _directionController = aimController;
            _animationsController = animationsController;
        }

        protected void UpdateDirection()
        {
            _directionController.CalculateCurrentDirection();
        }

        protected void UpdateAnimation(AnimationStateType stateType)
        {
            Direction direction = _directionController.CurrentDirection;

            if (direction == Direction.None) return;

            _animationsController.ChangeAnimation((stateType, direction));
        }
    }

}

