public interface IState
{
    void Enter();
    void Update();
    void FixedUpdate();
    void Exit();
    void OnWeaponHitStart();
    void OnWeaponHitEnd();
    void OnAttackAnimationEnd();
}
