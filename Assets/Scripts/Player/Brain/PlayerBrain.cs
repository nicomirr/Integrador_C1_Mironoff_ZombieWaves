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
            _stateMachine = new StateMachine();

            CreateStates();
            CreateTransitions();            
            
            _stateMachine.Initialize(typeof(PlayerIdleState));
        }
        
        private void CreateStates()
        {
            AnimationsController animationsController = new AnimationsController(_data.AnimationsData, GetComponentInChildren<Animator>());

            PlayerLocomotionController locomotionController = new PlayerLocomotionController(_data.LocomotionData, GetComponent<Rigidbody2D>());
            PlayerDirectionController directionController = new PlayerDirectionController(_data.DirectionData, this.transform);
            PlayerCombatController combatController = new PlayerCombatController(_data.CombatData, GetComponentInChildren<LineRenderer>());

            PlayerIdleState idleState = new PlayerIdleState(_stateMachine, _inputController, directionController, animationsController, locomotionController);
            WalkState walkState = new WalkState(_stateMachine, _inputController, directionController, animationsController, locomotionController);
            PlayerAimState aimState = new PlayerAimState(_stateMachine, _inputController, directionController, animationsController, locomotionController,
                combatController);
            PlayerAttackState attackState = new PlayerAttackState(_stateMachine, _inputController, directionController, animationsController, locomotionController,
                combatController);
            PlayerRunState runState = new PlayerRunState(_stateMachine, _inputController, directionController, animationsController, locomotionController);

            _stateMachine.AddState(idleState);
            _stateMachine.AddState(walkState);
            _stateMachine.AddState(aimState);
            _stateMachine.AddState(attackState);
            _stateMachine.AddState(runState);            
        }

        private void CreateTransitions()
        {
            _stateMachine.AddTransition(typeof(PlayerIdleState), Signal.Walk, typeof(WalkState));
            _stateMachine.AddTransition(typeof(PlayerIdleState), Signal.AimHeld, typeof(PlayerAimState));

            _stateMachine.AddTransition(typeof(WalkState), Signal.Stop, typeof(PlayerIdleState));
            _stateMachine.AddTransition(typeof(WalkState), Signal.AimHeld, typeof(PlayerAimState));
            _stateMachine.AddTransition(typeof(WalkState), Signal.RunHeld, typeof(PlayerRunState));

            _stateMachine.AddTransition(typeof(PlayerAimState), Signal.AimReleased, typeof(PlayerIdleState));
            _stateMachine.AddTransition(typeof(PlayerAimState), Signal.Attack, typeof(PlayerAttackState));

            _stateMachine.AddTransition(typeof(PlayerAttackState), Signal.AimHeld, typeof(PlayerAimState));
            _stateMachine.AddTransition(typeof(PlayerAttackState), Signal.AimReleased, typeof(PlayerIdleState));

            _stateMachine.AddTransition(typeof(PlayerRunState), Signal.Stop, typeof(PlayerIdleState));
            _stateMachine.AddTransition(typeof(PlayerRunState), Signal.RunReleased, typeof(WalkState));
            _stateMachine.AddTransition(typeof(PlayerRunState), Signal.AimHeld, typeof(PlayerAimState));

        }
    }
}
