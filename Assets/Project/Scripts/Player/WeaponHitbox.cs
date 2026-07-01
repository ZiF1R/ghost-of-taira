using System;
using System.Collections.Generic;
using UnityEngine;

public class WeaponHitbox : MonoBehaviour
{
	public event Action<Collider, AttackData> OnHit;

	[SerializeField] private Collider _collider;
	[SerializeField] private Transform _ownerRoot;

	private AttackData _currentAttack;
	private readonly HashSet<Collider> _hitThisSwing = new();

	void Awake()
	{
		if (_collider == null)
			_collider = GetComponent<Collider>();

		if (_collider != null)
			_collider.enabled = false;
	}

	public void BeginSwing(AttackData attack)
	{
		_currentAttack = attack;
		_hitThisSwing.Clear();

		if (_collider != null)
			_collider.enabled = true;
	}

	public void EndSwing()
	{
		if (_collider != null)
			_collider.enabled = false;

		_currentAttack = null;
	}

	void OnTriggerEnter(Collider other)
	{
		if (_currentAttack == null || _hitThisSwing.Contains(other))
			return;

		if (_ownerRoot != null && other.transform.IsChildOf(_ownerRoot))
			return;

		_hitThisSwing.Add(other);
		OnHit?.Invoke(other, _currentAttack);
	}
}
