using UnityEngine;

namespace EnemyAI
{
    [CreateAssetMenu(fileName = "NewEnemyData", menuName = "EnemyAI/Enemy Data")]
    public class EnemyData : ScriptableObject
    {
        [Header("Detection")]
        public float detectionRange = 8f;
        public float loseDistance = 12f;

        [Header("Combat")]
        public float attackRange = 2f;
        public float attackCooldown = 1.5f;
        public float attackDamage = 20f;
        public float attackWindUp = 0.3f;
        public float attackRecovery = 0.5f;
        public string attackAnimationTrigger = "Attack";

        [Header("Movement")]
        public float chaseSpeed = 3.5f;
        public float rotationSpeed = 5f;

        [Header("Patrol")]
        public float idleDuration = 3f;
    }
}
