using UnityEngine;
using Game.Animations;
using Game.Core;
using Game.States;

namespace Game.Player.States
{
    public class WalkState : PlayerState
    {
        private readonly PlayerInputController _inputController;
        private readonly PlayerLocomotionController _locomotionController;

        public WalkState(StateMachine stateMachine, PlayerDirectionController directionController, AnimationsController animationsController,
            PlayerInputController inputController, PlayerLocomotionController locomotionController)
            : base(stateMachine, directionController, animationsController)
        {
            _inputController = inputController;
            _locomotionController = locomotionController;
        }

        public override void EnterState()
        {
            UpdateAnimation(AnimationStateType.GunWalk);
        }

        public override void UpdateState()
        {
            UpdateDirection();
                        
            if (_inputController.PlayerInputs.Direction == Vector2.zero)
            {
                Emit(PlayerSignal.Stop);
                return;
            }

            UpdateAnimation(AnimationStateType.GunWalk);
        }

        public override void FixedUpdateState()
        {
            Vector2 input = _inputController.PlayerInputs.Direction;

            Vector2 movementDirection = _directionController.GetMovementDirection(input);

            _locomotionController.UpdateMovement(_inputController.PlayerInputs.Direction);
        }
    }

}
