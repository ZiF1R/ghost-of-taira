using UnityEngine;
using UnityEngine.UI;

public abstract class BaseBarUI<T> : MonoBehaviour, IBarSlider where T : MonoBehaviour, IBarValue
{
    [SerializeField] private Slider _slider;
    [SerializeField] private T _valueSource;

	public Slider SliderObj { get => _slider; }
	public IBarValue ValueSource { get => _valueSource; }

    private void Start()
    {
        if (_valueSource != null)
        {
            _valueSource.OnValueChanged += UpdateValueBar;
            UpdateValueBar(_valueSource.CurrentValue, _valueSource.MaxValue);
        }
        else
        {
            Debug.LogError($"[{gameObject.name}] {GetType().Name}: Поле '_valueSource' пустое! Перетащите объект в инспекторе.", this);
        }
    }

    private void OnDestroy()
    {
        if (_valueSource != null) _valueSource.OnValueChanged -= UpdateValueBar;
    }

    public void UpdateValueBar(float current, float max)
    {
        if (_slider != null)
        {
            _slider.value = max > 0 ? current / max : 0;
        }
    }
}
