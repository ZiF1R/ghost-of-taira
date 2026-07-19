using UnityEngine;

public struct DamageInfo
{
	public float Amount;
	public bool IsHeavy;
	public Vector3 HitPoint;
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
