using UnityEngine;

public class CharacterQuickStep : MonoBehaviour
{
	[SerializeField] private CharacterCombatState _state;
	[SerializeField] private QuickStepConfig _config;
	[SerializeField] private CharacterController _controller;
	[SerializeField] private CharacterMovement _movement;
	[SerializeField] private CharacterStamina _stamina;
	[SerializeField] private CharacterAttack _attack;

	private float _elapsedTime;

	private Vector3 _direction;
	private float _speed;

	void Update()
	{
		if (!_state.IsQuickStepping)
			return;

		UpdateQuickStep();
	}

	public bool TryStart(Vector2 input, Transform directionSource)
	{
		if (!_controller.isGrounded)
			return false;

		if (_state.IsHeavyAttacking)
		{
			if (_attack != null && _attack.CanCancelHeavyAttack())
				_attack.CancelActiveAttack();
			else
				return false;
		}

		if (!_state.CanQuickStep)
			return false;

		if (!_stamina.TrySpend(CharacterStamina.ActionType.QuickStep))
        	return false;

		_state.StartQuickStep();

		_elapsedTime = 0f;

		_speed = _config.distance / _config.duration;
		_direction = PhysicsUtils.CalculateDirectionVector(input, directionSource);
		// _animations.PlayQuickStep();

		return true;
	}

	void UpdateQuickStep()
    {
        _elapsedTime += Time.deltaTime;

        float rawT = Mathf.Clamp01(_elapsedTime / _config.duration);

        float derivative = TransitionEasing.DerivativeEase(_config.easing, rawT);

        float currentSpeed = _speed * derivative;
        _movement.MoveForce(_direction, currentSpeed);

        if (rawT >= 1f)
        {
            _state.EndQuickStep();
        }
    }
}
