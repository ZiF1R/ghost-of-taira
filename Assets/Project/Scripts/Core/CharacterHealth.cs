using System;
using UnityEngine;

public class CharacterHealth : MonoBehaviour, IDamageable
{
	[SerializeField] private float _maxHealth = 100f;
	[SerializeField] private CharacterCombatState _state;
	[SerializeField] private CharacterAttack _attack;

	public float MaxHealth => _maxHealth;
	public float CurrentHealth { get; private set; }

	public event Action<float, float> OnHealthChanged;
	public event Action OnDeath;

	void Awake()
	{
		CurrentHealth = _maxHealth;
	}

	public void TakeDamage(DamageInfo info)
	{
		if (CurrentHealth <= 0f)
			return;

		TryInterruptAttack(info);

		CurrentHealth = Mathf.Max(0f, CurrentHealth - info.Amount);
		OnHealthChanged?.Invoke(CurrentHealth, _maxHealth);

		if (CurrentHealth <= 0f)
			OnDeath?.Invoke();
	}

	void TryInterruptAttack(DamageInfo info)
	{
		if (_state == null || _attack == null)
			return;

		if (_state.IsAttacking && info.IsHeavy)
			_attack.CancelActiveAttack();
	}
}
