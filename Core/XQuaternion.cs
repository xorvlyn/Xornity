using System;
using Xornity.Math;

namespace Xornity.Core
{
    public struct XQuaternion
    {
        public float x, y, z, w;

        public XQuaternion(float x, float y, float z, float w)
        {
            this.x = x; this.y = y; this.z = z; this.w = w;
        }

        public float Magnitude => XMath.Sqrt(x * x + y * y + z * z + w * w);

        public XQuaternion Normalized
        {
            get
            {
                float mag = Magnitude;
                if (mag == 0f) return Identity;
                return new XQuaternion(x / mag, y / mag, z / mag, w / mag);
            }
        }

        public static XQuaternion Identity => new XQuaternion(0f, 0f, 0f, 1f);

        public void Normalize()
        {
            float mag = Magnitude;
            if (mag == 0f) return;
            x /= mag; y /= mag; z /= mag; w /= mag;
        }

        // INVERSE QUATERNION - Property
        public XQuaternion Inverse
        {
            get
            {
                float magSqr = x * x + y * y + z * z + w * w;
                if (magSqr == 0f) return Identity;
                return new XQuaternion(-x / magSqr, -y / magSqr, -z / magSqr, w / magSqr);
            }
        }

        public static XQuaternion Invert(XQuaternion q)
        {
            return q.Inverse;
        }

        public XVector3 ToEulerAngles()
        {
            float pitch, yaw, roll;

            float sinr_cosp = 2f * (w * x + y * z);
            float cosr_cosp = 1f - 2f * (x * x + y * y);
            roll = XTrigonometry.Atan2(sinr_cosp, cosr_cosp);

            float sinp = 2f * (w * y - z * x);
            if (XMath.Abs(sinp) >= 1f)
                pitch = XMath.Sign(sinp) * XMath.PIDiv2;
            else
                pitch = XTrigonometry.Asin(sinp);

            float siny_cosp = 2f * (w * z + x * y);
            float cosy_cosp = 1f - 2f * (y * y + z * z);
            yaw = XTrigonometry.Atan2(siny_cosp, cosy_cosp);

            return new XVector3(
                XMath.Rad2Deg(pitch),
                XMath.Rad2Deg(yaw),
                XMath.Rad2Deg(roll)
            );
        }

        public static XQuaternion operator *(XQuaternion a, XQuaternion b)
        {
            return new XQuaternion(
                a.w * b.x + a.x * b.w + a.y * b.z - a.z * b.y,
                a.w * b.y - a.x * b.z + a.y * b.w + a.z * b.x,
                a.w * b.z + a.x * b.y - a.y * b.x + a.z * b.w,
                a.w * b.w - a.x * b.x - a.y * b.y - a.z * b.z
            );
        }

        public static XVector3 operator *(XQuaternion q, XVector3 v)
        {
            // Rotate a vector by a quaternion
            XQuaternion vq = new XQuaternion(v.x, v.y, v.z, 0f);
            XQuaternion result = q * vq * q.Inverse;
            return new XVector3(result.x, result.y, result.z);
        }

        public static XQuaternion Euler(float x, float y, float z)
        {
            float pitch = XMath.Deg2Rad(x);
            float yaw = XMath.Deg2Rad(y);
            float roll = XMath.Deg2Rad(z);

            float cy = XTrigonometry.Cos(yaw * 0.5f);
            float sy = XTrigonometry.Sin(yaw * 0.5f);
            float cp = XTrigonometry.Cos(pitch * 0.5f);
            float sp = XTrigonometry.Sin(pitch * 0.5f);
            float cr = XTrigonometry.Cos(roll * 0.5f);
            float sr = XTrigonometry.Sin(roll * 0.5f);

            return new XQuaternion(
                sr * cp * cy - cr * sp * sy,
                cr * sp * cy + sr * cp * sy,
                cr * cp * sy - sr * sp * cy,
                cr * cp * cy + sr * sp * sy
            );
        }

        public static XQuaternion Euler(XVector3 euler) => Euler(euler.x, euler.y, euler.z);

