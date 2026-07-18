using System;
using Xornity.Math;

namespace Xornity.Core
{
    public struct XVector4
    {
        public float x, y, z, w;

        public XVector4(float x, float y, float z, float w)
        {
            this.x = x; this.y = y; this.z = z; this.w = w;
        }

        public XVector4(float x, float y, float z)
        {
            this.x = x; this.y = y; this.z = z; this.w = 0f;
        }

        public XVector4(float x, float y)
        {
            this.x = x; this.y = y; this.z = 0f; this.w = 0f;
        }

        public XVector4(float x)
        {
            this.x = x; this.y = x; this.z = x; this.w = x;
        }

        public float Magnitude => XMath.Sqrt(x * x + y * y + z * z + w * w);
        public float SqrMagnitude => x * x + y * y + z * z + w * w;

        public XVector4 Normalized
        {
            get
            {
                float mag = Magnitude;
                if (mag == 0f) return Zero;
                return new XVector4(x / mag, y / mag, z / mag, w / mag);
            }
        }

        public static XVector4 Zero => new XVector4(0f, 0f, 0f, 0f);
        public static XVector4 One => new XVector4(1f, 1f, 1f, 1f);

        public void Normalize()
        {
            float mag = Magnitude;
            if (mag == 0f) return;
            x /= mag; y /= mag; z /= mag; w /= mag;
        }

        public static XVector4 operator +(XVector4 a, XVector4 b) => new XVector4(a.x + b.x, a.y + b.y, a.z + b.z, a.w + b.w);
        public static XVector4 operator -(XVector4 a, XVector4 b) => new XVector4(a.x - b.x, a.y - b.y, a.z - b.z, a.w - b.w);
        public static XVector4 operator *(XVector4 a, float s) => new XVector4(a.x * s, a.y * s, a.z * s, a.w * s);
        public static XVector4 operator *(float s, XVector4 a) => new XVector4(a.x * s, a.y * s, a.z * s, a.w * s);
        public static XVector4 operator /(XVector4 a, float s) => s == 0f ? Zero : new XVector4(a.x / s, a.y / s, a.z / s, a.w / s);

        public static float Dot(XVector4 a, XVector4 b)
        {
            return a.x * b.x + a.y * b.y + a.z * b.z + a.w * b.w;
        }

        public static XVector4 Lerp(XVector4 a, XVector4 b, float t)
        {
            t = XMath.Clamp01(t);
            return new XVector4(
                a.x + (b.x - a.x) * t,
                a.y + (b.y - a.y) * t,
                a.z + (b.z - a.z) * t,
                a.w + (b.w - a.w) * t
            );
        }

        public static XVector4 LerpUnclamped(XVector4 a, XVector4 b, float t)
        {
            return new XVector4(
                a.x + (b.x - a.x) * t,
                a.y + (b.y - a.y) * t,
                a.z + (b.z - a.z) * t,
                a.w + (b.w - a.w) * t
            );
        }

        public override string ToString() => $"({x}, {y}, {z}, {w})";
    }
}