using UnityEngine;
using Game.Core;
using Game.Animations;
using Game.States;

namespace Game.Player.States
{
    public class AttackState : PlayerState
    {
        private readonly PlayerLocomotionController _locomotionController;

        public AttackState(StateMachine stateMachine, PlayerInputController inputController, PlayerDirectionController directionController, 
            AnimationsController animationsController, PlayerLocomotionController locomotionController) 
            : base(stateMachine, inputController, directionController, animationsController)
        {
            _locomotionController = locomotionController;
        }

        public override void EnterState()
        {
            UpdateAnimation(Core.AnimationStateType.GunAttackRange);
        }

        public override void UpdateState()
        {
            if (!AnimationFinished)
                return;

            if (_inputController.PlayerInputs.AimHeld)
                Emit(PlayerSignal.AimHeld);
            else
                Emit(PlayerSignal.AimReleased);
        }

        public override void FixedUpdateState()
        {
            _locomotionController.UpdateMovement(Vector2.zero, false);
        }
    }

}
