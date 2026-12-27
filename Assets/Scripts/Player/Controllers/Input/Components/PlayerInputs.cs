using UnityEngine;
using UnityEngine.InputSystem;

namespace Game.Player
{
    public class PlayerInputs
    {
        private readonly GameControls _playerControls;

        private InputAction _moveAction;
      
        public Vector2 Direction => _moveAction.ReadValue<Vector2>().normalized;

        public PlayerInputs()
        {
            _playerControls = new GameControls();

            EnablePlayerInputs();
        }

        private void EnablePlayerInputs()
        {
            _moveAction = _playerControls.Player.Movement;

            _playerControls.Player.Enable();
        }
        public void ReenablePlayerInputs()
        {
            _playerControls.Player.Enable();
        }

        public void DisablePlayerInputs()
        {
            _playerControls.Player.Disable();
        }

        public void Deinitialize()
        {
            _playerControls.Player.Disable();
            _playerControls.Dispose();
        }

    }

}
