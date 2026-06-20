using UnityEngine;
using UnityEngine.UI;

public class StaminaBarUI : MonoBehaviour
{
    [SerializeField] private Slider _slider;
    [SerializeField] private CharacterStamina _stamina;

    private void Start()
    {
        if (_stamina != null)
        {
            _stamina.OnStaminaChanged += UpdateStaminaBar;
            UpdateStaminaBar(_stamina.CurrentStamina, _stamina.MaxStamina);
        }
    }

    private void OnDestroy()
    {
        if (_stamina != null)
            _stamina.OnStaminaChanged -= UpdateStaminaBar;
    }

    private void UpdateStaminaBar(float current, float max)
    {
        float normalized = max > 0 ? current / max : 0;
        _slider.value = normalized;
    }
}
