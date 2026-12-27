using System;
using System.Collections.Generic;
using Game.Core;

namespace Game.States
{
    public class StateMachine
    {
        private readonly Dictionary<Type, State> _states = new();
        private readonly Dictionary<(Type, PlayerSignal), Type> _transitions = new();

        private State _currentState;

        public void Initialize(Type initialState)
        {
            if(_currentState != null)
                throw new InvalidOperationException("La máquina de estados ya está inicializada.");

            ChangeState(initialState);
        }

        public void FixedTick()
        {
            _currentState.FixedUpdateState();
        }

        public void Tick()
        {
            _currentState.UpdateState();
        }

        public void Fire(PlayerSignal signal)
        {
            (Type,PlayerSignal) key = (_currentState.GetType(), signal);

            if(_transitions.TryGetValue(key, out Type nextState))
                ChangeState(nextState);
        }

        private void ChangeState(Type stateType)
        {
            State nextState = _states[stateType];

            _currentState?.ExitState();
            _currentState = nextState;
            _currentState.EnterState();
        }

        public void AddState(State state)
        {
            _states.Add(state.GetType(), state);             
        }

        public void AddTransition(Type fromState, PlayerSignal signal, Type toState)
        {
            _transitions.Add((fromState, signal), toState);
        }


    }
}
