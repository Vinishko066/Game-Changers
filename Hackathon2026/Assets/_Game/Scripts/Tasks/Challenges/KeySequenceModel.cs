using System;
using UnityEngine;

namespace GameChangers.Tasks.Challenges
{
    public sealed class KeySequenceModel
    {
        private readonly SequenceDirection[] keys;

        public KeySequenceModel(int length, System.Random random, KeySequenceModel avoid = null,
            SequenceDirection? avoidFirst = null)
        {
            if (length < OptionChallenge.MinSequenceLength || length > OptionChallenge.MaxSequenceLength)
                throw new ArgumentOutOfRangeException(nameof(length));
            if (random == null)
                throw new ArgumentNullException(nameof(random));
            if (avoid != null && avoid.Length != length)
                throw new ArgumentException("The avoided sequence must have the same length.", nameof(avoid));

            keys = new SequenceDirection[length];
            var candidates = new SequenceDirection[4];
            for (int index = 0; index < keys.Length; index++)
            {
                int count = 0;
                for (int value = 0; value < candidates.Length; value++)
                {
                    var key = (SequenceDirection)value;
                    if ((index > 0 && key == keys[index - 1]) || (avoid != null && key == avoid.keys[index]) ||
                        (index == 0 && key == avoidFirst))
                        continue;
                    candidates[count++] = key;
                }
                keys[index] = candidates[random.Next(count)];
            }
        }

        public int Length => keys.Length;
        public int Progress { get; private set; }
        public bool IsComplete => Progress == Length;

        public SequenceDirection GetKey(int index) => keys[index];

        public SequenceInputResult Input(SequenceDirection key)
        {
            if (IsComplete)
                return SequenceInputResult.Completed;

            if (key != GetKey(Progress))
            {
                Reset();
                return SequenceInputResult.Wrong;
            }

            Progress++;
            return IsComplete ? SequenceInputResult.Completed : SequenceInputResult.Correct;
        }

        public void Reset() => Progress = 0;

        public static bool TryGetDirection(Vector2 vector, out SequenceDirection direction)
        {
            float horizontal = Math.Abs(vector.x);
            float vertical = Math.Abs(vector.y);
            float major = Math.Max(horizontal, vertical);
            float minor = Math.Min(horizontal, vertical);

            direction = default;
            if (major < 0.5f || minor >= 0.3f * major)
                return false;

            if (vertical > horizontal)
                direction = vector.y > 0f ? SequenceDirection.Up : SequenceDirection.Down;
            else
                direction = vector.x < 0f ? SequenceDirection.Left : SequenceDirection.Right;
            return true;
        }
    }
}
