using UnityEngine;

public class EnemyAttackState : IState
{
    private EnemyController _controller;
    private bool _attackAnimationEnded;
    private float _stateStartTime;

    public EnemyAttackState(EnemyController controller)
    {
        this._controller = controller;
    }

    public void Enter()
    {
        _attackAnimationEnded = false;
        _stateStartTime = Time.time;
        _controller.StopMovement();

        _controller.FaceTarget(_controller.playerTransform != null
            ? _controller.playerTransform.position
            : _controller.transform.position + _controller.transform.forward);

        if (_controller.animator != null)
            _controller.animator.SetTrigger(_controller.data.attackAnimationTrigger);
    }

    public void Update()
    {
        if (_controller.playerTransform == null)
        {
            _controller.StateMachine.ChangeState(EnemyStateMachine.EnemyStateType.Chase);
            return;
        }

        _controller.FaceTarget(_controller.playerTransform.position);

        if (!_attackAnimationEnded && Time.time - _stateStartTime >= _controller.data.attackDuration)
        {
            _attackAnimationEnded = true;
        }

        if (_attackAnimationEnded)
        {
            _controller.StateMachine.ChangeState(EnemyStateMachine.EnemyStateType.Chase);
        }
    }

    public void FixedUpdate()
    {
    }

    public void Exit()
    {
        OnWeaponHitEnd();
        ResetAnimatorTrigger();
        _controller.lastAttackTime = Time.time;
    }

    public void OnAttackAnimationStart()
    {
        _attackAnimationEnded = false;
    }

    public void OnWeaponHitStart()
    {
        if (_controller.weaponHitbox != null && _controller.data.weapon != null && _controller.data.weapon.LightAttack != null)
            _controller.weaponHitbox.BeginSwing(_controller.data.weapon.LightAttack);
    }

    public void OnWeaponHitEnd()
    {
        if (_controller.weaponHitbox != null)
            _controller.weaponHitbox.EndSwing();
    }

    public void OnAttackAnimationEnd()
    {
        _attackAnimationEnded = true;
        ResetAnimatorTrigger();
    }

    public void ResetAnimatorTrigger()
    {
        if (_controller.animator != null)
            _controller.animator.ResetTrigger(_controller.data.attackAnimationTrigger);
    }
}
