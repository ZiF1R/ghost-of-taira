using UnityEngine;

public static class PhysicsUtils
{
	static public Vector3 CalculateDirectionVector(Vector3 input, Transform directionSource)
	{
		Vector3 forward = directionSource.forward;
		Vector3 right = directionSource.right;

		forward.y = 0f;
		right.y = 0f;

		forward.Normalize();
		right.Normalize();

		return (right * input.x + forward * input.y).normalized;
	}
}
