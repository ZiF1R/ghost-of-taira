using UnityEngine;

[CreateAssetMenu(fileName = "PlayerConfig", menuName = "Scriptable Objects/PlayerConfig")]
public class PlayerConfig : ScriptableObject
{
    [Header("Конфигурации")]
    [SerializeField] private MovementConfig _movement;
    [SerializeField] private RotationConfig _rotation;
    [SerializeField] private QuickStepConfig _quickStep;

    public MovementConfig Movement => _movement;
    public RotationConfig Rotation => _rotation;
    public QuickStepConfig QuickStep => _quickStep;
}
