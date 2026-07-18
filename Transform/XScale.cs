using Xornity.Core;

namespace Xornity.Transform
{
    public class XScale
    {
        private XVector3 _localScale;
        private XTransform _transform;

        public XScale(XTransform transform)
        {
            _transform = transform;
            _localScale = XVector3.One;
        }

        public XVector3 LocalScale
        {
            get => _localScale;
            set => _localScale = value;
        }

        public XVector3 WorldScale
        {
            get
            {
                if (_transform.Parent == null) return _localScale;
                return new XVector3(
                    _localScale.x * _transform.Parent.Scale.x,
                    _localScale.y * _transform.Parent.Scale.y,
                    _localScale.z * _transform.Parent.Scale.z
                );
            }
        }

        public void SetScale(float x, float y, float z)
        {
            _localScale = new XVector3(x, y, z);
        }

        public void ScaleBy(float factor)
        {
            _localScale *= factor;
        }

        public static XScale operator *(XScale a, float b)
        {
            a._localScale *= b;
            return a;
        }

        public override string ToString() => $"Local: {_localScale}";
    }
}