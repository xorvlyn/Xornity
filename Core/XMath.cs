using System;

namespace Xornity.Core
{
    public static class XMath
    {
        public const float PI = 3.141592653589793f;
        public const float PI2 = 6.283185307179586f;
        public const float PIDiv2 = 1.5707963267948966f;
        public const float E = 2.718281828459045f;
        public const float Infinity = float.PositiveInfinity;
        public const float NegativeInfinity = float.NegativeInfinity;

        public static float Abs(float value) => value < 0 ? -value : value;
        public static int Abs(int value) => value < 0 ? -value : value;
        public static float Sign(float value) => value > 0 ? 1f : (value < 0 ? -1f : 0f);

        public static float Clamp(float value, float min, float max)
        {
            if (value < min) return min;
            if (value > max) return max;
            return value;
        }

        public static int Clamp(int value, int min, int max)
        {
            if (value < min) return min;
            if (value > max) return max;
            return value;
        }

        public static float Clamp01(float value) => Clamp(value, 0f, 1f);
        public static float Floor(float value) => (float)System.Math.Floor(value);
        public static int FloorToInt(float value) => (int)System.Math.Floor(value);
        public static float Ceil(float value) => (float)System.Math.Ceiling(value);
        public static int CeilToInt(float value) => (int)System.Math.Ceiling(value);
        public static float Round(float value) => (float)System.Math.Round(value);
        public static int RoundToInt(float value) => (int)System.Math.Round(value);
        public static float Min(float a, float b) => a < b ? a : b;
        public static int Min(int a, int b) => a < b ? a : b;
        public static float Max(float a, float b) => a > b ? a : b;
        public static int Max(int a, int b) => a > b ? a : b;

        public static float Pow(float baseValue, float exponent)
        {
            if (exponent == 0f) return 1f;
            if (exponent == 1f) return baseValue;
            return (float)System.Math.Pow(baseValue, exponent);
        }

        public static float Sqrt(float value)
        {
            if (value <= 0f) return 0f;
            if (value == 1f) return 1f;
            float guess = value / 2f;
            for (int i = 0; i < 10; i++)
                guess = (guess + value / guess) / 2f;
            return guess;
        }

        public static float Exp(float power) => (float)System.Math.Exp(power);
        public static float Log(float value) => (float)System.Math.Log(value);
        public static float Log10(float value) => (float)System.Math.Log10(value);

        public static float Lerp(float a, float b, float t)
        {
            t = Clamp01(t);
            return a + (b - a) * t;
        }

        public static float LerpUnclamped(float a, float b, float t) => a + (b - a) * t;

        public static float InverseLerp(float a, float b, float value)
        {
            if (a != b) return Clamp01((value - a) / (b - a));
            return 0f;
        }

        public static float SmoothStep(float from, float to, float t)
        {
            t = Clamp01(t);
            t = t * t * (3f - 2f * t);
            return from + (to - from) * t;
        }

        public static float LerpAngle(float a, float b, float t)
        {
            float delta = ((b - a) % 360f + 540f) % 360f - 180f;
            return a + delta * Clamp01(t);
        }

        public static float MoveTowards(float current, float target, float maxDelta)
        {
            if (Abs(target - current) <= maxDelta) return target;
            return current + Sign(target - current) * maxDelta;
        }

        public static float PingPong(float t, float length)
        {
            if (length <= 0f) return 0f;
            t = t % (length * 2f);
            return length - Abs(t - length);
        }

        public static float Repeat(float t, float length)
        {
            if (length <= 0f) return 0f;
            return t - Floor(t / length) * length;
        }

        public static float DeltaAngle(float current, float target)
        {
            float delta = ((target - current) % 360f + 540f) % 360f - 180f;
            return delta;
        }

        public static bool Approximately(float a, float b) => Abs(b - a) < 0.00001f;

        public static float SmoothDamp(float current, float target, ref float velocity, float smoothTime, float maxSpeed = Infinity, float deltaTime = 0.01666f)
        {
            smoothTime = Max(0.0001f, smoothTime);
            float omega = 2f / smoothTime;
            float x = omega * deltaTime;
            float exp = 1f / (1f + x + 0.48f * x * x + 0.235f * x * x * x);
            float change = current - target;
            float maxChange = maxSpeed * smoothTime;
            change = Clamp(change, -maxChange, maxChange);
            target = current - change;
            float temp = (velocity + omega * change) * deltaTime;
            velocity = (velocity - omega * temp) * exp;
            float output = target + (change + temp) * exp;
            if (output > target == current > target)
            {
                output = target;
                velocity = (output - target) / deltaTime;
            }
            return output;
        }

        public static float Deg2Rad(float degrees) => degrees * PI / 180f;
        public static float Rad2Deg(float radians) => radians * 180f / PI;
    }
}