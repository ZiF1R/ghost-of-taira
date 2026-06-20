using UnityEngine;

[CreateAssetMenu(fileName = "PlayerConfig", menuName = "Scriptable Objects/PlayerConfig")]
public class PlayerConfig : ScriptableObject
{
	[Header("Base parameters")]
	public float HealthPoints { get; protected set; } = 100f;

    [Header("Configs")]
    [SerializeField] private MovementConfig _movement;
    [SerializeField] private RotationConfig _rotation;
    [SerializeField] private QuickStepConfig _quickStep;
    [SerializeField] private StaminaConfig _stamina;

    public MovementConfig Movement => _movement;
    public RotationConfig Rotation => _rotation;
    public QuickStepConfig QuickStep => _quickStep;
    public StaminaConfig Stamina => _stamina;
}
