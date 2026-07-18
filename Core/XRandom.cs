using System;
using Xornity.Math;

namespace Xornity.Core
{
    public static class XRandom
    {
        private static Random _random = new Random();

        public static void Init(int seed)
        {
            _random = new Random(seed);
        }

        public static float Range(float min, float max)
        {
            return min + (float)_random.NextDouble() * (max - min);
        }

        public static int Range(int min, int max)
        {
            return _random.Next(min, max);
        }

        public static float Value => (float)_random.NextDouble();

        public static float[] InsideUnitCircle()
        {
            float angle = Range(0f, XMath.PI2);
            return new float[] { XTrigonometry.Cos(angle), XTrigonometry.Sin(angle) };
        }

        public static float[] InsideUnitSphere()
        {
            float theta = Range(0f, XMath.PI2);
            float phi = XTrigonometry.Acos(Range(-1f, 1f));
            return new float[] {
                XTrigonometry.Sin(phi) * XTrigonometry.Cos(theta),
                XTrigonometry.Sin(phi) * XTrigonometry.Sin(theta),
                XTrigonometry.Cos(phi)
            };
        }

        public static float[] OnUnitSphere()
        {
            float[] pos = InsideUnitSphere();
            float mag = XMath.Sqrt(pos[0] * pos[0] + pos[1] * pos[1] + pos[2] * pos[2]);
            if (mag > 0f) { pos[0] /= mag; pos[1] /= mag; pos[2] /= mag; }
            return pos;
        }
    }
}