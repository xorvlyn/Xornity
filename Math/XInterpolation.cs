using Xornity.Core;

namespace Xornity.Math
{
    public static class XInterpolation
    {
        public static float Lerp(float a, float b, float t)
        {
            t = XMath.Clamp01(t);
            return a + (b - a) * t;
        }

        public static float LerpUnclamped(float a, float b, float t)
        {
            return a + (b - a) * t;
        }

        public static float InverseLerp(float a, float b, float value)
        {
            if (a != b) return XMath.Clamp01((value - a) / (b - a));
            return 0f;
        }

        public static float SmoothStep(float from, float to, float t)
        {
            t = XMath.Clamp01(t);
            t = t * t * (3f - 2f * t);
            return from + (to - from) * t;
        }

        public static float SmootherStep(float from, float to, float t)
        {
            t = XMath.Clamp01(t);
            t = t * t * t * (t * (6f * t - 15f) + 10f);
            return from + (to - from) * t;
        }

        public static float Hermite(float from, float to, float t, float tension = 0f, float bias = 0f)
        {
            float t2 = t * t;
            float t3 = t2 * t;
            float a = 2f * t3 - 3f * t2 + 1f;
            float b = t3 - 2f * t2 + t;
            float c = t3 - t2;
            float d = -2f * t3 + 3f * t2;
            return a * from + b * tension + c * bias + d * to;
        }

        public static float CubicBezier(float p0, float p1, float p2, float p3, float t)
        {
            float t2 = t * t;
            float t3 = t2 * t;
            float mt = 1f - t;
            float mt2 = mt * mt;
            float mt3 = mt2 * mt;
            return mt3 * p0 + 3f * mt2 * t * p1 + 3f * mt * t2 * p2 + t3 * p3;
        }

        public static float Elastic(float value, float amplitude = 1f, float period = 0.3f)
        {
            if (value == 0f || value == 1f) return value;
            float s = period / XMath.PI2 * XTrigonometry.Asin(1f / amplitude);
            return -(amplitude * XMath.Pow(2f, 10f * (value - 1f)) * XTrigonometry.Sin((value - 1f - s) * XMath.PI2 / period));
        }

        public static float Bounce(float value)
        {
            value = XMath.Clamp01(value);
            if (value < 0.3636f) return 7.5625f * value * value;
            if (value < 0.7272f)
            {
                value -= 0.5454f;
                return 7.5625f * value * value + 0.75f;
            }
            if (value < 0.909f)
            {
                value -= 0.8181f;
                return 7.5625f * value * value + 0.9375f;
            }
            value -= 0.9545f;
            return 7.5625f * value * value + 0.984375f;
        }
    }
}