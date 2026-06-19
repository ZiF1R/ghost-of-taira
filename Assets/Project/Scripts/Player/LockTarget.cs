using UnityEngine;
using UnityEngine.InputSystem;

public class LockTarget : MonoBehaviour
{
	[SerializeField] private PlayerState _state;
	public Transform CurrentTarget { get; private set; }

	public bool TryLockTarget()
	{
		Ray ray = Camera.main.ScreenPointToRay(Mouse.current.position.ReadValue());

		if (Physics.Raycast(ray, out RaycastHit hit))
		{
			if (hit.collider.gameObject.CompareTag("Enemy"))
			{
				if (CurrentTarget && CurrentTarget == hit.collider.gameObject)
				{
					CurrentTarget = null;
					return false;
				} else
				{
					CurrentTarget = hit.collider.gameObject.transform;
				}
			} else
			{
				CurrentTarget = null;
				return false;
			}
		}

		_state.SetTargetLockState(true);

		return true;
	}
}
