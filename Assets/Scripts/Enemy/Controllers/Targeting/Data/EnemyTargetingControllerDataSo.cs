using UnityEngine;

[CreateAssetMenu(fileName = "EnemyTargetingControllerDataSo", menuName = "Scriptable Objects/EnemyTargetingControllerDataSo")]
public class EnemyTargetingControllerDataSo : ScriptableObject
{
    [SerializeField] private LayerMask _targetLayer;
    public LayerMask TargetLayer => _targetLayer;

    [SerializeField] private float _detectionRadius;
    public float DetectionRadius => _detectionRadius;
}
