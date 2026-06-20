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

	public bool TryMove(Vector2 input, Transform directionSource, float speed)
	{
		float baseSpeed = speed;

		if (TryUpdateRunning()) baseSpeed *= _config.SprintMultiplier;

		TryUpdateMoving();

		_animator.UpdateAnimation(_state.IsRunning);

		if (input == Vector2.zero || !_state.CanMove)
		{
			if (_controller.velocity.x != 0 || _controller.velocity.z != 0)
			{
				_controller.Move(Vector3.zero);
			}

			return false;
		}

		Move(input, directionSource, baseSpeed);

		return true;
	}

	void Move(Vector2 input, Transform directionSource, float speed)
	{
		Vector3	horizontalVelocity = CalculateHorizontalVelocity(input, directionSource, speed);
		Vector3 verticalVelocity = CalculateVerticalVelocity();
		Vector3 velocity = horizontalVelocity + verticalVelocity;

		_controller.Move(velocity * Time.deltaTime);
	}

	public void MoveForce(Vector3 direction, float speed)
	{
		Vector3	horizontalVelocity = direction * speed;
		Vector3 verticalVelocity = CalculateVerticalVelocity();
		Vector3 velocity = horizontalVelocity + verticalVelocity;

		_controller.Move(velocity * Time.deltaTime);
		_animator.UpdateAnimation(_state.IsRunning);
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

	bool TryUpdateMoving()
	{
		if (!_state.CanMove)
		{
			if (_state.IsMoving)
				_state.EndMoving();
			
			return false;
		}

		_state.StartMoving();
		return true;
	}

	bool TryUpdateRunning()
	{
		if (_state.IsRunning && _controller.isGrounded)
		{
			_state.StartRunning();
			return true;
		}
		else if (_state.IsRunning)
		{
			_state.EndRunning();
		}

		return false;
	}
}
