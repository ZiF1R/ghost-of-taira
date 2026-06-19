using System;
using UnityEngine;

[CreateAssetMenu(fileName = "QuickStepConfig", menuName = "Scriptable Objects/QuickStepConfig")]
public class QuickStepConfig : ScriptableObject
{
	[Header("Quick step config")]
	[SerializeField] public float duration = 0.3f;
	[SerializeField] public float distance = 1f;
	[SerializeField] public EaseType easing = EaseType.EaseInOutSine;
}
