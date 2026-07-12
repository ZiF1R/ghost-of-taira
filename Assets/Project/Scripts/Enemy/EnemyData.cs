using UnityEngine;

[CreateAssetMenu(fileName = "NewEnemyData", menuName = "EnemyAI/Enemy Data")]
public class EnemyData : ScriptableObject
{
    [Header("Detection")]
    public float detectionRange = 8f;
    public float loseDistance = 12f;

    [Header("Combat")]
    public WeaponData weapon;
    public float attackRange = 2f;
    public float attackDuration = 2.5f;
    public float attackCooldown = 1.5f;
    public string attackAnimationTrigger = "Attack";

    [Header("Movement")]
    public float chaseSpeed = 3.5f;
    public float rotationSpeed = 5f;

    [Header("Patrol")]
    public float idleDuration = 3f;
    public float returnCompleteDistance = 0.5f;
}
