using UnityEngine;

[CreateAssetMenu(fileName = "WeaponData", menuName = "Combat/Weapon Data")]
public class WeaponData : ScriptableObject
{
	public AttackData LightAttack;
	public AttackData HeavyAttack;
}
