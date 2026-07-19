using UnityEngine;
using UnityEngine.InputSystem;

public class LockTarget : MonoBehaviour
{
	[Header("References")]
	[SerializeField] private CharacterCombatState _state;
	[SerializeField] private Camera _camera;

	
	[SerializeField] private LockTargetConfig _config;
	private readonly Collider[] _overlapBuffer = new Collider[16];

	public Transform CurrentTarget { get; private set; }

	public bool TryLockTarget()
	{
		if (Mouse.current == null)
			return false;

		Transform candidate = FindBestCandidate();

		if (candidate == null || candidate == CurrentTarget)
		{
			ReleaseLock();
			return false;
		}

		AcquireLock(candidate);

		return true;
	}

	public void ForceRelease()
	{
		ReleaseLock();
	}

	private Transform FindBestCandidate()
	{
		if (!TryGetCursorGroundPoint(out Vector3 groundPoint))
			return null;

		int hitCount = Physics.OverlapSphereNonAlloc(
			groundPoint, _config.cursorSearchRadius, _overlapBuffer, _config.lockableMask
		);

		Transform best = null;
		float bestDistToCursor = float.MaxValue;

		for (int i = 0; i < hitCount; i++)
		{
			Lockable lockable = _overlapBuffer[i].GetComponentInParent<Lockable>();
			if (lockable == null) continue;

			Transform target = lockable.transform;

			float distToPlayer = Vector3.Distance(transform.position, target.position);
			if (distToPlayer > _config.maxLockDistance) continue;

			float distToCursor = Vector3.Distance(groundPoint, target.position);
			if (distToCursor < bestDistToCursor)
			{
				bestDistToCursor = distToCursor;
				best = target;
			}
		}

		return best;
	}

	private bool TryGetCursorGroundPoint(out Vector3 point)
	{
		Ray ray = _camera.ScreenPointToRay(Mouse.current.position.ReadValue());

		if (!Physics.Raycast(ray, out RaycastHit hit, _config.maxLockDistance, _config.groundMask))
		{
			point = Vector3.zero;
			return false;
		}

		point = hit.point;
		return true;
	}

	private void AcquireLock(Transform target)
	{
		CurrentTarget = target;
		_state.StartTargetLock();
	}

	private void ReleaseLock()
	{
		if (CurrentTarget == null) return;

		CurrentTarget = null;
		_state.EndTargetLock();
	}
}
