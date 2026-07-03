using UnityEngine.UI;

public interface IBarSlider
{
	Slider SliderObj {get;}
	IBarValue ValueSource {get;}
	
	void UpdateValueBar(float current, float max);
}
