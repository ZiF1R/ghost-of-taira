using UnityEngine;

public class TransitionEasing
{
	public static float Ease(EaseType type, float t)
	{
		return type switch
		{
			EaseType.Linear => Linear(t),
			EaseType.EaseInSine => EaseInSine(t),
			EaseType.EaseOutSine => EaseOutSine(t),
			EaseType.EaseInOutSine => EaseInOutSine(t),
			EaseType.EaseInQuad => EaseInQuad(t),
			EaseType.EaseOutQuad => EaseOutQuad(t),
			EaseType.EaseInOutQuad => EaseInOutQuad(t),
			EaseType.EaseInCubic => EaseInCubic(t),
			EaseType.EaseOutCubic => EaseOutCubic(t),
			EaseType.EaseInOutCubic => EaseInOutCubic(t),
			EaseType.EaseInQuart => EaseInQuart(t),
			EaseType.EaseOutQuart => EaseOutQuart(t),
			EaseType.EaseInOutQuart => EaseInOutQuart(t),
			EaseType.EaseInQuint => EaseInQuint(t),
			EaseType.EaseOutQuint => EaseOutQuint(t),
			EaseType.EaseInOutQuint => EaseInOutQuint(t),
			EaseType.EaseInExpo => EaseInExpo(t),
			EaseType.EaseOutExpo => EaseOutExpo(t),
			EaseType.EaseInOutExpo => EaseInOutExpo(t),
			EaseType.EaseInCirc => EaseInCirc(t),
			EaseType.EaseOutCirc => EaseOutCirc(t),
			EaseType.EaseInOutCirc => EaseInOutCirc(t),
			EaseType.EaseInBack => EaseInBack(t),
			EaseType.EaseOutBack => EaseOutBack(t),
			EaseType.EaseInOutBack => EaseInOutBack(t),
			EaseType.EaseInElastic => EaseInElastic(t),
			EaseType.EaseOutElastic => EaseOutElastic(t),
			EaseType.EaseInOutElastic => EaseInOutElastic(t),
			EaseType.EaseInBounce => EaseInBounce(t),
			EaseType.EaseOutBounce => EaseOutBounce(t),
			EaseType.EaseInOutBounce => EaseInOutBounce(t),
			_ => Linear(t),
		};
	}

	public static float Linear(float t)
	{
		return t;
	}

	public static float EaseInSine(float t)
	{
		return 1 - Mathf.Cos(t * Mathf.PI / 2);
	}

	public static float EaseOutSine(float t)
	{
		return Mathf.Sin(t * Mathf.PI / 2);
	}

	public static float EaseInOutSine(float t)
	{
		return -(Mathf.Cos(t * Mathf.PI) - 1) / 2;
	}

	public static float EaseInQuad(float t)
	{
		return t * t;
	}

	public static float EaseOutQuad(float t)
	{
		return 1 - (1 - t) * (1 - t);
	}

	public static float EaseInOutQuad(float t)
	{
		return t < 0.5f ? 2 * t * t : 1 - Mathf.Pow(-2 * t + 2, 2) / 2;
	}

	public static float EaseInCubic(float t)
	{
		return t * t * t;
	}

	public static float EaseOutCubic(float t)
	{
		return 1 - Mathf.Pow(1 - t, 3);
	}

	public static float EaseInOutCubic(float t)
	{
		return t < 0.5f ? 4 * t * t * t : 1 - Mathf.Pow(-2 * t + 2, 3) / 2;
	}

	public static float EaseInQuart(float t)
	{
		return t * t * t * t;
	}

	public static float EaseOutQuart(float t)
	{
		return 1 - Mathf.Pow(1 - t, 4);
	}

	public static float EaseInOutQuart(float t)
	{
		return t < 0.5f ? 8 * t * t * t * t : 1 - Mathf.Pow(-2 * t + 2, 4) / 2;
	}

	public static float EaseInQuint(float t)
	{
		return t * t * t * t * t;
	}

	public static float EaseOutQuint(float t)
	{
		return 1 - Mathf.Pow(1 - t, 5);
	}

	public static float EaseInOutQuint(float t)
	{
		return t < 0.5f ? 16 * t * t * t * t * t : 1 - Mathf.Pow(-2 * t + 2, 5) / 2;
	}

	public static float EaseInExpo(float t)
	{
		return t == 0 ? 0 : Mathf.Pow(2, 10 * t - 10);
	}

	public static float EaseOutExpo(float t)
	{
		return t == 1 ? 1 : 1- Mathf.Pow(2, -10 * t);
	}

