using Game.Core;
using Game.Animations;
using Game.States;

namespace Game.Enemy.States
{
    public sealed class EnemyIdleState : EnemyState
    {
        public EnemyIdleState(StateMachine stateMachine, AnimationsController animationsController, EnemyDirectionController directionController,
            EnemyTargetingController targetingController) 
            : base(stateMachine, animationsController, directionController, targetingController)
        {
        }

        public override void EnterState()
        {
            UpdateAnimation(AnimationStateType.ZombieIdle);            
        }

        public override void UpdateState()
        {
            UpdateMovementDirection();
        }
    }

}
