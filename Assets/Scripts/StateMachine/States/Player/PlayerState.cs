using Game.Animations;
using Game.Core;
using Game.States;
using UnityEngine;

namespace Game.Player.States
{
    public abstract class PlayerState : State
    {
        protected readonly PlayerInputController _inputController;
        protected readonly PlayerDirectionController _directionController;
        private readonly AnimationsController _animationsController;
        protected bool AnimationFinished => _animationsController.HasAnimationFinished();

        protected PlayerState(StateMachine stateMachine, PlayerInputController inputController, PlayerDirectionController directionController,
            AnimationsController animationsController) : base(stateMachine)
        {
            _inputController = inputController;
            _directionController = directionController;
            _animationsController = animationsController;
        }

        protected void UpdateMovementDirection()
        {
            _directionController.CalculateMovementDirection(Vector2Int.RoundToInt(_inputController.PlayerInputs.Direction));
        }

        protected void UpdateAimDirection()
        {
            _directionController.CalculateAimDirection();
        }

        //quizas lo mejor seria un string en lugar de un enum
        //se concatena el arma actual con el estado y nos da el state como string
        protected void UpdateAnimation(AnimationStateType stateType)
        {
            Direction direction = _directionController.CurrentDirection;

            if (direction == Direction.None) return;

            _animationsController.ChangeAnimation((stateType, direction));
        }
    }

}

