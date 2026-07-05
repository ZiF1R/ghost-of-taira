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

	void Start()
	{
		_input.OnQuickStepPerformed += HandleQuickStep;
		_input.OnLockTargetPerformed += HandleLockTarget;
		_input.OnAttackPerformed += HandleLightAttack;
		_input.OnHeavyAttackPerformed += HandleHeavyAttack;
	}

	void OnDestroy()
	{
		_input.OnQuickStepPerformed -= HandleQuickStep;
		_input.OnLockTargetPerformed -= HandleLockTarget;
		_input.OnAttackPerformed -= HandleLightAttack;
		_input.OnHeavyAttackPerformed -= HandleHeavyAttack;
	}

	void Update()
	{
		if (_input.RunHeld) _state.StartRunning();
		else if (_state.IsRunning) _state.EndRunning();

		if (!_state.IsQuickStepping)
			_movement.TryMove(_input.Movement, _cameraDirection, _config.Movement.MoveSpeed);
		
		_rotation.UpdateLookDirection(_body, _input.Movement, _cameraDirection, _lockTarget.CurrentTarget);
	}

	void HandleQuickStep()
	{
		_quickStep.TryStart(_input.Movement, _cameraDirection);
	}

	void HandleLockTarget()
	{
		//TODO: set target only until max distance, check if player approaches to enemy while lock target or not

		_lockTarget.TryLockTarget();
	}

	void HandleLightAttack()
	{
		_attack.TryLightAttack();
	}

	void HandleHeavyAttack()
	{
		_attack.TryHeavyAttack();
	}
}
