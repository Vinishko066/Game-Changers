using System;

namespace GameChangers.Tasks.Challenges
{
    public sealed class ChallengeTimer
    {
        private double remaining;

        public ChallengeTimer(float seconds)
        {
            if (seconds < 0f || float.IsInfinity(seconds) || float.IsNaN(seconds))
                throw new ArgumentOutOfRangeException(nameof(seconds));
            LimitSeconds = seconds;
        }

        public float LimitSeconds { get; }
        public float Remaining => (float)remaining;
        public bool IsRunning { get; private set; }
        public bool IsExpired { get; private set; }

        public void Start() => Restart();

        public void Restart()
        {
            remaining = LimitSeconds;
            IsExpired = false;
            IsRunning = LimitSeconds > 0f;
        }

        public void Pause() => IsRunning = false;

        public void Resume() => IsRunning = remaining > 0d && !IsExpired;

        public void Tick(float deltaSeconds)
        {
            if (!IsRunning || !(deltaSeconds > 0f))
                return;
            remaining = Math.Max(0d, remaining - deltaSeconds);
            if (remaining > 0d)
                return;
            IsExpired = true;
            IsRunning = false;
        }
    }
}
