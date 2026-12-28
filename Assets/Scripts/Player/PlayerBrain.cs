using UnityEngine;
using Game.Core;
using Game.Data;
using Game.Animations;
using Game.States;
using Game.Player.States;

namespace Game.Player.Brain
{
    [RequireComponent(typeof(Rigidbody2D))]
    public class PlayerBrain : MonoBehaviour
    {
        [SerializeField] private PlayerBrainDataSo _data;

        private StateMachine _stateMachine;
        private PlayerInputController _inputController;

        private void Awake()
        {
            _inputController = new PlayerInputController();
            InitializeStateMachine();
        }

        private void OnEnable()
        {
            _inputController.PlayerInputs.ReenablePlayerInputs();
        }

        private void FixedUpdate()
        {
            _stateMachine.FixedTick();
        }

        private void Update()
        {
            _stateMachine.Tick();
        }
      
        private void OnDisable()
        {
            _inputController.PlayerInputs.DisablePlayerInputs();
        }

        private void OnDestroy()
        {
            _inputController.PlayerInputs.Deinitialize();
        }

        private void InitializeStateMachine()
        {
            AnimationsController animationsController = new AnimationsController(_data.AnimationsData, GetComponentInChildren<Animator>());

            PlayerLocomotionController locomotionController = new PlayerLocomotionController(_data.LocomotionData, GetComponent<Rigidbody2D>());
            PlayerDirectionController directionController = new PlayerDirectionController(_data.DirectionData, this.transform);

            _stateMachine = new StateMachine();

            IdleState idleState = new IdleState(_stateMachine, _inputController, directionController, animationsController, locomotionController);
            WalkState walkState = new WalkState(_stateMachine, _inputController, directionController, animationsController, locomotionController);
            AimState aimState = new AimState(_stateMachine, _inputController, directionController, animationsController, locomotionController);

            _stateMachine.AddState(idleState);
            _stateMachine.AddState(walkState);
            _stateMachine.AddState(aimState);
            
            _stateMachine.AddTransition(typeof(IdleState), PlayerSignal.Walk, typeof(WalkState));
            _stateMachine.AddTransition(typeof(WalkState), PlayerSignal.Stop, typeof(IdleState));
            _stateMachine.AddTransition(typeof(IdleState), PlayerSignal.AimHeld, typeof(AimState));
            _stateMachine.AddTransition(typeof(WalkState), PlayerSignal.AimHeld, typeof(AimState));
            _stateMachine.AddTransition(typeof(AimState), PlayerSignal.AimReleased, typeof(IdleState));
            
            _stateMachine.Initialize(typeof(IdleState));
        }
    }
}
