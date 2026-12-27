namespace Game.Player
{
    public class PlayerInputController
    {
        private PlayerInputs _playerInputs;
        public PlayerInputs PlayerInputs => _playerInputs;

        public PlayerInputController()
        {
            _playerInputs = new PlayerInputs();
        }
    }
}
