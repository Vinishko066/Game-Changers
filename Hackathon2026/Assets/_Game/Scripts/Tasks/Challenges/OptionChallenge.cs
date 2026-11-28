using System;
using UnityEngine;

namespace GameChangers.Tasks.Challenges
{
    [Serializable]
    public sealed class OptionChallenge
    {
        public const int MaxSequenceLength = 8;
        public const int MinSequenceLength = 5;

        [SerializeField] private ChallengeKind kind;
        [SerializeField, Range(0.01f, 1f)] private float mashFillPerPress = 0.08f;
        [SerializeField, Min(0f)] private float mashDecayPerSecond = 0.25f;
        [SerializeField, Range(MinSequenceLength, MaxSequenceLength)] private int sequenceLength = MinSequenceLength;
        [SerializeField, Range(0.01f, 0.8f)] private float timingZoneWidth = 0.25f;
        [SerializeField, Min(0.01f)] private float timingSpeed = 1f;
        [SerializeField, Min(0f)] private float coopTimeLimitSeconds;
        [SerializeField] private HelperChallenge helper = new HelperChallenge();

        public ChallengeKind Kind => kind;
        public float MashFillPerPress => mashFillPerPress;
        public float MashDecayPerSecond => mashDecayPerSecond;
        public int SequenceLength => Mathf.Clamp(sequenceLength, MinSequenceLength, MaxSequenceLength);
        public float TimingZoneWidth => timingZoneWidth;
        public float TimingSpeed => timingSpeed;
        public float CoopTimeLimitSeconds => coopTimeLimitSeconds;
        public HelperChallenge Helper => helper;
    }
}
