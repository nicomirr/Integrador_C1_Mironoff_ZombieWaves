using UnityEngine;
using UnityEngine.AI;

namespace Game.Enemy
{
    public class EnemyMovementController
    {
        private readonly NavMeshAgent _agent;
        public Vector2Int AgentDirection => Vector2Int.RoundToInt(_agent.velocity.normalized);

        public EnemyMovementController(NavMeshAgent agent)
        {
            _agent = agent;
            _agent.updateRotation = false;
            _agent.updateUpAxis = false;
        }

        public void SetDestination(Transform target)
        {
            _agent.SetDestination(target.position);
        }
    }
}
