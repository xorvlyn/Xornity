using Xornity.Core;

namespace Xornity.Transform
{
    public class XRotation
    {
        private XQuaternion _localRotation;
        private XTransform _transform;

        public XRotation(XTransform transform)
        {
            _transform = transform;
            _localRotation = XQuaternion.Identity;
        }

        public XQuaternion LocalRotation
        {
            get => _localRotation;
            set => _localRotation = value;
        }

        public XQuaternion WorldRotation
        {
            get
            {
                if (_transform.Parent == null) return _localRotation;
                return _transform.Parent.Rotation * _localRotation;
            }
            set
            {
                if (_transform.Parent == null)
                    _localRotation = value;
                else
                    _localRotation = XQuaternion.Invert(_transform.Parent.Rotation) * value;
            }
        }

        public XVector3 LocalEulerAngles
        {
            get => _localRotation.ToEulerAngles();
            set => _localRotation = XQuaternion.Euler(value);
        }

        public XVector3 WorldEulerAngles
        {
            get => WorldRotation.ToEulerAngles();
            set => WorldRotation = XQuaternion.Euler(value);
        }

        public void Rotate(XVector3 eulerAngles)
        {
            _localRotation = XQuaternion.Euler(eulerAngles) * _localRotation;
        }

        public void RotateTowards(XQuaternion target, float maxDelta)
        {
            _localRotation = XQuaternion.RotateTowards(_localRotation, target, maxDelta);
        }

        public void LookAt(XVector3 target, XVector3 up = default)
        {
            if (up == default) up = XVector3.Up;
            XVector3 direction = target - _transform.Position;
            _localRotation = XQuaternion.LookRotation(direction, up);
        }

        public override string ToString() => $"Local Euler: {LocalEulerAngles}";
    }
}