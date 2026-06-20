using UnityEngine;

public class CharacterQuickStep : MonoBehaviour
{
	[SerializeField] private PlayerState _state;
	[SerializeField] private QuickStepConfig _config;
	[SerializeField] private CharacterController _controller;
	[SerializeField] private CharacterMovement _movement;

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
		// if (!_stamina.HasEnough(cost))
        // 	return;
		// _stamina.Spend(cost);
		// _animations.PlayBounce();

		if (!_controller.isGrounded || !_state.CanQuickStep)
			return false;

		_state.StartQuickStep();

		_elapsedTime = 0f;
		_isQuickStepping = true;

		_speed = _config.distance / _config.duration;
		_direction = PhysicsUtils.CalculateDirectionVector(input, directionSource);

		return true;
	}

	void UpdateQuickStep()
	{
		_elapsedTime += Time.deltaTime;
		
		if (_elapsedTime >= _config.duration)
		{
			_isQuickStepping = false;
			_state.EndQuickStep();
			return;
		}

		_movement.MoveForce(_direction, _speed);

		//TODO: easing
		// float easedT = TransitionEasing.Ease(
		// 	_config.easing,
		// 	_elapsedTime / _config.duration
		// );
	}
}
