using Xornity.Core;
using Xornity.Math;

namespace Xornity.Physics
{
    public static class XCollision
    {
        public struct RaycastHit
        {
            public XVector3 Point;
            public XVector3 Normal;
            public float Distance;
        }

        public static bool LineIntersectsLine(XVector2 p1, XVector2 p2, XVector2 p3, XVector2 p4, out XVector2 intersection)
        {
            intersection = XVector2.Zero;
            float d1 = (p4.x - p3.x) * (p1.y - p3.y) - (p4.y - p3.y) * (p1.x - p3.x);
            float d2 = (p4.x - p3.x) * (p2.y - p3.y) - (p4.y - p3.y) * (p2.x - p3.x);
            if ((d1 > 0f && d2 > 0f) || (d1 < 0f && d2 < 0f)) return false;
            float d3 = (p2.x - p1.x) * (p3.y - p1.y) - (p2.y - p1.y) * (p3.x - p1.x);
            float d4 = (p2.x - p1.x) * (p4.y - p1.y) - (p2.y - p1.y) * (p4.x - p1.x);
            if ((d3 > 0f && d4 > 0f) || (d3 < 0f && d4 < 0f)) return false;
            float t = d1 / (d1 - d2);
            intersection = p1 + (p2 - p1) * t;
            return true;
        }

        public static bool CircleIntersectsCircle(XVector2 center1, float radius1, XVector2 center2, float radius2)
        {
            float distance = XVector2.Distance(center1, center2);
            return distance <= radius1 + radius2;
        }

        public static bool PointInCircle(XVector2 point, XVector2 center, float radius)
        {
            return XVector2.Distance(point, center) <= radius;
        }

        public static bool PointInTriangle(XVector2 point, XVector2 a, XVector2 b, XVector2 c)
        {
            float d1 = Sign(point, a, b);
            float d2 = Sign(point, b, c);
            float d3 = Sign(point, c, a);
            bool hasNeg = (d1 < 0f) || (d2 < 0f) || (d3 < 0f);
            bool hasPos = (d1 > 0f) || (d2 > 0f) || (d3 > 0f);
            return !(hasNeg && hasPos);
        }

        private static float Sign(XVector2 p1, XVector2 p2, XVector2 p3)
        {
            return (p1.x - p3.x) * (p2.y - p3.y) - (p2.x - p3.x) * (p1.y - p3.y);
        }

        public static bool AABBIntersectsAABB(XVector2 min1, XVector2 max1, XVector2 min2, XVector2 max2)
        {
            return min1.x <= max2.x && max1.x >= min2.x &&
                   min1.y <= max2.y && max1.y >= min2.y;
        }

        public static bool PointInAABB(XVector2 point, XVector2 min, XVector2 max)
        {
            return point.x >= min.x && point.x <= max.x &&
                   point.y >= min.y && point.y <= max.y;
        }

        public static bool RayIntersectsSphere(XVector3 origin, XVector3 direction, XVector3 center, float radius, out RaycastHit hit)
        {
            hit = new RaycastHit();
            XVector3 oc = origin - center;
            float a = XVector3.Dot(direction, direction);
            float b = 2f * XVector3.Dot(oc, direction);
            float c = XVector3.Dot(oc, oc) - radius * radius;
            float discriminant = b * b - 4f * a * c;
            if (discriminant < 0f) return false;
            float t = (-b - XMath.Sqrt(discriminant)) / (2f * a);
            if (t < 0f) t = (-b + XMath.Sqrt(discriminant)) / (2f * a);
            if (t < 0f) return false;
            hit.Point = origin + direction * t;
            hit.Normal = (hit.Point - center).Normalized;
            hit.Distance = t;
            return true;
        }
    }
}