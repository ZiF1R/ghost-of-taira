using UnityEngine;

public class EnemyChaseState : IState
{
    private EnemyController _controller;
    private float _attackRange;

    public EnemyChaseState(EnemyController _controller)
    {
        this._controller = _controller;
        _attackRange = _controller.data.attackRange;
    }

    private bool CanAttack()
    {
        return Time.time - _controller.lastAttackTime >= _controller.data.attackCooldown;
    }

    public void Enter()
    {
    }

    public void Update()
    {
        if (!_controller.IsPlayerDetected || _controller.playerTransform == null)
        {
            _controller.StateMachine.ChangeState(EnemyStateMachine.EnemyStateType.Return);
            return;
        }

        float distanceToPlayer = _controller.DistanceToPlayer;

        if (distanceToPlayer <= _attackRange && CanAttack())
        {
            _controller.StateMachine.ChangeState(EnemyStateMachine.EnemyStateType.Attack);
            return;
        }

        if (distanceToPlayer >= _controller.data.loseDistance)
        {
            _controller.StateMachine.ChangeState(EnemyStateMachine.EnemyStateType.Return);
            return;
        }

        _controller.Move(_controller.playerTransform.position, _controller.data.chaseSpeed, _attackRange);
        _controller.FaceTarget(_controller.playerTransform.position);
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
