using System;
using UnityEngine;

public class CharacterAttack : MonoBehaviour
{
	[SerializeField] private CharacterCombatState _state;
	[SerializeField] private CharacterAnimations _animator;
	[SerializeField] private CharacterStamina _stamina;
	[SerializeField] private WeaponHitbox _hitbox;
	[SerializeField] private WeaponData _weapon;

	[Header("Logger")]
	public Logger logger;

	private AttackData _activeAttack;
	private float _heavyAttackElapsed;

	void Start()
	{
		_hitbox.OnHit += HandleWeaponHit;
	}

	void Update()
	{
		if (_state.IsHeavyAttacking)
			_heavyAttackElapsed += Time.deltaTime;
	}

	void OnDestroy()
	{
		_hitbox.OnHit -= HandleWeaponHit;
	}

	// Animation Events
	public void StartAttackAnimation() => OnAttackStart();
	public void OnWeaponHitStart() => OnHitStart();
	public void OnWeaponHitEnd() => OnHitEnd();
	public void EndAttackAnimation() => OnAttackEnd();
	// Animation Events

	public bool CanCancelHeavyAttack()
	{
		return _activeAttack != null && _activeAttack.IsHeavy && _heavyAttackElapsed >= _activeAttack.CancelWindowStart;
	}

	public void TryLightAttack()
	{
		if (!_state.CanAttack || _weapon == null || _weapon.LightAttack == null)
			return;

		bool attackStarted = TryStartAttack(_weapon.LightAttack, _animator.TriggerLightAttack);

		// if (attackStarted)
		// 	_state.StartAttack();
	}

	public void TryHeavyAttack()
	{
		if (!_state.CanHeavyAttack || _weapon == null || _weapon.HeavyAttack == null)
			return;

		bool attackStarted = TryStartAttack(_weapon.HeavyAttack, _animator.TriggerHeavyAttack);

		// if (attackStarted)
		// 	_state.StartHeavyAttack();
	}

	public void TryInitiate() => TryLightAttack();

	bool TryStartAttack(AttackData attack, Action triggerAnimation)
	{
		if (!_stamina.TrySpend(attack.StaminaAction))
			return false;

		_activeAttack = attack;
		_heavyAttackElapsed = 0f;
		triggerAnimation();

		return true;
	}

	public void CancelActiveAttack()
	{
		_hitbox.EndSwing();
		_animator.ResetToIdle();
		_state.EndAttack();
		_state.EndHeavyAttack();
		_activeAttack = null;
		_heavyAttackElapsed = 0f;
	}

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
		_heavyAttackElapsed = 0f;
	}

	void HandleWeaponHit(Collider hit, AttackData attack)
	{
		var damageable = hit.GetComponentInParent<IDamageable>();
		if (damageable == null)
			return;

		DamageInfo info = DamageInfo.FromAttack(attack, gameObject);
		info.HitPoint = hit.ClosestPoint(hit.gameObject.transform.position);

		damageable.TakeDamage(info);
	}
}
