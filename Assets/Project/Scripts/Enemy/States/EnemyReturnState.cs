using UnityEngine;

public class EnemyReturnState : IState
{
    private EnemyController _controller;

    public EnemyReturnState(EnemyController _controller)
    {
        this._controller = _controller;
    }

    public void Enter()
    {
    }

    public void Update()
    {
        if (_controller.IsPlayerDetected && _controller.DistanceToPlayer < _controller.data.detectionRange)
        {
            _controller.StateMachine.ChangeState(EnemyStateMachine.EnemyStateType.Chase);
            return;
        }

        _controller.Move(_controller.StartPosition, _controller.data.chaseSpeed);
        _controller.FaceTarget(_controller.StartPosition);

        float distanceToStart = Vector3.Distance(_controller.transform.position, _controller.StartPosition);
        if (distanceToStart < _controller.data.returnCompleteDistance)
        {
            _controller.StateMachine.ChangeState(EnemyStateMachine.EnemyStateType.Idle);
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
