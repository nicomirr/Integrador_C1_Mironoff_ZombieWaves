using UnityEngine;
using Game.Core;
using Game.Animations;
using Game.States;

namespace Game.Player.States
{
    public sealed class PlayerRunState : PlayerState
    {
        private readonly PlayerLocomotionController _locomotionController;

        public PlayerRunState(StateMachine stateMachine, PlayerInputController inputController, PlayerDirectionController directionController, 
            AnimationsController animationsController, PlayerLocomotionController locomotionController) 
            : base(stateMachine, inputController, directionController, animationsController)
        {
            _locomotionController = locomotionController;
        }

        public override void EnterState()
        {
            UpdateAnimation(AnimationStateType.GunRun);
        }

        public override void UpdateState()
        {
            UpdateMovementDirection();

            if (_inputController.PlayerInputs.Direction == Vector2.zero)
            {
                Emit(PlayerSignal.Stop);
                return;
            }

            if (_inputController.PlayerInputs.RunReleased)
            {
                Emit(PlayerSignal.RunReleased);
                return;
            }

            if (_inputController.PlayerInputs.AimHeld)
            {
                Emit(PlayerSignal.AimHeld);
                return;
            }

            UpdateAnimation(AnimationStateType.GunRun);
        }

        public override void FixedUpdateState()
        {
            _locomotionController.UpdateMovement(_inputController.PlayerInputs.Direction, true);
        }
    }

}

