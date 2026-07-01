using UnityEngine;

public class CharacterCombatState : MonoBehaviour
{
	public bool CanMove => !IsQuickStepping && !IsHeavyAttacking;
	public bool CanRun => CanMove && !IsTired;
	public bool CanQuickStep => !IsRunning && !IsQuickStepping;
	public bool CanAttack => !IsQuickStepping && !IsHeavyAttacking && !IsAttacking && !IsRunning;
	public bool CanHeavyAttack => !IsRunning && !IsQuickStepping && !IsBlocking && !IsAttacking && !IsMoving && !IsHeavyAttacking;
	public bool CanDodge => !IsQuickStepping && !IsAttacking && !IsHeavyAttacking;

	public bool IsMoving { get; private set; }
    public bool IsRunning { get; private set; }
    public bool IsQuickStepping { get; private set; }
    public bool IsAttacking { get; private set; }
    public bool IsHeavyAttacking { get; private set; }
    public bool IsBlocking { get; private set; }
    public bool IsTargetLocked { get; private set; }
    public bool IsTired { get; private set; }

	public void StartMoving() => IsMoving = true;
	public void EndMoving() => IsMoving = false;

	public void StartRunning() => IsRunning = true;
	public void EndRunning() => IsRunning = false;

	public void StartTargetLock() => IsTargetLocked = true;
	public void EndTargetLock() => IsTargetLocked = false;

	public void StartQuickStep() => IsQuickStepping = true;
	public void EndQuickStep() => IsQuickStepping = false;

	public void StartTiredCondition() => IsTired = true;
	public void EndTiredCondition() => IsTired = false;

	public void StartAttack() => IsAttacking = true;
	public void EndAttack() => IsAttacking = false;

	public void StartHeavyAttack() => IsHeavyAttacking = true;
	public void EndHeavyAttack() => IsHeavyAttacking = false;

	public void StartBlocking() => IsBlocking = true;
	public void StopBlocking() => IsBlocking = false;
}
