using UnityEngine;

public class EnemyChaseState : IState
{
    private EnemyController controller;
    private float attackRange;

    public EnemyChaseState(EnemyController controller)
    {
        this.controller = controller;
        attackRange = controller.data.attackRange;
    }

    private bool CanAttack()
    {
        return Time.time - controller.lastAttackTime >= controller.data.attackCooldown;
    }

    public void Enter()
    {
    }

    public void Update()
    {
        if (!controller.IsPlayerDetected || controller.playerTransform == null)
        {
            controller.StateMachine.ChangeState(EnemyStateMachine.EnemyStateType.Return);
            return;
        }

        float distanceToPlayer = controller.DistanceToPlayer;

        if (distanceToPlayer <= attackRange && CanAttack())
        {
            controller.StateMachine.ChangeState(EnemyStateMachine.EnemyStateType.Attack);
            return;
        }

        if (distanceToPlayer >= controller.data.loseDistance)
        {
            controller.StateMachine.ChangeState(EnemyStateMachine.EnemyStateType.Return);
            return;
        }

        controller.Move(controller.playerTransform.position, controller.data.chaseSpeed, attackRange);
        controller.FaceTarget(controller.playerTransform.position);
    }

    public void FixedUpdate()
    {
    }

    public void Exit()
    {
        controller.StopMovement();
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
