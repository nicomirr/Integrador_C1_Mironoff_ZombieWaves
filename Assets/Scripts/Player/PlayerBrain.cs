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
            
            _stateMachine.Initialize(typeof(IdleState));
        }
        
        private void CreateStates()
        {
            AnimationsController animationsController = new AnimationsController(_data.AnimationsData, GetComponentInChildren<Animator>());

            PlayerLocomotionController locomotionController = new PlayerLocomotionController(_data.LocomotionData, GetComponent<Rigidbody2D>());
            PlayerDirectionController directionController = new PlayerDirectionController(_data.DirectionData, this.transform);
            PlayerCombatController combatController = new PlayerCombatController(_data.CombatData, GetComponentInChildren<LineRenderer>());

            IdleState idleState = new IdleState(_stateMachine, _inputController, directionController, animationsController, locomotionController);
            WalkState walkState = new WalkState(_stateMachine, _inputController, directionController, animationsController, locomotionController);
            AimState aimState = new AimState(_stateMachine, _inputController, directionController, animationsController, locomotionController,
                combatController);
            AttackState attackState = new AttackState(_stateMachine, _inputController, directionController, animationsController, locomotionController,
                combatController);
            RunState runState = new RunState(_stateMachine, _inputController, directionController, animationsController, locomotionController);

            _stateMachine.AddState(idleState);
            _stateMachine.AddState(walkState);
            _stateMachine.AddState(aimState);
            _stateMachine.AddState(attackState);
            _stateMachine.AddState(runState);            
        }

        private void CreateTransitions()
        {
            _stateMachine.AddTransition(typeof(IdleState), PlayerSignal.Walk, typeof(WalkState));
            _stateMachine.AddTransition(typeof(IdleState), PlayerSignal.AimHeld, typeof(AimState));

            _stateMachine.AddTransition(typeof(WalkState), PlayerSignal.Stop, typeof(IdleState));
            _stateMachine.AddTransition(typeof(WalkState), PlayerSignal.AimHeld, typeof(AimState));
            _stateMachine.AddTransition(typeof(WalkState), PlayerSignal.RunHeld, typeof(RunState));

            _stateMachine.AddTransition(typeof(AimState), PlayerSignal.AimReleased, typeof(IdleState));
            _stateMachine.AddTransition(typeof(AimState), PlayerSignal.Attack, typeof(AttackState));

            _stateMachine.AddTransition(typeof(AttackState), PlayerSignal.AimHeld, typeof(AimState));
            _stateMachine.AddTransition(typeof(AttackState), PlayerSignal.AimReleased, typeof(IdleState));

            _stateMachine.AddTransition(typeof(RunState), PlayerSignal.Stop, typeof(IdleState));
            _stateMachine.AddTransition(typeof(RunState), PlayerSignal.RunReleased, typeof(WalkState));
            _stateMachine.AddTransition(typeof(RunState), PlayerSignal.AimHeld, typeof(AimState));

        }
    }
}
