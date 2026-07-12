using UnityEngine;

public class EnemyIdleState : IState
{
    private EnemyController _controller;
    private float _enterTime;
    private int _currentPatrolIndex;
    private bool _isWaiting;
    private float _waitTimer;

    public EnemyIdleState(EnemyController _controller)
    {
        this._controller = _controller;
    }

    public void Enter()
    {
        _enterTime = Time.time;
        _currentPatrolIndex = 0;
        _isWaiting = true;
        _waitTimer = 0f;

        _controller.StopMovement();
    }

    public void Update()
    {
        if (_controller.IsPlayerDetected)
        {
            _controller.StateMachine.ChangeState(EnemyStateMachine.EnemyStateType.Chase);
            return;
        }

        if (_controller.patrolPoints == null || _controller.patrolPoints.Length == 0)
            return;

        Transform targetPoint = _controller.patrolPoints[_currentPatrolIndex];
        if (targetPoint == null) return;

        if (_isWaiting)
        {
            _controller.FaceTarget(targetPoint.position);
            _waitTimer += Time.deltaTime;

            if (_waitTimer >= _controller.data.idleDuration)
            {
                _isWaiting = false;
            }
        }
        else
        {
            _controller.Move(targetPoint.position, _controller.data.chaseSpeed * 0.5f);

            float distance = Vector3.Distance(_controller.transform.position, targetPoint.position);
            if (distance < 0.5f)
            {
                _currentPatrolIndex = (_currentPatrolIndex + 1) % _controller.patrolPoints.Length;
                _isWaiting = true;
                _waitTimer = 0f;
                _controller.StopMovement();
            }
        }
    }

    public void FixedUpdate()
    {
    }

    public void Exit()
    {
        _controller.StopMovement();
    }

    public void OnWeaponHitStart()
    {
    }

    public void OnWeaponHitEnd()
    {
    }

    public void OnAttackAnimationEnd()
    {
    }
}
