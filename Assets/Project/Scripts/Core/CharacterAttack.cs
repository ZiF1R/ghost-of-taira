using System;
using UnityEngine;

public class CharacterAttack : MonoBehaviour
{
	[SerializeField] private CharacterCombatState _state;
	[SerializeField] private CharacterAnimations _animator;
	[SerializeField] private CharacterStamina _stamina;
	[SerializeField] private WeaponHitbox _hitbox;
	[SerializeField] private WeaponData _weapon;

	private AttackData _activeAttack;

	void Start()
	{
		_hitbox.OnHit += HandleWeaponHit;
	}

	void OnDestroy()
	{
		_hitbox.OnHit -= HandleWeaponHit;
	}

	public void TryLightAttack()
	{
		if (!_state.CanAttack || _weapon == null || _weapon.LightAttack == null)
			return;

		TryStartAttack(_weapon.LightAttack, _animator.TriggerLightAttack);
	}

	public void TryHeavyAttack()
	{
		if (!_state.CanHeavyAttack || _weapon == null || _weapon.HeavyAttack == null)
			return;

		TryStartAttack(_weapon.HeavyAttack, _animator.TriggerHeavyAttack);
	}

	public void TryInitiate() => TryLightAttack();

	void TryStartAttack(AttackData attack, Action triggerAnimation)
	{
		if (!_stamina.TrySpend(attack.StaminaAction))
			return;

		_activeAttack = attack;
		triggerAnimation();
	}

	public void CancelActiveAttack()
	{
		_hitbox.EndSwing();
		_state.EndAttack();
		_state.EndHeavyAttack();
		_activeAttack = null;
	}

	// Animation Events — имена сохранены для уже настроенного аниматора
	public void StartAttackAnimation() => OnAttackStart();
	public void OnWeaponHitStart() => OnHitStart();
	public void OnWeaponHitEnd() => OnHitEnd();
	public void EndAttackAnimation() => OnAttackEnd();

	public void OnAttackStart()
	{
		if (_activeAttack == null)
			return;

		if (_activeAttack.IsHeavy)
			_state.StartHeavyAttack();
		else
			_state.StartAttack();
	}

	public void OnHitStart()
	{
		if (_activeAttack != null)
			_hitbox.BeginSwing(_activeAttack);
	}

	public void OnHitEnd() => _hitbox.EndSwing();

	public void OnAttackEnd()
	{
		_state.EndAttack();
		_state.EndHeavyAttack();
		_activeAttack = null;
	}

	void HandleWeaponHit(Collider hit, AttackData attack)
	{
		var damageable = hit.GetComponentInParent<IDamageable>();
		if (damageable == null)
			return;

		damageable.TakeDamage(DamageInfo.FromAttack(attack, gameObject));
	}

		
	// [SerializeField] private CharacterCombatState _state;
	// [SerializeField] private CharacterAttack _attack;

		// TryInterruptAttack(info);


	// void TryInterruptAttack(DamageInfo info)
	// {
	// 	if (_state == null || _attack == null)
	// 		return;

	// 	if (_state.IsAttacking && info.IsHeavy)
	// 		_attack.CancelActiveAttack();
	// }
}
