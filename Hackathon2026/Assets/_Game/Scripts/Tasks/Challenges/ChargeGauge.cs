using System;

namespace GameChangers.Tasks.Challenges
{
    public sealed class ChargeGauge
    {
        private readonly float chargeSeconds;
        private readonly int zoneCount;
        private double elapsed;

        public ChargeGauge(float chargeSeconds, int zoneCount)
        {
            if (!(chargeSeconds > 0f) || float.IsInfinity(chargeSeconds))
                throw new ArgumentOutOfRangeException(nameof(chargeSeconds));
            if (zoneCount < 2 || zoneCount > 6)
                throw new ArgumentOutOfRangeException(nameof(zoneCount));

            this.chargeSeconds = chargeSeconds;
            this.zoneCount = zoneCount;
        }

        public float Value => (float)(elapsed / chargeSeconds);
        // Keep the elapsed-time precision at exact zone boundaries.
        public int ZoneIndex => Math.Min(zoneCount - 1, (int)(elapsed * zoneCount / chargeSeconds));
        public bool IsCharging { get; private set; }

        public void StartCharge() => IsCharging = true;

        public void Tick(float deltaSeconds)
        {
            if (IsCharging && deltaSeconds > 0f)
                elapsed = Math.Min(chargeSeconds, elapsed + deltaSeconds);
        }

        public void Abort()
        {
            elapsed = 0;
            IsCharging = false;
        }

        public int? Release()
        {
            if (!IsCharging)
                return null;

            int zone = ZoneIndex;
            Abort();
            return zone;
        }
    }
}