        public static XQuaternion LookRotation(XVector3 forward, XVector3 up = default)
        {
            if (up == default) up = XVector3.Up;

            XVector3 forwardNorm = forward.Normalized;
            XVector3 upNorm = up.Normalized;

            XVector3 right = XVector3.Cross(upNorm, forwardNorm);
            upNorm = XVector3.Cross(forwardNorm, right);
            right = right.Normalized;
            upNorm = upNorm.Normalized;

            float m00 = right.x, m01 = right.y, m02 = right.z;
            float m10 = upNorm.x, m11 = upNorm.y, m12 = upNorm.z;
            float m20 = forwardNorm.x, m21 = forwardNorm.y, m22 = forwardNorm.z;

            float tr = m00 + m11 + m22;
            float qw, qx, qy, qz;

            if (tr > 0f)
            {
                float S = XMath.Sqrt(tr + 1f) * 2f;
                qw = 0.25f * S;
                qx = (m21 - m12) / S;
                qy = (m02 - m20) / S;
                qz = (m10 - m01) / S;
            }
            else if (m00 > m11 && m00 > m22)
            {
                float S = XMath.Sqrt(1f + m00 - m11 - m22) * 2f;
                qw = (m21 - m12) / S;
                qx = 0.25f * S;
                qy = (m01 + m10) / S;
                qz = (m02 + m20) / S;
            }
            else if (m11 > m22)
            {
                float S = XMath.Sqrt(1f + m11 - m00 - m22) * 2f;
                qw = (m02 - m20) / S;
                qx = (m01 + m10) / S;
                qy = 0.25f * S;
                qz = (m12 + m21) / S;
            }
            else
            {
                float S = XMath.Sqrt(1f + m22 - m00 - m11) * 2f;
                qw = (m10 - m01) / S;
                qx = (m02 + m20) / S;
                qy = (m12 + m21) / S;
                qz = 0.25f * S;
            }

            return new XQuaternion(qx, qy, qz, qw).Normalized;
        }

        public static XQuaternion Slerp(XQuaternion a, XQuaternion b, float t)
        {
            t = XMath.Clamp01(t);

            float dot = a.x * b.x + a.y * b.y + a.z * b.z + a.w * b.w;

            if (dot < 0f)
            {
                b = new XQuaternion(-b.x, -b.y, -b.z, -b.w);
                dot = -dot;
            }

            if (dot > 0.9995f)
            {
                XQuaternion result = new XQuaternion(
                    a.x + (b.x - a.x) * t,
                    a.y + (b.y - a.y) * t,
                    a.z + (b.z - a.z) * t,
                    a.w + (b.w - a.w) * t
                );
                float mag = result.Magnitude;
                if (mag > 0f) { result.x /= mag; result.y /= mag; result.z /= mag; result.w /= mag; }
                return result;
            }

            float theta = XTrigonometry.Acos(dot);
            float sinTheta = XTrigonometry.Sin(theta);

            if (sinTheta < 0.0001f)
            {
                XQuaternion result = new XQuaternion(
                    a.x + (b.x - a.x) * t,
                    a.y + (b.y - a.y) * t,
                    a.z + (b.z - a.z) * t,
                    a.w + (b.w - a.w) * t
                );
                float mag = result.Magnitude;
                if (mag > 0f) { result.x /= mag; result.y /= mag; result.z /= mag; result.w /= mag; }
                return result;
            }

            float t1 = XTrigonometry.Sin((1f - t) * theta) / sinTheta;
            float t2 = XTrigonometry.Sin(t * theta) / sinTheta;

            return new XQuaternion(
                a.x * t1 + b.x * t2,
                a.y * t1 + b.y * t2,
                a.z * t1 + b.z * t2,
                a.w * t1 + b.w * t2
            );
        }

        public static XQuaternion Lerp(XQuaternion a, XQuaternion b, float t)
        {
            t = XMath.Clamp01(t);

            float dot = a.x * b.x + a.y * b.y + a.z * b.z + a.w * b.w;

            if (dot < 0f)
            {
                b = new XQuaternion(-b.x, -b.y, -b.z, -b.w);
                dot = -dot;
            }

            XQuaternion result = new XQuaternion(
                a.x + (b.x - a.x) * t,
                a.y + (b.y - a.y) * t,
                a.z + (b.z - a.z) * t,
                a.w + (b.w - a.w) * t
            );

            float mag = result.Magnitude;
            if (mag > 0f) { result.x /= mag; result.y /= mag; result.z /= mag; result.w /= mag; }
            return result;
        }

        public static XQuaternion RotateTowards(XQuaternion from, XQuaternion to, float maxDelta)
        {
            float angle = Angle(from, to);
            if (angle == 0f) return to;
            float t = XMath.Min(1f, maxDelta / angle);
            return Slerp(from, to, t);
        }

        public static float Angle(XQuaternion a, XQuaternion b)
        {
            float dot = a.x * b.x + a.y * b.y + a.z * b.z + a.w * b.w;
            dot = XMath.Clamp(dot, -1f, 1f);
            return XTrigonometry.Acos(dot) * 2f;
        }

        public override string ToString() => $"({x}, {y}, {z}, {w})";
    }
}