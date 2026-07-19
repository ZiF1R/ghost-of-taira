using System;
using UnityEngine;

[CreateAssetMenu(fileName = "LockTargetConfig", menuName = "Scriptable Objects/LockTargetConfig")]
public class LockTargetConfig : ScriptableObject
{
	[SerializeField] public LayerMask groundMask;
	[SerializeField] public LayerMask lockableMask;
	[Range(0f, 5f)] public float cursorSearchRadius = 1.5f;
	[Range(0f, 50f)] public float maxLockDistance = 15f;
}
