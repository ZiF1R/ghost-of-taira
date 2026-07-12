public interface IAttackState : IState
{
    void OnWeaponHitStart();
    void OnWeaponHitEnd();
    void OnAttackAnimationEnd();
}
