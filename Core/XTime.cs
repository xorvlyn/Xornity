using System;

namespace Xornity.Core
{
    public static class XTime
    {
        private static float _startTime = 0f;
        private static float _deltaTime = 0.01666f;
        private static float _fixedDeltaTime = 0.02f;
        private static float _timeScale = 1f;
        private static float _lastFrameTime = 0f;

        public static float Time => (float)(DateTime.Now - DateTime.Today).TotalSeconds - _startTime;
        public static float DeltaTime => _deltaTime * _timeScale;
        public static float FixedDeltaTime => _fixedDeltaTime * _timeScale;
        public static float TimeScale { get => _timeScale; set => _timeScale = value; }
        public static float UnscaledDeltaTime => _deltaTime;
        public static float UnscaledTime => (float)(DateTime.Now - DateTime.Today).TotalSeconds - _startTime;

        public static int FrameCount { get; private set; }

        public static void SetStartTime()
        {
            _startTime = (float)(DateTime.Now - DateTime.Today).TotalSeconds;
        }

        public static void UpdateDeltaTime()
        {
            float currentTime = (float)(DateTime.Now - DateTime.Today).TotalSeconds;
            _deltaTime = currentTime - _lastFrameTime;
            _lastFrameTime = currentTime;
            FrameCount++;
        }

        public static void SetFixedDeltaTime(float fixedDeltaTime)
        {
            _fixedDeltaTime = fixedDeltaTime;
        }
    }
}