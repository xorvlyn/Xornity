using System;
using Xornity.Math;

namespace Xornity.Core
{
    public struct XVector2
    {
        public float x, y;

        public XVector2(float x, float y) { this.x = x; this.y = y; }
        public XVector2(float x) { this.x = x; this.y = x; }

        public float Magnitude => XMath.Sqrt(x * x + y * y);
        public float SqrMagnitude => x * x + y * y;

        public XVector2 Normalized
        {
            get
            {
                float mag = Magnitude;
                if (mag == 0f) return Zero;
                return new XVector2(x / mag, y / mag);
            }
        }

        public static XVector2 Zero => new XVector2(0f, 0f);
        public static XVector2 One => new XVector2(1f, 1f);
        public static XVector2 Up => new XVector2(0f, 1f);
        public static XVector2 Down => new XVector2(0f, -1f);
        public static XVector2 Left => new XVector2(-1f, 0f);
        public static XVector2 Right => new XVector2(1f, 0f);

        public void Normalize()
        {
            float mag = Magnitude;
            if (mag == 0f) return;
            x /= mag; y /= mag;
        }

        public static XVector2 operator +(XVector2 a, XVector2 b) => new XVector2(a.x + b.x, a.y + b.y);
        public static XVector2 operator -(XVector2 a, XVector2 b) => new XVector2(a.x - b.x, a.y - b.y);
        public static XVector2 operator *(XVector2 a, float s) => new XVector2(a.x * s, a.y * s);
        public static XVector2 operator *(float s, XVector2 a) => new XVector2(a.x * s, a.y * s);
        public static XVector2 operator /(XVector2 a, float s) => s == 0f ? Zero : new XVector2(a.x / s, a.y / s);
        public static bool operator ==(XVector2 a, XVector2 b) => a.x == b.x && a.y == b.y;
        public static bool operator !=(XVector2 a, XVector2 b) => !(a == b);

        public static float Distance(XVector2 a, XVector2 b) => (a - b).Magnitude;
        public static float Dot(XVector2 a, XVector2 b) => a.x * b.x + a.y * b.y;

        public static float Angle(XVector2 from, XVector2 to)
        {
            float dot = Dot(from, to);
            float cross = from.x * to.y - from.y * to.x;
            return XTrigonometry.Atan2(cross, dot);
        }

        public static XVector2 Lerp(XVector2 a, XVector2 b, float t)
        {
            t = XMath.Clamp01(t);
            return new XVector2(a.x + (b.x - a.x) * t, a.y + (b.y - a.y) * t);
        }

        public static XVector2 LerpUnclamped(XVector2 a, XVector2 b, float t)
        {
            return new XVector2(a.x + (b.x - a.x) * t, a.y + (b.y - a.y) * t);
        }

        public static XVector2 MoveTowards(XVector2 current, XVector2 target, float maxDelta)
        {
            XVector2 delta = target - current;
            float distance = delta.Magnitude;
            if (distance <= maxDelta || distance == 0f) return target;
            return current + delta / distance * maxDelta;
        }

        public static XVector2 Reflect(XVector2 inDirection, XVector2 inNormal)
        {
            return inDirection - 2f * Dot(inDirection, inNormal) * inNormal;
        }

        public override string ToString() => $"({x}, {y})";
    }
}