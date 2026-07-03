using System;
using UnityEngine;

public class CharacterHealth : MonoBehaviour, IDamageable, IBarValue
{
	[SerializeField] private float _maxHealth = 100f;
	[SerializeField] private CharacterCombatState _state;
	[SerializeField] private CharacterAttack _attack;

	public float MaxValue => _maxHealth;
	public float CurrentValue { get; private set; }

	public event Action<float, float> OnValueChanged;
	public event Action OnDeath;

	void Awake()
	{
		CurrentValue = _maxHealth;
	}

	public void TakeDamage(DamageInfo info)
	{
		if (CurrentValue <= 0f)
			return;

		TryInterruptAttack(info);

		CurrentValue = Mathf.Max(0f, CurrentValue - info.Amount);
		OnValueChanged?.Invoke(CurrentValue, _maxHealth);

		if (CurrentValue <= 0f)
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
