using UnityEngine;
using UnityEngine.AI;
using Game.Core;
using Game.Data;
using Game.Animations;
using Game.Enemy.States;
using Game.States;

namespace Game.Enemy
{
    public class EnemyBrain : MonoBehaviour
    {
        [SerializeField] private EnemyBrainDataSo _data;

        private StateMachine _stateMachine;

        private void Awake()
        {
            InitializeStateMachine();
        }

        private void FixedUpdate()
        {
            _stateMachine.FixedTick();
        }

        private void Update()
        {
            _stateMachine.Tick();
        }

        private void InitializeStateMachine()
        {
            _stateMachine = new StateMachine();

            CreateStates();
            CreateTransitions();

            _stateMachine.Initialize(typeof(EnemyIdleState));
        }

        private void CreateStates()
        {
            AnimationsController animationsController = new AnimationsController(_data.AnimationsData, GetComponentInChildren<Animator>());
            EnemyDirectionController directionController = new EnemyDirectionController(_data.DirectionData);
            EnemyTargetingController targetingController = new EnemyTargetingController(_data.TargetingData, this.transform);
            EnemyMovementController movementController = new EnemyMovementController(GetComponent<NavMeshAgent>());

            EnemyIdleState idleState = new EnemyIdleState(_stateMachine, animationsController, directionController, 
                targetingController, movementController);

            EnemyWalkState walkState = new EnemyWalkState(_stateMachine, animationsController, directionController,
                targetingController, movementController);

            _stateMachine.AddState(idleState);
        }

        private void CreateTransitions()
        {
            _stateMachine.AddTransition(typeof(EnemyIdleState), Signal.Walk, typeof(EnemyWalkState));
        }
        
    }

}

