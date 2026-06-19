using UnityEngine;

public class PlayerState : MonoBehaviour
{
	public bool CanMove => !IsQuickStepping && !IsHeavyAttacking;
	// public bool CanRun => CanMove;
	public bool CanQuickStep => !IsRunning && !IsQuickStepping;
	public bool CanAttack => !IsQuickStepping && !IsHeavyAttacking && !IsAttacking;
	public bool CanHeavyAttack => !IsRunning && !IsQuickStepping && !IsBlocking && !IsAttacking && !IsMoving && !IsHeavyAttacking;
	public bool CanDodge => !IsQuickStepping && !IsAttacking && !IsHeavyAttacking;

	public bool IsMoving { get; private set; }
    public bool IsRunning { get; private set; }
    public bool IsQuickStepping { get; private set; }
    public bool IsAttacking { get; private set; }
    public bool IsHeavyAttacking { get; private set; }
    public bool IsBlocking { get; private set; }
    public bool IsTargetLocked { get; private set; }

	public void SetIsMoving(bool value)
	{
		IsMoving = value;
		IsQuickStepping = false;
		IsHeavyAttacking = false;
	}

	public void SetIsRunning(bool value)
	{
		IsRunning = value;
		IsHeavyAttacking = false;
	}

	public void SetTargetLockState(bool value)
	{
		IsTargetLocked = value;
	}

	public void StartQuickStep()
	{
		IsQuickStepping = true;
		IsMoving = false;
		IsAttacking = false;
		IsHeavyAttacking = false;
		IsBlocking = false;
	}

	public void EndQuickStep()
	{
		IsQuickStepping = false;
	}
}
