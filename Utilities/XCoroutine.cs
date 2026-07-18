using System;
using System.Collections.Generic;
using Xornity.Core;

namespace Xornity.Utilities
{
    public class XCoroutine
    {
        private static List<XCoroutine> _runningCoroutines = new List<XCoroutine>();

        private IEnumerator<object> _enumerator;
        private bool _isRunning;

        public bool IsRunning => _isRunning;

        private XCoroutine(IEnumerator<object> enumerator)
        {
            _enumerator = enumerator;
            _isRunning = true;
        }

        public static XCoroutine Start(IEnumerator<object> enumerator)
        {
            XCoroutine coroutine = new XCoroutine(enumerator);
            _runningCoroutines.Add(coroutine);
            return coroutine;
        }

        public static void Stop(XCoroutine coroutine)
        {
            coroutine._isRunning = false;
            _runningCoroutines.Remove(coroutine);
        }

        public static void UpdateAll()
        {
            for (int i = _runningCoroutines.Count - 1; i >= 0; i--)
            {
                XCoroutine coroutine = _runningCoroutines[i];
                if (!coroutine._isRunning)
                {
                    _runningCoroutines.RemoveAt(i);
                    continue;
                }
                try
                {
                    if (!coroutine._enumerator.MoveNext())
                    {
                        coroutine._isRunning = false;
                        _runningCoroutines.RemoveAt(i);
                    }
                }
                catch (Exception e)
                {
                    XDebug.LogError($"Coroutine error: {e.Message}");
                    coroutine._isRunning = false;
                    _runningCoroutines.RemoveAt(i);
                }
            }
        }

        public static void StopAll()
        {
            foreach (var coroutine in _runningCoroutines)
                coroutine._isRunning = false;
            _runningCoroutines.Clear();
        }

        public static IEnumerator<object> WaitForSeconds(float seconds)
        {
            float startTime = XTime.UnscaledTime;
            while (XTime.UnscaledTime < startTime + seconds)
                yield return null;
        }

        public static IEnumerator<object> WaitForEndOfFrame()
        {
            yield return null;
        }

        public static IEnumerator<object> WaitForFixedUpdate()
        {
            float targetTime = XTime.Time + XTime.FixedDeltaTime;
            while (XTime.Time < targetTime)
                yield return null;
        }
    }
}