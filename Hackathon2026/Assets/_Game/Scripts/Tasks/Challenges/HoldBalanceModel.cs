using System;

namespace GameChangers.Tasks.Challenges
{
    public sealed class HoldBalanceModel
    {
        private readonly double seconds;
        private readonly double acceleration;
        private readonly double gravity;
        private readonly double damping;
        private readonly double drain;
        private double position;
        private double velocity;
        private double progress;

        public HoldBalanceModel(float zoneStart, float zoneHeight, float seconds, float pushAcceleration,
            float gravity, float damping, float drainMultiplier)
        {
            if (!(zoneHeight > 0f && zoneHeight <= 0.8f)) throw new ArgumentOutOfRangeException(nameof(zoneHeight));
            if (!(zoneStart >= 0.1f && zoneStart <= 0.900001f - zoneHeight)) throw new ArgumentOutOfRangeException(nameof(zoneStart));
            ValidatePositive(seconds, nameof(seconds));
            ValidatePositive(pushAcceleration, nameof(pushAcceleration));
            ValidatePositive(gravity, nameof(gravity));
            ValidatePositive(damping, nameof(damping));
            if (!(drainMultiplier >= 0f) || float.IsInfinity(drainMultiplier))
                throw new ArgumentOutOfRangeException(nameof(drainMultiplier));

            ZoneStart = zoneStart;
            ZoneEnd = zoneStart + zoneHeight;
            this.seconds = seconds;
            acceleration = pushAcceleration;
            this.gravity = gravity;
            this.damping = damping;
            drain = drainMultiplier;
        }

        public float Position => (float)position;
        public float ZoneStart { get; }
        public float ZoneEnd { get; }
        public float Progress => (float)progress;
        public bool IsComplete => progress >= 1d;

        public void Tick(float deltaSeconds, bool held)
        {
            if (IsComplete || !(deltaSeconds > 0f) || float.IsInfinity(deltaSeconds))
                return;
            double remaining = deltaSeconds;
            double desiredSpeed = (held ? acceleration : -gravity) / damping;
            while (remaining > 0d && !IsComplete)
            {
                double step = Math.Min(1d / 120d, remaining);
                double blend = Math.Exp(-damping * step);
                position += desiredSpeed * step + (velocity - desiredSpeed) * (1d - blend) / damping;
                velocity = desiredSpeed + (velocity - desiredSpeed) * blend;
                if (position <= 0d || position >= 1d)
                {
                    position = Math.Max(0d, Math.Min(1d, position));
                    velocity = 0d;
                    // At an edge, holding the same direction cannot earn progress.
                    if ((position == 0d && !held) || (position == 1d && held))
                    {
                        progress = Math.Max(0d, progress - drain * remaining / seconds);
                        return;
                    }
                }
                progress += (position >= ZoneStart && position <= ZoneEnd ? 1d : -drain) * step / seconds;
                progress = Math.Max(0d, Math.Min(1d, progress));
                remaining -= step;
            }
        }

        private static void ValidatePositive(float value, string parameter)
        {
            if (!(value > 0f) || float.IsInfinity(value)) throw new ArgumentOutOfRangeException(parameter);
        }
    }
}
