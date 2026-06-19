using System;
using UnityEngine;

[CreateAssetMenu(fileName = "RotationConfig", menuName = "Scriptable Objects/RotationConfig")]
public class RotationConfig : ScriptableObject
{
	[Header("Rotation config")]
    [Range(0f, 20f)] public float RotationSpeed = 7f;
	[Range(0f, 20f)] public float LockTargetMaxDistance = 6f;
}
