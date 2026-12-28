using UnityEngine;
using Game.Core;
using Game.Animations;
using Game.States;

namespace Game.Player.States
{
    public class AimState : PlayerState
    {
        private readonly PlayerLocomotionController _locomotionController;

        public AimState(StateMachine stateMachine, PlayerInputController inputController, PlayerDirectionController directionController, 
            AnimationsController animationsController, PlayerLocomotionController locomotionController) 
            : base(stateMachine, inputController, directionController, animationsController)
        {
            _locomotionController = locomotionController;
        }

        public override void EnterState()
        {
            UpdateAnimation(AnimationStateType.GunAim);
        }

        public override void UpdateState()
        {
            UpdateAimDirection();

            if(_inputController.PlayerInputs.AimReleased)
            {
                Emit(PlayerSignal.AimReleased);
                return;
            }

            if(_inputController.PlayerInputs.AttackPressed)
            {
                Emit(PlayerSignal.Attack);
                return;
            }

            UpdateAnimation(AnimationStateType.GunAim);
        }

        public override void FixedUpdateState()
        {
            _locomotionController.UpdateMovement(Vector2.zero, false);
        }
    }
}