	public static float EaseInOutExpo(float t)
	{
		return t == 0 ?
			0 : t == 1 ?
			1 : t < 0.5f ?
			Mathf.Pow(2, 20 * t - 10) / 2 : (2 - Mathf.Pow(2, -20 * t + 10)) / 2;
	}

	public static float EaseInCirc(float t)
	{
		return 1 - Mathf.Sqrt(1 - Mathf.Pow(t, 2));
	}

	public static float EaseOutCirc(float t)
	{
		return Mathf.Sqrt(1 - Mathf.Pow(t - 1, 2));
	}

	public static float EaseInOutCirc(float t)
	{
		return t < 0.5f ?
			(1 - Mathf.Sqrt(1 - Mathf.Pow(2 * t, 2))) / 2 :
			(Mathf.Sqrt(1 - Mathf.Pow(-2 * t + 2, 2)) + 1) / 2;
	}

	public static float EaseInBack(float t)
	{
		float c1 = 1.70158f;
		float c3 = c1 + 1f;
		return c3 * t * t * t - c1 * t * t;
	}

	public static float EaseOutBack(float t)
	{
		float c1 = 1.70158f;
		float c3 = c1 + 1f;
		return 1 + c3 * Mathf.Pow(t - 1, 3) + c1 * Mathf.Pow(t - 1, 2);
	}

	public static float EaseInOutBack(float t)
	{
		float c1 = 1.70158f;
		float c2 = c1 + 1.525f;
		return t < 0.5f ?
			Mathf.Pow(2 * t, 2) * ((c2 + 1) * 2 * t - c2) / 2 :
			(Mathf.Pow(2 * t - 2, 2) * ((c2 + 1) * (t * 2 - 2) + c2) + 2) / 2;
	}

	public static float EaseInElastic(float t)
	{
		float c4 = 2 * Mathf.PI / 3;
		return t == 0 ?
			0 : t == 1 ?
			1 : -Mathf.Pow(2, 10 * t - 10) * Mathf.Sin((t * 10 - 10.75f) * c4);
	}

	public static float EaseOutElastic(float t)
	{
		float c4 = 2 * Mathf.PI / 3;
		return t == 0 ?
			0 : t == 1 ?
			1 : Mathf.Pow(2, -10 * t) * Mathf.Sin((t * 10 - 0.75f) * c4) + 1;
	}

	public static float EaseInOutElastic(float t)
	{
		float c5 = 2 * Mathf.PI / 4.5f;
		return t == 0 ?
			0 : t == 1 ?
			1 : t < 0.5f ?
			-(Mathf.Pow(2, 20 * t - 10) * Mathf.Sin((20 * t - 11.125f) * c5)) / 2 :
			Mathf.Pow(2, -20 * t + 10) * Mathf.Sin((20 * t - 11.125f) * c5) / 2 + 1;
	}

	public static float EaseInBounce(float t)
	{
		return 1 - EaseOutBounce(1 - t);
	}

	public static float EaseOutBounce(float t)
	{
		float n1 = 7.5625f;
		float d1 = 2.75f;
		
		if (t < 1 / d1) return n1 * t * t;
		else if (t < 2 / d1) return n1 * (t -= 1.5f / d1) * t + 0.75f;
		else if (t < 2.5 / d1) return n1 * (t -= 2.25f / d1) * t + 0.9375f;
		else return n1 * (t -= 2.625f / d1) * t + 0.984375f;
	}

	public static float EaseInOutBounce(float t)
	{
		return t < 0.5f ?
			(1 - EaseOutBounce(1 - 2 * t)) / 2 :
			(1 + EaseOutBounce(2 * t - 1)) / 2;
	}
}

public enum EaseType
{
	Linear,
	EaseInSine,
	EaseOutSine,
	EaseInOutSine,
	EaseInQuad,
	EaseOutQuad,
	EaseInOutQuad,
	EaseInCubic,
	EaseOutCubic,
	EaseInOutCubic,
	EaseInQuart,
	EaseOutQuart,
	EaseInOutQuart,
	EaseInQuint,
	EaseOutQuint,
	EaseInOutQuint,
	EaseInExpo,
	EaseOutExpo,
	EaseInOutExpo,
	EaseInCirc,
	EaseOutCirc,
	EaseInOutCirc,
	EaseInBack,
	EaseOutBack,
	EaseInOutBack,
	EaseInElastic,
	EaseOutElastic,
	EaseInOutElastic,
	EaseInBounce,
	EaseOutBounce,
	EaseInOutBounce,
}
