using Xornity.Core;

namespace Xornity.Transform
{
    public class XPosition
    {
        private XVector3 _localPosition;
        private XTransform _transform;

        public XPosition(XTransform transform)
        {
            _transform = transform;
            _localPosition = XVector3.Zero;
        }

        public XVector3 LocalPosition
        {
            get => _localPosition;
            set => _localPosition = value;
        }

        public XVector3 WorldPosition
        {
            get
            {
                if (_transform.Parent == null) return _localPosition;
                return _transform.Parent.Position + _localPosition;
            }
            set
            {
                if (_transform.Parent == null)
                    _localPosition = value;
                else
                    _localPosition = value - _transform.Parent.Position;
            }
        }

        public static XPosition operator +(XPosition a, XVector3 b)
        {
            a._localPosition += b;
            return a;
        }

        public static XPosition operator -(XPosition a, XVector3 b)
        {
            a._localPosition -= b;
            return a;
        }

        public void SetLocalPosition(float x, float y, float z)
        {
            _localPosition = new XVector3(x, y, z);
        }

        public void MoveTowards(XVector3 target, float speed)
        {
            _localPosition = XVector3.MoveTowards(_localPosition, target, speed);
        }

        public float DistanceTo(XPosition other)
        {
            return XVector3.Distance(_localPosition, other._localPosition);
        }

        public override string ToString() => $"Local: {_localPosition}";
    }
}