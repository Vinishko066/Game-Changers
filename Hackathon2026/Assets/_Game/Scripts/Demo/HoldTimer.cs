using System;

namespace GameChangers.Demo
{
    // Counts how long a button stays down. Letting go starts over, so a quick tap never adds up to a quit.
    public sealed class HoldTimer
    {
        public HoldTimer(float seconds)
        {
            if (!(seconds > 0f) || float.IsInfinity(seconds))
                throw new ArgumentOutOfRangeException(nameof(seconds), seconds, "Hold time must be positive and finite.");
            Seconds = seconds;
        }

        public float Seconds { get; }
        public float Held { get; private set; }
        public float Progress => Math.Min(1f, Held / Seconds);
        public bool IsComplete { get; private set; }

        // Returns true only on the tick that completes the hold.
        public bool Tick(bool held, float deltaSeconds)
        {
            if (IsComplete)
                return false;
            if (!held)
            {
                Held = 0f;
                return false;
            }

            if (deltaSeconds > 0f)
                Held += deltaSeconds;
            if (Held < Seconds)
                return false;

            IsComplete = true;
            return true;
        }
    }
}
