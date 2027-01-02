using UnityEngine;
using UnityEngine.AI;

namespace Game.Enemy
{
    public class EnemyMovementController
    {
        protected readonly NavMeshAgent _agent;

        public EnemyMovementController(NavMeshAgent agent)
        {
            _agent = agent;
        }

        public void SetDestination(Transform target)
        {
            _agent.SetDestination(target.position);
        }
    }
}
