using System;

namespace GameChangers.Tasks.Challenges
{
    public sealed class TimingNeedle
    {
        private readonly float speed;
        private double phase;

        public TimingNeedle(float speed, float zoneStart, float zoneWidth)
        {
            ValidateWidth(zoneWidth, 0.9f);
            if (!(speed > 0f) || float.IsInfinity(speed))
                throw new ArgumentOutOfRangeException(nameof(speed));
            if (!(zoneStart >= 0f && zoneStart <= 1f - zoneWidth))
                throw new ArgumentOutOfRangeException(nameof(zoneStart));

            this.speed = speed;
            ZoneStart = zoneStart;
            ZoneWidth = zoneWidth;
        }

        public float Position => (float)(phase <= 1d ? phase : 2d - phase);
        public float ZoneStart { get; }
        public float ZoneWidth { get; }
        public float ZoneEnd => ZoneStart + ZoneWidth;

        public void Tick(float deltaSeconds)
        {
            if (deltaSeconds > 0f && !float.IsInfinity(deltaSeconds))
                phase = (phase + (double)deltaSeconds * speed) % 2d;
        }

        public void Reset() => phase = 0d;

        public bool IsInZone(float position) => position >= ZoneStart && position <= ZoneEnd;

        public static float RandomZoneStart(float zoneWidth, Random random)
        {
            ValidateWidth(zoneWidth, 0.8f);
            if (random == null)
                throw new ArgumentNullException(nameof(random));

            return 0.1f + (0.8f - zoneWidth) * (float)random.NextDouble();
        }

        private static void ValidateWidth(float zoneWidth, float maximum)
        {
            if (!(zoneWidth > 0f && zoneWidth <= maximum))
                throw new ArgumentOutOfRangeException(nameof(zoneWidth));
        }
    }
}
