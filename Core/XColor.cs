using System;
using Xornity.Math;

namespace Xornity.Core
{
    public struct XColor
    {
        public float r, g, b, a;

        public XColor(float r, float g, float b, float a = 1f)
        {
            this.r = r; this.g = g; this.b = b; this.a = a;
        }

        public static XColor White => new XColor(1f, 1f, 1f);
        public static XColor Black => new XColor(0f, 0f, 0f);
        public static XColor Red => new XColor(1f, 0f, 0f);
        public static XColor Green => new XColor(0f, 1f, 0f);
        public static XColor Blue => new XColor(0f, 0f, 1f);
        public static XColor Yellow => new XColor(1f, 1f, 0f);
        public static XColor Cyan => new XColor(0f, 1f, 1f);
        public static XColor Magenta => new XColor(1f, 0f, 1f);
        public static XColor Clear => new XColor(0f, 0f, 0f, 0f);

        public static XColor Lerp(XColor a, XColor b, float t)
        {
            t = XMath.Clamp01(t);
            return new XColor(
                a.r + (b.r - a.r) * t,
                a.g + (b.g - a.g) * t,
                a.b + (b.b - a.b) * t,
                a.a + (b.a - a.a) * t
            );
        }

        public override string ToString() => $"RGBA({r}, {g}, {b}, {a})";
    }
}