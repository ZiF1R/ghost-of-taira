using UnityEngine;

[CreateAssetMenu(fileName = "AttackData", menuName = "Combat/Attack Data")]
public class AttackData : ScriptableObject
{
	[Header("Cost")]
	public CharacterStamina.ActionType StaminaAction = CharacterStamina.ActionType.Attack;

	[Header("Damage")]
	public float Damage = 25f;
	public float PoiseDamage = 10f;
	public bool IsHeavy = false;

	[Header("Cancel (heavy attack only, for future quick step cancel)")]
	public float CancelWindowStart = 0.15f;
}
