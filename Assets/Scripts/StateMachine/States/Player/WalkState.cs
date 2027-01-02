using UnityEngine;
using Game.Animations;
using Game.Core;
using Game.States;

namespace Game.Player.States
{
    public sealed class WalkState : PlayerState
    {
        private readonly PlayerLocomotionController _locomotionController;

        public WalkState(StateMachine stateMachine, PlayerInputController inputController, PlayerDirectionController directionController, 
            AnimationsController animationsController, PlayerLocomotionController locomotionController)
            : base(stateMachine, inputController, directionController, animationsController)
        {
            _locomotionController = locomotionController;
        }

        public override void EnterState()
        {
            UpdateAnimation(AnimationStateType.GunWalk);
        }

        public override void UpdateState()
        {
            UpdateMovementDirection();
                        
            if (_inputController.PlayerInputs.Direction == Vector2.zero)
            {
                Emit(PlayerSignal.Stop);
                return;
            }

            if (_inputController.PlayerInputs.AimHeld)
            {
                Emit(PlayerSignal.AimHeld);
                return;
            }

            if (_inputController.PlayerInputs.RunHeld)
            {
                Emit(PlayerSignal.RunHeld);
                return;
            }

            UpdateAnimation(AnimationStateType.GunWalk);
        }

        public override void FixedUpdateState()
        {
            _locomotionController.UpdateMovement(_inputController.PlayerInputs.Direction, false);
        }
    }

}
