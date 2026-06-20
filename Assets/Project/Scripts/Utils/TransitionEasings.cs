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

	public static float DerivativeEase(EaseType type, float t)
	{
		t = Mathf.Clamp01(t);
		return type switch
		{
			EaseType.Linear => LinearDerivative(t),
			EaseType.EaseInSine => EaseInSineDerivative(t),
			EaseType.EaseOutSine => EaseOutSineDerivative(t),
			EaseType.EaseInOutSine => EaseInOutSineDerivative(t),
			EaseType.EaseInQuad => EaseInQuadDerivative(t),
			EaseType.EaseOutQuad => EaseOutQuadDerivative(t),
			EaseType.EaseInOutQuad => EaseInOutQuadDerivative(t),
			EaseType.EaseInCubic => EaseInCubicDerivative(t),
			EaseType.EaseOutCubic => EaseOutCubicDerivative(t),
			EaseType.EaseInOutCubic => EaseInOutCubicDerivative(t),
			EaseType.EaseInQuart => EaseInQuartDerivative(t),
			EaseType.EaseOutQuart => EaseOutQuartDerivative(t),
			EaseType.EaseInOutQuart => EaseInOutQuartDerivative(t),
			EaseType.EaseInQuint => EaseInQuintDerivative(t),
			EaseType.EaseOutQuint => EaseOutQuintDerivative(t),
			EaseType.EaseInOutQuint => EaseInOutQuintDerivative(t),
			EaseType.EaseInExpo => EaseInExpoDerivative(t),
			EaseType.EaseOutExpo => EaseOutExpoDerivative(t),
			EaseType.EaseInOutExpo => EaseInOutExpoDerivative(t),
			EaseType.EaseInCirc => EaseInCircDerivative(t),
			EaseType.EaseOutCirc => EaseOutCircDerivative(t),
			EaseType.EaseInOutCirc => EaseInOutCircDerivative(t),
			EaseType.EaseInBack => EaseInBackDerivative(t),
			EaseType.EaseOutBack => EaseOutBackDerivative(t),
			EaseType.EaseInOutBack => EaseInOutBackDerivative(t),

			EaseType.EaseInElastic => NumericalDerivative(x => Ease(EaseType.EaseInElastic, x), t),
			EaseType.EaseOutElastic => NumericalDerivative(x => Ease(EaseType.EaseOutElastic, x), t),
			EaseType.EaseInOutElastic => NumericalDerivative(x => Ease(EaseType.EaseInOutElastic, x), t),
			EaseType.EaseInBounce => NumericalDerivative(x => Ease(EaseType.EaseInBounce, x), t),
			EaseType.EaseOutBounce => NumericalDerivative(x => Ease(EaseType.EaseOutBounce, x), t),
			EaseType.EaseInOutBounce => NumericalDerivative(x => Ease(EaseType.EaseInOutBounce, x), t),

			_ => LinearDerivative(t),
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
	
	public static float LinearDerivative(float t) => 1f;

    public static float EaseInSineDerivative(float t) =>
        Mathf.PI / 2f * Mathf.Cos(t * Mathf.PI / 2f);

    public static float EaseOutSineDerivative(float t) =>
        Mathf.PI / 2f * Mathf.Cos(t * Mathf.PI / 2f);

    public static float EaseInOutSineDerivative(float t) =>
        Mathf.PI / 2f * Mathf.Sin(t * Mathf.PI);

    public static float EaseInQuadDerivative(float t) => 2f * t;

    public static float EaseOutQuadDerivative(float t) => 2f * (1f - t);

    public static float EaseInOutQuadDerivative(float t) =>
        t < 0.5f ? 4f * t : 4f * (1f - t);

    public static float EaseInCubicDerivative(float t) => 3f * t * t;

    public static float EaseOutCubicDerivative(float t) => 3f * (1f - t) * (1f - t);

    public static float EaseInOutCubicDerivative(float t) =>
        t < 0.5f ? 12f * t * t : 12f * (1f - t) * (1f - t);

    public static float EaseInQuartDerivative(float t) => 4f * t * t * t;

    public static float EaseOutQuartDerivative(float t) => 4f * (1f - t) * (1f - t) * (1f - t);

    public static float EaseInOutQuartDerivative(float t) =>
        t < 0.5f ? 32f * t * t * t : 32f * (1f - t) * (1f - t) * (1f - t);

    public static float EaseInQuintDerivative(float t) => 5f * t * t * t * t;

    public static float EaseOutQuintDerivative(float t) => 5f * (1f - t) * (1f - t) * (1f - t) * (1f - t);

    public static float EaseInOutQuintDerivative(float t) =>
        t < 0.5f ? 80f * t * t * t * t : 80f * (1f - t) * (1f - t) * (1f - t) * (1f - t);

    public static float EaseInExpoDerivative(float t) =>
        Mathf.Pow(2f, 10f * (t - 1f)) * 10f * Mathf.Log(2f);

    public static float EaseOutExpoDerivative(float t) =>
        -Mathf.Pow(2f, -10f * t) * 10f * Mathf.Log(2f);

    public static float EaseInOutExpoDerivative(float t)
    {
        if (t < 0.5f)
            return 0.5f * Mathf.Pow(2f, 10f * (2f * t - 1f)) * 20f * Mathf.Log(2f);
        else
            return 0.5f * (-Mathf.Pow(2f, -10f * (2f * t - 1f)) * 20f * Mathf.Log(2f));
    }

    public static float EaseInCircDerivative(float t)
    {
        float sqrt = Mathf.Sqrt(1f - t * t);
        return t / sqrt;
    }

    public static float EaseOutCircDerivative(float t)
    {
        float sqrt = Mathf.Sqrt(1f - (t - 1f) * (t - 1f));
        return (1f - t) / sqrt;
    }

    public static float EaseInOutCircDerivative(float t)
    {
        if (t < 0.5f)
        {
            float sqrt = Mathf.Sqrt(1f - (2f * t) * (2f * t));
            return 2f * t / sqrt;
        }
        else
        {
            float sqrt = Mathf.Sqrt(1f - (-2f * t + 2f) * (-2f * t + 2f));
            return (2f - 2f * t) / sqrt;
        }
    }

    public static float EaseInBackDerivative(float t)
    {
        const float c1 = 1.70158f;
        const float c3 = c1 + 1f;
        return c3 * t * t * (3f * t - 2f) + c1;
    }

    public static float EaseOutBackDerivative(float t)
    {
        const float c1 = 1.70158f;
        const float c3 = c1 + 1f;
        float u = 1f - t;
        return c3 * u * u * (3f * u - 2f) + c1;
    }

    public static float EaseInOutBackDerivative(float t)
    {
        const float c1 = 1.70158f;
        const float c2 = c1 * 1.525f;
        if (t < 0.5f)
        {
            float u = 2f * t;
            return 0.5f * (c2 * u * u * (3f * u - 2f) + c2);
        }
        else
        {
            float u = 2f * t - 2f;
            return 0.5f * (c2 * u * u * (3f * u - 2f) + c2);
        }
    }

	private static float NumericalDerivative(System.Func<float, float> func, float t, float h = 0.001f)
	{
		float t1 = Mathf.Clamp01(t + h);
		float t2 = Mathf.Clamp01(t - h);
		return (func(t1) - func(t2)) / (2f * h);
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
