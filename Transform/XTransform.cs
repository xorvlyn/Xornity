using Xornity.Core;
using Xornity.Math;

namespace Xornity.Transform
{
    public class XTransform
    {
        private XVector3 _position;
        private XQuaternion _rotation;
        private XVector3 _scale;
        private XTransform _parent;

        public XVector3 Position { get => _position; set => _position = value; }
        public XQuaternion Rotation { get => _rotation; set => _rotation = value; }
        public XVector3 Scale { get => _scale; set => _scale = value; }
        public XTransform Parent { get => _parent; set => _parent = value; }

        public XTransform()
        {
            _position = XVector3.Zero;
            _rotation = XQuaternion.Identity;
            _scale = XVector3.One;
        }

        public XTransform(XVector3 position, XQuaternion rotation, XVector3 scale)
        {
            _position = position;
            _rotation = rotation;
            _scale = scale;
        }

        public XVector3 Forward => _rotation * XVector3.Forward;
        public XVector3 Up => _rotation * XVector3.Up;
        public XVector3 Right => _rotation * XVector3.Right;

        public void Translate(XVector3 translation)
        {
            _position += translation;
        }

        public void Rotate(XVector3 eulerAngles)
        {
            _rotation = XQuaternion.Euler(eulerAngles) * _rotation;
        }

        public void LookAt(XVector3 target)
        {
            XVector3 direction = target - _position;
            _rotation = XQuaternion.LookRotation(direction);
        }

        public void SetPositionAndRotation(XVector3 position, XQuaternion rotation)
        {
            _position = position;
            _rotation = rotation;
        }

        public override string ToString()
        {
            return $"Position: {_position}, Rotation: {_rotation.ToEulerAngles()}, Scale: {_scale}";
        }
    }
}