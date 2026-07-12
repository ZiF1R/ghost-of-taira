using UnityEngine;
using UnityEngine.AI;

public class Ragdoll : MonoBehaviour
{
	Rigidbody[] _rbs;
	[SerializeField] Animator _animator;
	[SerializeField] CharacterHealth _health;
	[SerializeField] NavMeshAgent _agent;

	void Start()
	{
		_rbs = GetComponentsInChildren<Rigidbody>();
		DeactivateRagdoll();

		_health.OnDeath += ActivateRagdoll;
	}

	void OnDestroy()
	{
		_health.OnDeath -= ActivateRagdoll;
	}

	void ActivateRagdoll()
	{
		SetRagdoll(false);
	}

	void DeactivateRagdoll()
	{
		SetRagdoll(true);
	}

	void SetRagdoll(bool state)
	{
		foreach (Rigidbody rb in _rbs)
		{
			rb.isKinematic = state;
		}
		_animator.enabled = state;

		if (_agent != null)
			_agent.enabled = state;
	}
}
