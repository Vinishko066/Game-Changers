using System;

namespace GameChangers.Tasks.Challenges
{
    public sealed class MashMeter
    {
        private readonly float fillPerPress;
        private readonly float decayPerSecond;

        public MashMeter(float fillPerPress, float decayPerSecond)
        {
            if (!(fillPerPress > 0f && fillPerPress <= 1f))
                throw new ArgumentOutOfRangeException(nameof(fillPerPress));
            if (!(decayPerSecond >= 0f))
                throw new ArgumentOutOfRangeException(nameof(decayPerSecond));

            this.fillPerPress = fillPerPress;
            this.decayPerSecond = decayPerSecond;
        }

        public float Value { get; private set; }
        public bool IsFull => Value >= 1f;

        public void Press()
        {
            if (!IsFull)
                Value = Math.Min(1f, Value + fillPerPress);
        }

        public void Tick(float deltaSeconds)
        {
            if (!IsFull && deltaSeconds > 0f && decayPerSecond > 0f)
                Value = Math.Max(0f, Value - decayPerSecond * deltaSeconds);
        }

        public void Reset() => Value = 0f;
    }
}
