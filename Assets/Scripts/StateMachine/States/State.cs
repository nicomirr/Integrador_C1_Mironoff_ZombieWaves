using Game.Core;

namespace Game.States
{
    public abstract class State
    {
        private readonly StateMachine _stateMachine;

        protected State(StateMachine stateMachine)
        {
            _stateMachine = stateMachine;
        }

        public virtual void EnterState() { }
        public virtual void FixedUpdateState() { }
        public virtual void UpdateState() { }
        public virtual void ExitState() { }

        protected void Emit(PlayerSignal signal)
        {
            _stateMachine.Fire(signal);
        }
    }

}
