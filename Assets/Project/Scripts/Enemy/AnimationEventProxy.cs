using UnityEngine;

public class AnimationEventProxy : MonoBehaviour
{
    private EnemyController _controller;

    void Awake()
    {
        _controller = GetComponentInParent<EnemyController>();
    }

    public void StartAttackAnimation()
    {
        if (_controller != null)
            (_controller.StateMachine.CurrentState as EnemyAttackState)?.OnAttackAnimationStart();
    }

    public void OnWeaponHitStart()
    {
        if (_controller != null)
            (_controller.StateMachine.CurrentState as EnemyAttackState)?.OnWeaponHitStart();
    }

    public void OnWeaponHitEnd()
    {
        if (_controller != null)
            (_controller.StateMachine.CurrentState as EnemyAttackState)?.OnWeaponHitEnd();
    }

    public void EndAttackAnimation()
    {
        if (_controller != null)
            (_controller.StateMachine.CurrentState as EnemyAttackState)?.OnAttackAnimationEnd();
    }
}
