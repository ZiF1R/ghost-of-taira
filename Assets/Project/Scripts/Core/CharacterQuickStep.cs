using UnityEngine;

public class CharacterQuickStep : MonoBehaviour
{
	[SerializeField] private PlayerState _state;
	[SerializeField] private QuickStepConfig _config;
	[SerializeField] private CharacterController _controller;
	[SerializeField] private CharacterMovement _movement;
	[SerializeField] private CharacterStamina _stamina;

	private bool _isQuickStepping;
	private float _elapsedTime;

	private Vector3 _direction;
	private float _speed;

	void Update()
	{
		if (!_isQuickStepping)
			return;

		UpdateQuickStep();
	}

	public bool TryStart(Vector2 input, Transform directionSource)
	{
		if (!_controller.isGrounded || !_state.CanQuickStep)
			return false;

		if (!_stamina.TrySpend(CharacterStamina.ActionType.QuickStep))
        	return false;

		_state.StartQuickStep();

		_elapsedTime = 0f;
		_isQuickStepping = true;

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
            _isQuickStepping = false;
            _state.EndQuickStep();
        }
    }
}
