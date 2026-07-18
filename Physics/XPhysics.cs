using Xornity.Core;
using Xornity.Transform;
using Xornity.Math;

namespace Xornity.Physics
{
    public static class XPhysics
    {
        public const float Gravity = -9.81f;
        public const float DefaultMass = 1f;

        public static XVector3 CalculateVelocity(XVector3 position, XVector3 target, float time)
        {
            XVector3 delta = target - position;
            return delta / time;
        }

        public static float CalculateJumpVelocity(float height, float gravity = Gravity)
        {
            return XMath.Sqrt(-2f * gravity * height);
        }

        public static float CalculateJumpTime(float height, float gravity = Gravity)
        {
            return XMath.Sqrt(2f * height / -gravity);
        }

        public static XVector3 ProjectileMotion(XVector3 start, XVector3 velocity, float time, float gravity = Gravity)
        {
            return new XVector3(
                start.x + velocity.x * time,
                start.y + velocity.y * time + 0.5f * gravity * time * time,
                start.z + velocity.z * time
            );
        }

        public static XVector3 Reflect(XVector3 direction, XVector3 normal)
        {
            return direction - 2f * XVector3.Dot(direction, normal) * normal;
        }

        public static bool RayIntersectsSphere(XVector3 origin, XVector3 direction, XVector3 sphereCenter, float sphereRadius)
        {
            XVector3 oc = origin - sphereCenter;
            float a = XVector3.Dot(direction, direction);
            float b = 2f * XVector3.Dot(oc, direction);
            float c = XVector3.Dot(oc, oc) - sphereRadius * sphereRadius;
            float discriminant = b * b - 4f * a * c;
            return discriminant >= 0f;
        }
    }
}