using System;

public interface IBarValue
{
	public float MaxValue { get; }
	public float CurrentValue { get; }

	public event Action<float, float> OnValueChanged;
}
