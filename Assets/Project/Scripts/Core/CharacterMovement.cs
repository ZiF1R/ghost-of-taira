using UnityEngine;

public class CharacterMovement : MonoBehaviour
{
	[SerializeField] private PlayerState _state;
	[SerializeField] private MovementConfig _config;
	[SerializeField] private CharacterController _controller;
	[SerializeField] private CharacterAnimations _animator;

	private float _verticalVelocity;

	void Update()
	{
		if (_controller.isGrounded)
			_verticalVelocity = -1f;
		else
			_verticalVelocity += Physics.gravity.y * Time.deltaTime;
	}

	public bool TryMove(Vector2 input, Transform directionSource, bool isRunning = false)
	{
		if (!TryCheckMoveState())
			return false;

		float baseSpeed = _config.MoveSpeed;

		if (TryUpdateRunning(isRunning))
			baseSpeed *= _config.SprintMultiplier;

		Vector3 horizontalVelocity = Vector3.zero;

		if (input.x != 0f || input.y != 0f)
			horizontalVelocity = CalculateHorizontalVelocity(input, directionSource, baseSpeed);

		Vector3 verticalVelocity = CalculateVerticalVelocity();
		Vector3 velocity = horizontalVelocity + verticalVelocity;

		_controller.Move(velocity * Time.deltaTime);
		_animator.UpdateAnimation(_state.IsRunning);

		return true;
	}

	bool TryCheckMoveState()
	{
		if (!_state.CanMove)
		{
			if (_state.IsMoving)
				_state.SetIsMoving(false);
			
			return false;
		}

		_state.SetIsMoving(true);
		return true;
	}

	bool TryUpdateRunning(bool isRunning)
	{
		if (isRunning && _controller.isGrounded)
		{
			_state.SetIsRunning(true);
			return true;
		}
		else if (_state.IsRunning)
		{
			_state.SetIsRunning(false);
		}

		return false;
	}

	Vector3 CalculateHorizontalVelocity(Vector2 movement, Transform directionSource, float speed)
	{
		Vector3 direction = PhysicsUtils.CalculateDirectionVector(movement, directionSource);
		return direction * speed;
	}

	Vector3 CalculateVerticalVelocity()
	{
		return Vector3.up * _verticalVelocity;
	}
}
