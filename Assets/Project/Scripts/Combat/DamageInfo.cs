using UnityEngine;

public struct DamageInfo
{
	public float Amount;
	public bool IsHeavy;
	public GameObject Source;
	public AttackData AttackData;

	public static DamageInfo FromAttack(AttackData attack, GameObject source)
	{
		return new DamageInfo
		{
			Amount = attack.Damage,
			IsHeavy = attack.IsHeavy,
			Source = source,
			AttackData = attack
		};
	}
}
