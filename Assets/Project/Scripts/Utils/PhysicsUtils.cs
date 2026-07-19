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

	static public Vector2 WorldToDirectionalBlend(Vector3 worldDirection, Vector3 characterForward)
	{
		float angle = Vector3.SignedAngle(characterForward, worldDirection, Vector3.up);

		float x = Mathf.Sin(angle * Mathf.Deg2Rad);
		float y = Mathf.Cos(angle * Mathf.Deg2Rad);

		return new Vector2(x, y);
	}
}
