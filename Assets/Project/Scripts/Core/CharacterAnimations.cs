using UnityEngine;

public class CharacterAnimations : MonoBehaviour
{
	[SerializeField] private Animator _animator;
	[SerializeField] private CharacterController _controller;

	public void UpdateAnimation(bool isRunning)
	{
		bool moving = !isRunning && (_controller.velocity.x != 0 || _controller.velocity.z != 0 );

		_animator.SetBool("Moving", moving);
		_animator.SetBool("Running", isRunning);
		_animator.SetBool("Falling", !_controller.isGrounded);
	}

	public void UpdateAnimation(float horizontal, float vertical, float speed)
	{
		_animator.SetFloat("Horizontal", horizontal);
		_animator.SetFloat("Vertical", vertical);
		_animator.SetFloat("Speed", speed);
	}

	public void TriggerLightAttack()
	{
		_animator.SetTrigger("Attack");
	}

	public void TriggerHeavyAttack()
	{
		_animator.SetTrigger("HeavyAttack");
	}

	public void TriggerQuickStep(float directionIndex)
	{
		_animator.SetFloat("QuickStepDir", directionIndex);
		_animator.SetTrigger("QuickStep");
	}

	public void SetBlock(bool blocking)
	{
		_animator.SetBool("IsBlocking", blocking);
	}

	public void ResetToIdle()
	{
		_animator.ResetTrigger("Attack");
		_animator.ResetTrigger("HeavyAttack");
		_animator.CrossFade("Idle", 0.05f);
	}
}
