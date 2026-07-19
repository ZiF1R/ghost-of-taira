using UnityEngine;

public class PlayerController : MonoBehaviour
{
	[Header("Core")]
	[SerializeField] private InputManager _input;
	[SerializeField] private PlayerConfig _config;
	[SerializeField] private CharacterCombatState _state;
	
	[Header("Character mechanics")]
	[SerializeField] private CharacterMovement _movement;
	[SerializeField] private CharacterRotation _rotation;
	[SerializeField] private CharacterQuickStep _quickStep;
	[SerializeField] private LockTarget _lockTarget;
	[SerializeField] private CharacterAttack _attack;

	[Header("Refernces")]
	[SerializeField] private Transform _cameraDirection;
	[SerializeField] private Transform _body;
    [SerializeField] private CharacterHealth _health;

	private bool _isDead = false;

	void Start()
	{
		_isDead = false;

		_input.OnQuickStepPerformed += HandleQuickStep;
		_input.OnLockTargetPerformed += HandleLockTarget;
		_input.OnAttackPerformed += HandleLightAttack;
		_input.OnHeavyAttackPerformed += HandleHeavyAttack;
		_health.OnDeath += OnDeath;
	}

	void OnDestroy()
	{
		_input.OnQuickStepPerformed -= HandleQuickStep;
		_input.OnLockTargetPerformed -= HandleLockTarget;
		_input.OnAttackPerformed -= HandleLightAttack;
		_input.OnHeavyAttackPerformed -= HandleHeavyAttack;
		_health.OnDeath -= OnDeath;
	}

	void Update()
	{
		if (_isDead) return;

		if (_input.RunHeld) _state.StartRunning();
		else if (_state.IsRunning) _state.EndRunning();

		if (!_state.IsQuickStepping)
		{
			if (_input.Movement.sqrMagnitude > 1f)
        		_input.Movement.Normalize();

			_movement.TryMove(_input.Movement, _cameraDirection, _config.Movement.MoveSpeed);
		}
		
		_rotation.UpdateLookDirection(_body, _input.Movement, _cameraDirection, _lockTarget.CurrentTarget);
	}

	void HandleQuickStep()
	{
		if (_isDead) return;

		_quickStep.TryStart(_input.Movement, _cameraDirection, _body);
	}

	void HandleLockTarget()
	{
		if (_isDead) return;

		//TODO: set target only until max distance, check if player approaches to enemy while lock target or not
		_lockTarget.TryLockTarget();
	}

	void HandleLightAttack()
	{
		if (_isDead) return;

		_attack.TryLightAttack();
	}

	void HandleHeavyAttack()
	{
		if (_isDead) return;

		_attack.TryHeavyAttack();
	}

	void OnDeath()
	{
		_isDead = true;
	}
}
