using System;
using Xornity.Math;

namespace Xornity.Core
{
    public struct XVector3
    {
        public float x, y, z;

        public XVector3(float x, float y, float z) { this.x = x; this.y = y; this.z = z; }
        public XVector3(float x, float y) { this.x = x; this.y = y; this.z = 0f; }
        public XVector3(float x) { this.x = x; this.y = x; this.z = x; }

        public float Magnitude => XMath.Sqrt(x * x + y * y + z * z);
        public float SqrMagnitude => x * x + y * y + z * z;

        public XVector3 Normalized
        {
            get
            {
                float mag = Magnitude;
                if (mag == 0f) return Zero;
                return new XVector3(x / mag, y / mag, z / mag);
            }
        }

        public static XVector3 Zero => new XVector3(0f, 0f, 0f);
        public static XVector3 One => new XVector3(1f, 1f, 1f);
        public static XVector3 Up => new XVector3(0f, 1f, 0f);
        public static XVector3 Down => new XVector3(0f, -1f, 0f);
        public static XVector3 Left => new XVector3(-1f, 0f, 0f);
        public static XVector3 Right => new XVector3(1f, 0f, 0f);
        public static XVector3 Forward => new XVector3(0f, 0f, 1f);
        public static XVector3 Back => new XVector3(0f, 0f, -1f);

        public void Normalize()
        {
            float mag = Magnitude;
            if (mag == 0f) return;
            x /= mag; y /= mag; z /= mag;
        }

        public static XVector3 operator +(XVector3 a, XVector3 b) => new XVector3(a.x + b.x, a.y + b.y, a.z + b.z);
        public static XVector3 operator -(XVector3 a, XVector3 b) => new XVector3(a.x - b.x, a.y - b.y, a.z - b.z);
        public static XVector3 operator *(XVector3 a, float s) => new XVector3(a.x * s, a.y * s, a.z * s);
        public static XVector3 operator *(float s, XVector3 a) => new XVector3(a.x * s, a.y * s, a.z * s);
        public static XVector3 operator /(XVector3 a, float s) => s == 0f ? Zero : new XVector3(a.x / s, a.y / s, a.z / s);
        public static bool operator ==(XVector3 a, XVector3 b) => a.x == b.x && a.y == b.y && a.z == b.z;
        public static bool operator !=(XVector3 a, XVector3 b) => !(a == b);

        public static float Distance(XVector3 a, XVector3 b) => (a - b).Magnitude;
        public static float Dot(XVector3 a, XVector3 b) => a.x * b.x + a.y * b.y + a.z * b.z;

        public static XVector3 Cross(XVector3 a, XVector3 b)
        {
            return new XVector3(
                a.y * b.z - a.z * b.y,
                a.z * b.x - a.x * b.z,
                a.x * b.y - a.y * b.x
            );
        }

        public static float Angle(XVector3 from, XVector3 to)
        {
            float dot = Dot(from.Normalized, to.Normalized);
            dot = XMath.Clamp(dot, -1f, 1f);
            return XTrigonometry.Acos(dot);
        }

        public static XVector3 Lerp(XVector3 a, XVector3 b, float t)
        {
            t = XMath.Clamp01(t);
            return new XVector3(a.x + (b.x - a.x) * t, a.y + (b.y - a.y) * t, a.z + (b.z - a.z) * t);
        }

        public static XVector3 LerpUnclamped(XVector3 a, XVector3 b, float t)
        {
            return new XVector3(a.x + (b.x - a.x) * t, a.y + (b.y - a.y) * t, a.z + (b.z - a.z) * t);
        }

        public static XVector3 MoveTowards(XVector3 current, XVector3 target, float maxDelta)
        {
            XVector3 delta = target - current;
            float distance = delta.Magnitude;
            if (distance <= maxDelta || distance == 0f) return target;
            return current + delta / distance * maxDelta;
        }

        public static XVector3 Reflect(XVector3 inDirection, XVector3 inNormal)
        {
            return inDirection - 2f * Dot(inDirection, inNormal) * inNormal;
        }

        public override string ToString() => $"({x}, {y}, {z})";
    }
}