using Xornity.Core;
using Xornity.Math;

namespace Xornity.Physics
{
    public static class XVector3Math
    {
        public static XVector3 Project(XVector3 vector, XVector3 onto)
        {
            float dot = XVector3.Dot(vector, onto);
            float ontoSqrMag = onto.SqrMagnitude;
            if (ontoSqrMag == 0f) return XVector3.Zero;
            return onto * (dot / ontoSqrMag);
        }

        public static XVector3 ProjectOnPlane(XVector3 vector, XVector3 normal)
        {
            return vector - Project(vector, normal);
        }

        public static float SignedAngle(XVector3 from, XVector3 to, XVector3 axis)
        {
            float angle = XVector3.Angle(from, to);
            float cross = XVector3.Dot(axis, XVector3.Cross(from, to));
            return cross < 0f ? -angle : angle;
        }

        public static XVector3 RotateAround(XVector3 point, XVector3 pivot, XVector3 eulerAngles)
        {
            XQuaternion rotation = XQuaternion.Euler(eulerAngles);
            XVector3 delta = point - pivot;
            delta = rotation * delta;
            return pivot + delta;
        }

        public static XVector3 Slerp(XVector3 a, XVector3 b, float t)
        {
            t = XMath.Clamp01(t);
            float dot = XVector3.Dot(a.Normalized, b.Normalized);
            dot = XMath.Clamp(dot, -1f, 1f);
            float theta = XTrigonometry.Acos(dot) * t;
            XVector3 relative = (b - a * dot).Normalized;
            return a * XTrigonometry.Cos(theta) + relative * XTrigonometry.Sin(theta);
        }

        public static XVector3 SlerpUnclamped(XVector3 a, XVector3 b, float t)
        {
            float dot = XVector3.Dot(a.Normalized, b.Normalized);
            dot = XMath.Clamp(dot, -1f, 1f);
            float theta = XTrigonometry.Acos(dot) * t;
            XVector3 relative = (b - a * dot).Normalized;
            return a * XTrigonometry.Cos(theta) + relative * XTrigonometry.Sin(theta);
        }
    }
}