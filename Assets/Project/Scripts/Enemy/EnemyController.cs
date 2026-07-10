using UnityEngine;
using UnityEngine.AI;

public class EnemyController : MonoBehaviour
{
    private static readonly int SpeedHash = Animator.StringToHash("Speed");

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
    public WeaponHitbox weaponHitbox;
    public float lastAttackTime;
    private CharacterHealth _health;
    private bool isPlayerDetected;
    private bool _isDead;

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
            Debug.LogError($"[{name}] NavMeshAgent not found!", this);
    }

    private void Start()
    {
        startPosition = transform.position;

        if (detection != null)
        {
            detection.OnPlayerEnter += OnPlayerDetected;
            detection.OnPlayerExit += OnPlayerLost;
        }

        if (weaponHitbox != null)
            weaponHitbox.OnHit += HandleWeaponHit;

        _health = GetComponent<CharacterHealth>();
        if (_health != null)
            _health.OnDeath += OnDeath;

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

        if (weaponHitbox != null)
            weaponHitbox.OnHit -= HandleWeaponHit;

        if (_health != null)
            _health.OnDeath -= OnDeath;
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

    private void OnDeath()
    {
        _isDead = true;
    }

    public void Move(Vector3 destination, float speed, float stoppingDistance = -1f)
    {
        if (_isDead) return;

        if (agent != null && agent.isOnNavMesh)
        {
            if (stoppingDistance >= 0f)
                agent.stoppingDistance = stoppingDistance;

            agent.SetDestination(destination);
            agent.speed = speed;
            agent.isStopped = false;
            animator.SetFloat(SpeedHash, agent.velocity.magnitude);
        }
    }

    public void StopMovement()
    {
        if (_isDead) return;

        if (agent != null && agent.isOnNavMesh)
        {
            if (agent.hasPath)
                agent.ResetPath();

            agent.isStopped = true;
            animator.SetFloat(SpeedHash, 0);
        }
    }

    #endregion

    #region Rotation

    public void FaceTarget(Vector3 target)
    {
        if (_isDead) return;

        Vector3 direction = (target - transform.position).normalized;
        direction.y = 0f;

        if (direction != Vector3.zero)
        {
            Quaternion targetRotation = Quaternion.LookRotation(direction);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, data.rotationSpeed * Time.deltaTime);
        }
    }

    #endregion

    #region Weapon Hit

    private void HandleWeaponHit(Collider hit, AttackData attack)
    {
        IDamageable damageable = hit.GetComponentInParent<IDamageable>();
        if (damageable == null)
            return;

        damageable.TakeDamage(DamageInfo.FromAttack(attack, gameObject));
    }

    #endregion
}
