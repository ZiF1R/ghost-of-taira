using UnityEngine;
using UnityEngine.AI;

public class EnemyController : MonoBehaviour
{
    private static readonly int SpeedHash = Animator.StringToHash("Speed");

    #region Inspector Fields

    public EnemyData data;
    public Transform playerTransform;
    public Animator animator;
    public Canvas enemyUi;
    public Transform[] patrolPoints;

    #endregion

    public WeaponHitbox weaponHitbox;
    public float lastAttackTime;
	

    #region Private Fields

    private EnemyStateMachine _stateMachine;
    private Vector3 _startPosition;
    private NavMeshAgent _agent;
    private EnemyDetection _detection;
    private CharacterHealth _health;
    private bool _isPlayerDetected;
    private bool _isDead;

    #endregion

    #region Properties

    public Vector3 StartPosition => _startPosition;
    public EnemyStateMachine StateMachine => _stateMachine;
    public bool IsPlayerDetected => _isPlayerDetected;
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

        _agent = GetComponent<NavMeshAgent>();
        _detection = GetComponentInChildren<EnemyDetection>();

        if (_agent != null)
            _agent.updateRotation = false;

        if (_agent == null)
            Debug.LogError($"[{name}] NavMeshAgent not found!", this);
    }

    private void Start()
    {
        _startPosition = transform.position;

        if (_detection != null)
        {
            _detection.OnPlayerEnter += OnPlayerDetected;
            _detection.OnPlayerExit += OnPlayerLost;
        }

        if (weaponHitbox != null)
            weaponHitbox.OnHit += HandleWeaponHit;

        _health = GetComponent<CharacterHealth>();
        if (_health != null)
            _health.OnDeath += OnDeath;

        _stateMachine = gameObject.AddComponent<EnemyStateMachine>();

        _stateMachine.AddState(EnemyStateMachine.EnemyStateType.Idle, new EnemyIdleState(this));
        _stateMachine.AddState(EnemyStateMachine.EnemyStateType.Chase, new EnemyChaseState(this));
        _stateMachine.AddState(EnemyStateMachine.EnemyStateType.Attack, new EnemyAttackState(this));
        _stateMachine.AddState(EnemyStateMachine.EnemyStateType.Return, new EnemyReturnState(this));

        _stateMachine.Initialize(EnemyStateMachine.EnemyStateType.Idle);
    }

    private void OnDestroy()
    {
        if (_detection != null)
        {
            _detection.OnPlayerEnter -= OnPlayerDetected;
            _detection.OnPlayerExit -= OnPlayerLost;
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
        _isPlayerDetected = true;
        if (playerTransform == null)
            playerTransform = player;
    }

    private void OnPlayerLost()
    {
        _isPlayerDetected = false;
    }

    #endregion

    #region Movement

    private void OnDeath()
    {
        _isDead = true;
		enemyUi.enabled = false;
    }

    public void Move(Vector3 destination, float speed, float stoppingDistance = -1f)
    {
        if (_isDead) return;

        if (_agent != null && _agent.isOnNavMesh)
        {
            if (stoppingDistance >= 0f)
                _agent.stoppingDistance = stoppingDistance;

            _agent.SetDestination(destination);
            _agent.speed = speed;
            _agent.isStopped = false;
            animator.SetFloat(SpeedHash, _agent.velocity.magnitude);
        }
    }

    public void StopMovement()
    {
        if (_isDead) return;

        if (_agent != null && _agent.isOnNavMesh)
        {
            if (_agent.hasPath)
                _agent.ResetPath();

            _agent.isStopped = true;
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
