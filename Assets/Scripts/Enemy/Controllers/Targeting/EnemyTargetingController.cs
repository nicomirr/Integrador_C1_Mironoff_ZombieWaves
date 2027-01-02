#nullable enable
using UnityEngine;

namespace Game.Enemy
{
    public class EnemyTargetingController
    {
        private readonly EnemyTargetingControllerDataSo _data;

        private readonly Transform _enemyTransform;

        private GameObject? _target;
        public GameObject? Target => _target;

        public EnemyTargetingController(EnemyTargetingControllerDataSo data, Transform enemyTransform)
        {
            _data = data;
            _enemyTransform = enemyTransform;
        }

        public void DetectTarget()
        {
            if (_target != null) return;

            Collider2D hit = Physics2D.OverlapCircle(_enemyTransform.position, _data.DetectionRadius,
                _data.TargetLayer);

            if(hit == null) return;

            _target = hit.gameObject;
        }

        public Vector2Int GetDirectionToTarget()
        {            
            Vector2 direction = _target.transform.position - _enemyTransform.position;

            return Vector2Int.RoundToInt(direction.normalized);
        }
    }

}
