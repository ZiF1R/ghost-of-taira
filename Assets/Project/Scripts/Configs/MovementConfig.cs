using System;
using UnityEngine;

[CreateAssetMenu(fileName = "MovementConfig", menuName = "Scriptable Objects/MovementConfig")]
public class MovementConfig : ScriptableObject
{
	[Header("Movement config")]
    [Range(0f, 30f)] public float MoveSpeed = 10f;
	[Range(1.0f, 2.0f)] public float SprintMultiplier = 1.3f;
	[Range(0f, 30f)] public float Acceleration = 10f;
	[Range(0f, 30f)] public float Deceleration = 10f;
	[Range(0f, 1f)] public float StepOffset = 0.3f;
}
