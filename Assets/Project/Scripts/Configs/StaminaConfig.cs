using System;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "StaminaConfig", menuName = "Scriptable Objects/StaminaConfig")]
public class StaminaConfig : ScriptableObject
{
    [Header("Base Settings")]
	[Range(1f, 1000f)] public float BasePoints = 100f;

	[Range(0f, 1f)]
	[Tooltip("Regeneration in percentage of full stamina per second")]
	public float RegenerationPerSecond = 0.2f;

	[Range(0f, 3f)]
	public float RegenerationDelay = 1f;
    [Range(0f, 10f)] public float TiredCooldown = 1f;

    [Header("Action Costs")]
	[Range(0f, 20f)] public float RunningCost = 1f;
	[Range(0f, 50f)] public float QuickStepCost = 30f;
	[Range(0f, 50f)] public float AttackCost = 10f;
	[Range(0f, 100f)] public float HeavyAttackCost = 60f;

	[Range(0f, 100f)] public float EnemyAttackBlockCost = 20f;
	[Range(0f, 100f)] public float EnemyHeavyAttackBlockCost = 40f;
	[Range(0f, 100f)] public float BossAttackBlockCost = 30f;
	[Range(0f, 100f)] public float BossHeavyAttackBlockCost = 70f;

	private Dictionary<CharacterStamina.ActionType, float> _costs;

    public void Initialize()
    {
        _costs = new Dictionary<CharacterStamina.ActionType, float>
        {
            { CharacterStamina.ActionType.Run, RunningCost },
            { CharacterStamina.ActionType.QuickStep, QuickStepCost },
            { CharacterStamina.ActionType.Attack, AttackCost },
            { CharacterStamina.ActionType.HeavyAttack, HeavyAttackCost },
            { CharacterStamina.ActionType.EnemyAttackBlock, EnemyAttackBlockCost },
            { CharacterStamina.ActionType.EnemyHeavyAttackBlock, EnemyHeavyAttackBlockCost },
            { CharacterStamina.ActionType.BossAttackBlock, BossAttackBlockCost },
            { CharacterStamina.ActionType.BossHeavyAttackBlock, BossHeavyAttackBlockCost },
        };
    }

    public float GetCost(CharacterStamina.ActionType action)
    {
        if (_costs == null) Initialize();

        return _costs.TryGetValue(action, out float cost) ? cost : 0f;
    }
}
