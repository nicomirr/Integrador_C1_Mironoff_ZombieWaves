using UnityEngine;
using Game.Core;
using Game.Animations;
using Game.States;

namespace Game.Player.States
{
    public sealed class PlayerIdleState : PlayerState
    {
        private readonly PlayerLocomotionController _locomotionController;

        public PlayerIdleState(StateMachine stateMachine, PlayerInputController inputController, PlayerDirectionController directionController, 
            AnimationsController animationsController, PlayerLocomotionController locomotionController) 
            : base(stateMachine, inputController, directionController, animationsController)
        {
            _locomotionController = locomotionController;
        }

        public override void EnterState()
        {
            //encontrar la manera de generalizar esto
            //no tiene que haber un estado por cada item (¿o si?)
            //un string quizas, que se arme con el currentweapon
            UpdateAnimation(AnimationStateType.GunIdle);
        }

        public override void UpdateState()
        {
            UpdateMovementDirection();

            if (_inputController.PlayerInputs.Direction != Vector2.zero)
            {
                Emit(PlayerSignal.Walk);
                return;
            }

            if(_inputController.PlayerInputs.AimHeld)
            {
                Emit(PlayerSignal.AimHeld);
                return;
            }

            UpdateAnimation(AnimationStateType.GunIdle);
        }

        public override void FixedUpdateState()
        {
            _locomotionController.UpdateMovement(Vector2.zero, false);
        }
    }

}
