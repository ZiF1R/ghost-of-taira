using UnityEngine;

public class CharacterRotation : MonoBehaviour
{
	[SerializeField] private CharacterCombatState _state;
	[SerializeField] private RotationConfig _config;

	public void UpdateLookDirection(Transform model, Vector2 input, Transform directionSource, Transform target)
	{
		if (_state.IsTargetLocked)
			TargetLook(model, target);
		else
			MovementLook(model, input, directionSource);
	}

	public void MovementLook(Transform model, Vector2 input, Transform directionSource)
	{
		Vector3 direction = PhysicsUtils.CalculateDirectionVector(input, directionSource);

		if (direction != Vector3.zero)
		{
			Quaternion targetRotation = Quaternion.LookRotation(direction, Vector3.up);
			model.rotation = Quaternion.Slerp(
				model.rotation,
				targetRotation,
				_config.RotationSpeed * Time.deltaTime
			);
		}
	}

	public void TargetLook(Transform model, Transform directionSource)
	{
		Vector3 direction = directionSource.position - model.position;
		direction.y = 0;
		direction.Normalize();

		Quaternion targetRotation = Quaternion.LookRotation(direction);
		model.rotation = Quaternion.Slerp(
			model.rotation,
			targetRotation,
			_config.RotationSpeed * Time.deltaTime
		);
	}
}
