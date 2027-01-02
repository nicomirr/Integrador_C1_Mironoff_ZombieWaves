using UnityEngine;
using Game.Core;
using Game.Animations;
using Game.States;

namespace Game.Player.States
{
    public sealed class PlayerAimState : PlayerState
    {
        private readonly PlayerLocomotionController _locomotionController;
        private readonly PlayerCombatController _combatController;

        public PlayerAimState(StateMachine stateMachine, PlayerInputController inputController, PlayerDirectionController directionController, 
            AnimationsController animationsController, PlayerLocomotionController locomotionController, PlayerCombatController combatController) 
            : base(stateMachine, inputController, directionController, animationsController)
        {
            _locomotionController = locomotionController;
            _combatController = combatController;
        }

        public override void EnterState()
        {
            UpdateAnimation(AnimationStateType.GunAim);
        }

        public override void UpdateState()
        {
            UpdateAimDirection();
            _combatController.UpdateAimLine(_directionController.AimDirection);

            if (_inputController.PlayerInputs.AimReleased)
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

        public override void ExitState()
        {
            _combatController.HideAimLine();
        }
    }
}
