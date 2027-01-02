using UnityEngine;
using Game.Core;
using Game.Animations;
using Game.States;

namespace Game.Player.States
{
    public sealed class PlayerAttackState : PlayerState
    {
        private readonly PlayerLocomotionController _locomotionController;
        private readonly PlayerCombatController _combatController;

        public PlayerAttackState(StateMachine stateMachine, PlayerInputController inputController, PlayerDirectionController directionController, 
            AnimationsController animationsController, PlayerLocomotionController locomotionController, PlayerCombatController combatController) 
            : base(stateMachine, inputController, directionController, animationsController)
        {
            _locomotionController = locomotionController;
            _combatController = combatController;
        }

        public override void EnterState()
        {
            UpdateAnimation(AnimationStateType.GunAttackRange);
            _combatController.Attack(_directionController.AimDirection);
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
