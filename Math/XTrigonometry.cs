using System;
using Xornity.Core;

namespace Xornity.Math
{
    public static class XTrigonometry
    {
        public static float Sin(float x)
        {
            while (x > XMath.PI) x -= XMath.PI2;
            while (x < -XMath.PI) x += XMath.PI2;

            float x2 = x * x;
            float x3 = x2 * x;
            float x5 = x3 * x2;
            float x7 = x5 * x2;
            float x9 = x7 * x2;
            float x11 = x9 * x2;
            float x13 = x11 * x2;

            return x - x3 / 6f + x5 / 120f - x7 / 5040f + x9 / 362880f - x11 / 39916800f + x13 / 6227020800f;
        }

        public static float Cos(float x) => Sin(x + XMath.PIDiv2);

        public static float Tan(float x)
        {
            float cosVal = Cos(x);
            if (XMath.Abs(cosVal) < 0.00001f) return float.PositiveInfinity;
            return Sin(x) / cosVal;
        }

        public static float Asin(float x)
        {
            if (x < -1f) x = -1f;
            if (x > 1f) x = 1f;
            return Atan2(x, XMath.Sqrt(1f - x * x));
        }

        public static float Acos(float x)
        {
            if (x < -1f) x = -1f;
            if (x > 1f) x = 1f;
            return Atan2(XMath.Sqrt(1f - x * x), x);
        }

        public static float Atan(float x) => Atan2(x, 1f);

        public static float Atan2(float y, float x)
        {
            if (x == 0f)
            {
                if (y > 0f) return XMath.PIDiv2;
                if (y < 0f) return -XMath.PIDiv2;
                return 0f;
            }

            float absY = XMath.Abs(y);
            float absX = XMath.Abs(x);

            float ratio = absY / (absX + 0.0000001f);
            float angle;

            if (ratio < 1f)
                angle = ratio / (1f + 0.28f * ratio * ratio);
            else
            {
                float invRatio = absX / (absY + 0.0000001f);
                angle = XMath.PIDiv2 - invRatio / (1f + 0.28f * invRatio * invRatio);
            }

            if (x < 0f)
            {
                if (y < 0f) angle = -XMath.PI + angle;
                else angle = XMath.PI - angle;
            }
            else if (y < 0f) angle = -angle;

            return angle;
        }

        public static float Sinh(float x) => (XMath.Exp(x) - XMath.Exp(-x)) / 2f;
        public static float Cosh(float x) => (XMath.Exp(x) + XMath.Exp(-x)) / 2f;

        public static float Tanh(float x)
        {
            float expX = XMath.Exp(x);
            float expNegX = XMath.Exp(-x);
            return (expX - expNegX) / (expX + expNegX);
        }
    }
}