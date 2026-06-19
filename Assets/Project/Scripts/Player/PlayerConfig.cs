using UnityEngine;

[CreateAssetMenu(fileName = "PlayerConfig", menuName = "Scriptable Objects/PlayerConfig")]
public class PlayerConfig : ScriptableObject
{
    [Header("Конфигурации")]
    [SerializeField] private MovementConfig _movement;
    [SerializeField] private RotationConfig _rotation;

	//TODO: add other configs

    public MovementConfig Movement => _movement;
    public RotationConfig Rotation => _rotation;
}
