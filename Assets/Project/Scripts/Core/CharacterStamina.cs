using System;
using System.Collections;
using UnityEngine;

public class CharacterStamina : MonoBehaviour
{
	[SerializeField] private StaminaConfig _config;

	private float _stamina;
	private float _currentStamina;
	private Coroutine _regenCoroutine;

    public float MaxStamina => _stamina;
	public float CurrentStamina => _currentStamina;

	public event Action<float, float> OnStaminaChanged;
	
	public enum ActionType
	{
		Run,
		QuickStep,
		Attack,
		HeavyAttack,
		EnemyAttackBlock,
		EnemyHeavyAttackBlock,
		BossAttackBlock,
		BossHeavyAttackBlock,
	}

	void Start()
	{
		_config.Initialize();
		_stamina = _config.BasePoints;
		_currentStamina = _stamina;
        OnStaminaChanged?.Invoke(_currentStamina, _stamina);
	}

	public bool TrySpend(ActionType action)
	{
		float cost = _config.GetCost(action);

		if (!HasEnough(cost))
			return false;

		_currentStamina -= cost;
		OnStaminaChanged?.Invoke(_currentStamina, _stamina);

		StartRegeneration();

		return true;
	}

	bool HasEnough(float cost)
	{
		return cost <= _currentStamina;
	}

	void StartRegeneration()
	{
		if (_regenCoroutine != null)
        	StopCoroutine(_regenCoroutine);
		
    	_regenCoroutine = StartCoroutine(RegenerateAfterDelay());
	}

	IEnumerator RegenerateAfterDelay()
	{
		yield return new WaitForSeconds(_config.RegenerationDelay);

		while (_currentStamina < _stamina)
		{
			_currentStamina = Mathf.Min(_currentStamina + _stamina * _config.RegenerationPerSecond * Time.deltaTime, _stamina);

			OnStaminaChanged?.Invoke(_currentStamina, _stamina);

			yield return null;
		}

		_regenCoroutine = null;
	}
}
