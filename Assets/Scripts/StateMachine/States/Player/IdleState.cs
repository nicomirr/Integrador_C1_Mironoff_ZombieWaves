using Game.Animations;
using Game.Core;
using Game.States;
using UnityEngine;
using UnityEngine.InputSystem.XInput;

namespace Game.Player.States
{
    public sealed class IdleState : PlayerState
    {
        private readonly PlayerInputController _inputController;
        private readonly PlayerLocomotionController _locomotionController;

        public IdleState(StateMachine stateMachine, PlayerDirectionController directionController, AnimationsController animationsController, 
            PlayerInputController inputController, PlayerLocomotionController locomotionController) 
            : base(stateMachine, directionController, animationsController)
        {
            _inputController = inputController;
            _locomotionController = locomotionController;
        }

        public override void EnterState()
        {
            //encontrar la manera de generalizar esto
            //no tiene que haber un estado por cada item (¿o si?)
            UpdateAnimation(AnimationStateType.GunIdle);
        }

        public override void UpdateState()
        {
            UpdateDirection();

            if (_inputController.PlayerInputs.Direction != Vector2.zero)
            {
                Emit(PlayerSignal.Move);
                return;
            }

            UpdateAnimation(AnimationStateType.GunIdle);
        }

        public override void FixedUpdateState()
        {
            _locomotionController.UpdateMovement(Vector2.zero);
        }
    }

}
