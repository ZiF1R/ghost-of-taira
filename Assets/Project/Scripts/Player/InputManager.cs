using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class InputManager : MonoBehaviour
{
	private GameControls _controls;

	public Vector2 Movement => _controls.Player.Move.ReadValue<Vector2>();
	public bool MoveHeld => _controls.Player.Move.IsPressed();
	public bool RunHeld => _controls.Player.Run.IsPressed();

	public event Action OnAttackPerformed;
	public event Action OnHeavyAttackPerformed;
	public event Action OnQuickStepPerformed;
	public event Action OnLockTargetPerformed;

	void Awake()
	{
		DontDestroyOnLoad(gameObject);

		_controls = new GameControls();

		InitPlayerActions();
	}

	void InitPlayerActions()
	{
		_controls.Player.Attack.performed += ctx =>
		{
			if (Keyboard.current.leftCtrlKey.isPressed || Keyboard.current.rightCtrlKey.isPressed)
				OnHeavyAttackPerformed?.Invoke();
			else
				OnAttackPerformed?.Invoke();
		};
		_controls.Player.QuickStep.performed += ctx => OnQuickStepPerformed?.Invoke();
		_controls.Player.LockTarget.performed += ctx => OnLockTargetPerformed?.Invoke();
	}

	private void OnEnable()
	{
		_controls.UI.Disable(); // *
		_controls.Player.Enable();
	}

	private void OnDisable()
	{
		_controls.UI.Enable(); // *
		_controls.Player.Disable();
	}
}
