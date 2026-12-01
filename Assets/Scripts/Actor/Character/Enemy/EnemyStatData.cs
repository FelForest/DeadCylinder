using UnityEngine;

[CreateAssetMenu(fileName = "EnemyStatData", menuName = "Data/EnemyStat")]
public class EnemyStatData : ScriptableObject
{
    [Header("Stats")]
    
    [Header("Health")]
    [field: SerializeField] public int MaxHealth { get; private set; }

    [Header("Movement")]
    [field: SerializeField] public float MoveDistance { get; private set; }
    [field: SerializeField] public float MoveSpeed { get; private set; }

    [Header("Etc")]
    [field: SerializeField] public Vector2Int GoldDropRange { get; private set; }
    [field: SerializeField] public int SpawnCost { get; private set; }
}
