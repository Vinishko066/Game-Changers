using System;
using UnityEngine;

namespace GameChangers.Tasks.Challenges
{
    [Serializable]
    public sealed class HelperChallenge
    {
        [SerializeField] private ChallengeKind kind;
        [SerializeField, Min(0f)] private float timeLimitSeconds = 10f;
        [SerializeField, Range(0.01f, 1f)] private float mashFill = 0.08f;
        [SerializeField, Min(0f)] private float mashDecay = 0.25f;
        [SerializeField, Range(0.01f, 0.8f)] private float balanceZoneHeight = 0.28f;
        [SerializeField, Min(0.01f)] private float balanceSeconds = 3f;
        [SerializeField, Min(0.01f)] private float pushAcceleration = 7f;
        [SerializeField, Min(0.01f)] private float gravity = 5f;
        [SerializeField, Min(0.01f)] private float damping = 8f;
        [SerializeField, Min(0f)] private float drainMultiplier = 0.5f;

        public ChallengeKind Kind => kind;
        public float TimeLimitSeconds => timeLimitSeconds;
        public float MashFill => mashFill;
        public float MashDecay => mashDecay;
        public float BalanceZoneHeight => balanceZoneHeight;
        public float BalanceSeconds => balanceSeconds;
        public float PushAcceleration => pushAcceleration;
        public float Gravity => gravity;
        public float Damping => damping;
        public float DrainMultiplier => drainMultiplier;
    }
}
