using Game.Core;
using Game.Animations;
using Game.States;

namespace Game.Enemy.States
{
    public class EnemyWalkState : EnemyState
    {
        public EnemyWalkState(StateMachine stateMachine, AnimationsController animationsController, EnemyDirectionController directionController, 
            EnemyTargetingController targetController, EnemyMovementController movementController) 
            : base(stateMachine, animationsController, directionController, targetController, movementController)
        {
        }

        public override void EnterState()
        {
            UpdateAnimation(AnimationStateType.ZombieWalk);
        }

        public override void UpdateState()
        {
            MoveToTarget();
            UpdateMovementDirection();
            UpdateAnimation(AnimationStateType.ZombieWalk);
        }
    }

}
