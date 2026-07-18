using System;
using System.Collections.Generic;
using Xornity.Core;

namespace Xornity.Utilities
{
    public class XComponent
    {
        protected XObject _gameObject;
        protected bool _enabled = true;

        public XObject GameObject => _gameObject;
        public bool Enabled { get => _enabled; set => _enabled = value; }

        public void SetGameObject(XObject gameObject)
        {
            _gameObject = gameObject;
            OnStart();
        }

        public virtual void OnStart() { }
        public virtual void OnUpdate() { }
        public virtual void OnFixedUpdate() { }
        public virtual void OnLateUpdate() { }
        public virtual void OnDestroy() { }

        public T GetComponent<T>() where T : XComponent
        {
            return _gameObject.GetComponent<T>();
        }

        public T[] GetComponents<T>() where T : XComponent
        {
            return _gameObject.GetComponents<T>();
        }

        public void Destroy()
        {
            _gameObject.RemoveComponent(this);
        }

        public override string ToString() => $"{GetType().Name} on {_gameObject?.Name ?? "null"}";
    }

    public class XMonoBehaviour : XComponent
    {
        public void StartCoroutine(IEnumerator<object> enumerator)
        {
            XCoroutine.Start(enumerator);
        }

        public void StopCoroutine(XCoroutine coroutine)
        {
            XCoroutine.Stop(coroutine);
        }

        public void StopAllCoroutines()
        {
            XCoroutine.StopAll();
        }

        public void Invoke(string methodName, float time)
        {
            XCoroutine.Start(InvokeCoroutine(methodName, time));
        }

        private IEnumerator<object> InvokeCoroutine(string methodName, float time)
        {
            yield return XCoroutine.WaitForSeconds(time);
            var method = GetType().GetMethod(methodName);
            if (method != null)
                method.Invoke(this, null);
        }

        public void InvokeRepeating(string methodName, float time, float repeatRate)
        {
            XCoroutine.Start(InvokeRepeatingCoroutine(methodName, time, repeatRate));
        }

        private IEnumerator<object> InvokeRepeatingCoroutine(string methodName, float time, float repeatRate)
        {
            yield return XCoroutine.WaitForSeconds(time);
            while (true)
            {
                var method = GetType().GetMethod(methodName);
                if (method != null)
                    method.Invoke(this, null);
                yield return XCoroutine.WaitForSeconds(repeatRate);
            }
        }

        public void CancelInvoke(string methodName) { }
        public void CancelInvoke() { }
    }
}