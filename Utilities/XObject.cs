using System;
using System.Collections.Generic;
using Xornity.Core;

namespace Xornity.Utilities
{
    public class XObject
    {
        private static List<XObject> _allObjects = new List<XObject>();

        private string _name;
        private bool _isDestroyed;
        private XObject _parent;
        private List<XObject> _children;
        private List<XComponent> _components;

        public string Name { get => _name; set => _name = value; }
        public bool IsDestroyed => _isDestroyed;
        public XObject Parent => _parent;

        public XObject()
        {
            _name = "XObject";
            _isDestroyed = false;
            _children = new List<XObject>();
            _components = new List<XComponent>();
            _allObjects.Add(this);
        }

        public XObject(string name)
        {
            _name = name;
            _isDestroyed = false;
            _children = new List<XObject>();
            _components = new List<XComponent>();
            _allObjects.Add(this);
        }

        public virtual void Destroy()
        {
            _isDestroyed = true;
            _allObjects.Remove(this);
            if (_parent != null)
                _parent._children.Remove(this);
            foreach (var child in _children)
                child.Destroy();
            foreach (var component in _components)
                component.OnDestroy();
            _children.Clear();
            _components.Clear();
        }

        public static T FindObjectOfType<T>() where T : XObject
        {
            foreach (var obj in _allObjects)
                if (obj is T) return (T)obj;
            return null;
        }

        public static T[] FindObjectsOfType<T>() where T : XObject
        {
            List<T> results = new List<T>();
            foreach (var obj in _allObjects)
                if (obj is T) results.Add((T)obj);
            return results.ToArray();
        }

        public static XObject Find(string name)
        {
            foreach (var obj in _allObjects)
                if (obj._name == name) return obj;
            return null;
        }

        public static XObject[] FindObjectsByName(string name)
        {
            List<XObject> results = new List<XObject>();
            foreach (var obj in _allObjects)
                if (obj._name == name) results.Add(obj);
            return results.ToArray();
        }

        public T AddComponent<T>() where T : XComponent, new()
        {
            T component = new T();
            component.SetGameObject(this);
            _components.Add(component);
            return component;
        }

        public T GetComponent<T>() where T : XComponent
        {
            foreach (var c in _components)
                if (c is T) return (T)c;
            return null;
        }

        public T[] GetComponents<T>() where T : XComponent
        {
            List<T> results = new List<T>();
            foreach (var c in _components)
                if (c is T) results.Add((T)c);
            return results.ToArray();
        }

        public void AddComponentInternal(XComponent component)
        {
            _components.Add(component);
            component.SetGameObject(this);
        }

        public void RemoveComponent(XComponent component)
        {
            _components.Remove(component);
            component.OnDestroy();
        }

        public virtual void Update() { }
        public virtual void FixedUpdate() { }
        public virtual void LateUpdate() { }

        public override string ToString() => $"XObject: {_name} (Alive: {!_isDestroyed})";
    }
}