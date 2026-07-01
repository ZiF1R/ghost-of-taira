using UnityEngine;
using UnityEngine.InputSystem;

public class LockTarget : MonoBehaviour
{
	[SerializeField] private CharacterCombatState _state;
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
					_state.EndTargetLock();
					return false;
				} else
				{
					CurrentTarget = hit.collider.gameObject.transform;
					_state.StartTargetLock();
				}
			} else
			{
				CurrentTarget = null;
				_state.EndTargetLock();
				return false;
			}
		}

		return true;
	}
}
