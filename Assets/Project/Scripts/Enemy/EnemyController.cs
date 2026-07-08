using UnityEngine;
using UnityEngine.AI;
using EnemyAI.States;

namespace EnemyAI
{
    public class EnemyController : MonoBehaviour
    {
        #region Inspector Fields

        public EnemyData data;
        public Transform playerTransform;
        public Animator animator;
        public Transform[] patrolPoints;

        #endregion

        #region Private Fields

        private EnemyStateMachine stateMachine;
        private Vector3 startPosition;
        private NavMeshAgent agent;
        private EnemyDetection detection;
        private bool isPlayerDetected;

        #endregion

        #region Properties

        public Vector3 StartPosition => startPosition;
        public EnemyStateMachine StateMachine => stateMachine;
        public bool IsPlayerDetected => isPlayerDetected;

        public float DistanceToPlayer
        {
            get
            {
                if (playerTransform == null)
                    return float.MaxValue;

                return Vector3.Distance(transform.position, playerTransform.position);
            }
        }

        #endregion

        #region Unity Lifecycle

        private void Awake()
        {
            if (data == null)
                Debug.LogError($"[{name}] EnemyData is not assigned!", this);

            if (animator == null)
                Debug.LogError($"[{name}] Animator is not assigned!", this);

            agent = GetComponent<NavMeshAgent>();
            detection = GetComponentInChildren<EnemyDetection>();

            if (agent != null)
                agent.updateRotation = false;

            if (agent == null)
                Debug.LogError($"[{name}] Neither NavMeshAgent nor CharacterController found!", this);
        }

        private void Start()
        {
            startPosition = transform.position;

            if (detection != null)
            {
                detection.OnPlayerEnter += OnPlayerDetected;
                detection.OnPlayerExit += OnPlayerLost;
            }

            stateMachine = gameObject.AddComponent<EnemyStateMachine>();

            stateMachine.AddState(EnemyStateMachine.EnemyStateType.Idle, new EnemyIdleState(this));
            stateMachine.AddState(EnemyStateMachine.EnemyStateType.Chase, new EnemyChaseState(this));
            stateMachine.AddState(EnemyStateMachine.EnemyStateType.Attack, new EnemyAttackState(this));
            stateMachine.AddState(EnemyStateMachine.EnemyStateType.Return, new EnemyReturnState(this));

            stateMachine.Initialize(EnemyStateMachine.EnemyStateType.Idle);
        }

        private void OnDestroy()
        {
            if (detection != null)
            {
                detection.OnPlayerEnter -= OnPlayerDetected;
                detection.OnPlayerExit -= OnPlayerLost;
            }
        }

        #endregion

        #region Detection Event Handlers

        private void OnPlayerDetected(Transform player)
        {
            isPlayerDetected = true;
            if (playerTransform == null)
                playerTransform = player;
        }

        private void OnPlayerLost()
        {
            isPlayerDetected = false;
        }

        #endregion

        #region Movement

        public void Move(Vector3 destination, float speed)
        {
            if (agent != null && agent.isOnNavMesh)
            {
                agent.SetDestination(destination);
                agent.speed = speed;
                agent.isStopped = false;
            }
        }

        public void StopMovement()
        {
            if (agent != null && agent.isOnNavMesh)
            {
                if (agent.hasPath)
                    agent.ResetPath();

                agent.isStopped = true;
            }
        }

        #endregion

        #region Rotation

        public void FaceTarget(Vector3 target)
        {
            Vector3 direction = (target - transform.position).normalized;
            direction.y = 0f;

            if (direction != Vector3.zero)
            {
                Quaternion targetRotation = Quaternion.LookRotation(direction);
                transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, data.rotationSpeed * Time.deltaTime);
            }
        }

        #endregion
    }
}
