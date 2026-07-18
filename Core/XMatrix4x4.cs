using System;
using Xornity.Math;

namespace Xornity.Core
{
    public struct XMatrix4x4
    {
        public float m00, m01, m02, m03;
        public float m10, m11, m12, m13;
        public float m20, m21, m22, m23;
        public float m30, m31, m32, m33;

        public XMatrix4x4(
            float m00, float m01, float m02, float m03,
            float m10, float m11, float m12, float m13,
            float m20, float m21, float m22, float m23,
            float m30, float m31, float m32, float m33)
        {
            this.m00 = m00; this.m01 = m01; this.m02 = m02; this.m03 = m03;
            this.m10 = m10; this.m11 = m11; this.m12 = m12; this.m13 = m13;
            this.m20 = m20; this.m21 = m21; this.m22 = m22; this.m23 = m23;
            this.m30 = m30; this.m31 = m31; this.m32 = m32; this.m33 = m33;
        }

        public static XMatrix4x4 Identity => new XMatrix4x4(
            1, 0, 0, 0,
            0, 1, 0, 0,
            0, 0, 1, 0,
            0, 0, 0, 1
        );

        public static XMatrix4x4 Translate(XVector3 translation)
        {
            XMatrix4x4 result = Identity;
            result.m03 = translation.x;
            result.m13 = translation.y;
            result.m23 = translation.z;
            return result;
        }

        public static XMatrix4x4 Scale(XVector3 scale)
        {
            XMatrix4x4 result = Identity;
            result.m00 = scale.x;
            result.m11 = scale.y;
            result.m22 = scale.z;
            return result;
        }

        public static XMatrix4x4 RotateX(float angle)
        {
            float rad = XMath.Deg2Rad(angle);
            float c = XTrigonometry.Cos(rad);
            float s = XTrigonometry.Sin(rad);
            XMatrix4x4 result = Identity;
            result.m11 = c; result.m12 = -s;
            result.m21 = s; result.m22 = c;
            return result;
        }

        public static XMatrix4x4 RotateY(float angle)
        {
            float rad = XMath.Deg2Rad(angle);
            float c = XTrigonometry.Cos(rad);
            float s = XTrigonometry.Sin(rad);
            XMatrix4x4 result = Identity;
            result.m00 = c; result.m02 = s;
            result.m20 = -s; result.m22 = c;
            return result;
        }

        public static XMatrix4x4 RotateZ(float angle)
        {
            float rad = XMath.Deg2Rad(angle);
            float c = XTrigonometry.Cos(rad);
            float s = XTrigonometry.Sin(rad);
            XMatrix4x4 result = Identity;
            result.m00 = c; result.m01 = -s;
            result.m10 = s; result.m11 = c;
            return result;
        }

        public static XMatrix4x4 operator *(XMatrix4x4 a, XMatrix4x4 b)
        {
            return new XMatrix4x4(
                a.m00 * b.m00 + a.m01 * b.m10 + a.m02 * b.m20 + a.m03 * b.m30,
                a.m00 * b.m01 + a.m01 * b.m11 + a.m02 * b.m21 + a.m03 * b.m31,
                a.m00 * b.m02 + a.m01 * b.m12 + a.m02 * b.m22 + a.m03 * b.m32,
                a.m00 * b.m03 + a.m01 * b.m13 + a.m02 * b.m23 + a.m03 * b.m33,
                a.m10 * b.m00 + a.m11 * b.m10 + a.m12 * b.m20 + a.m13 * b.m30,
                a.m10 * b.m01 + a.m11 * b.m11 + a.m12 * b.m21 + a.m13 * b.m31,
                a.m10 * b.m02 + a.m11 * b.m12 + a.m12 * b.m22 + a.m13 * b.m32,
                a.m10 * b.m03 + a.m11 * b.m13 + a.m12 * b.m23 + a.m13 * b.m33,
                a.m20 * b.m00 + a.m21 * b.m10 + a.m22 * b.m20 + a.m23 * b.m30,
                a.m20 * b.m01 + a.m21 * b.m11 + a.m22 * b.m21 + a.m23 * b.m31,
                a.m20 * b.m02 + a.m21 * b.m12 + a.m22 * b.m22 + a.m23 * b.m32,
                a.m20 * b.m03 + a.m21 * b.m13 + a.m22 * b.m23 + a.m23 * b.m33,
                a.m30 * b.m00 + a.m31 * b.m10 + a.m32 * b.m20 + a.m33 * b.m30,
                a.m30 * b.m01 + a.m31 * b.m11 + a.m32 * b.m21 + a.m33 * b.m31,
                a.m30 * b.m02 + a.m31 * b.m12 + a.m32 * b.m22 + a.m33 * b.m32,
                a.m30 * b.m03 + a.m31 * b.m13 + a.m32 * b.m23 + a.m33 * b.m33
            );
        }

        public XVector3 MultiplyPoint(XVector3 point)
        {
            float x = m00 * point.x + m01 * point.y + m02 * point.z + m03;
            float y = m10 * point.x + m11 * point.y + m12 * point.z + m13;
            float z = m20 * point.x + m21 * point.y + m22 * point.z + m23;
            float w = m30 * point.x + m31 * point.y + m32 * point.z + m33;
            if (w != 1f && w != 0f)
            {
                x /= w; y /= w; z /= w;
            }
            return new XVector3(x, y, z);
        }
    }
}