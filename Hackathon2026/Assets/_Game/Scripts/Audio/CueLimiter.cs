using System;
using System.Collections.Generic;

namespace GameChangers.Audio
{
    public sealed class CueLimiter
    {
        private readonly double minInterval;
        private readonly int maxVoices;
        private readonly double voiceWindow;
        private readonly Queue<double> recentPlays = new Queue<double>();
        private readonly Dictionary<int, double> lastPlayByKey = new Dictionary<int, double>();
        private double lastObservedTime = double.NegativeInfinity;

        public CueLimiter(double minInterval, int maxVoices, double voiceWindow)
        {
            if (double.IsNaN(minInterval) || double.IsInfinity(minInterval) || minInterval <= 0)
                throw new ArgumentOutOfRangeException(nameof(minInterval));
            if (maxVoices <= 0)
                throw new ArgumentOutOfRangeException(nameof(maxVoices));
            if (double.IsNaN(voiceWindow) || double.IsInfinity(voiceWindow) || voiceWindow <= 0)
                throw new ArgumentOutOfRangeException(nameof(voiceWindow));

            this.minInterval = minInterval;
            this.maxVoices = maxVoices;
            this.voiceWindow = voiceWindow;
        }

        public bool TryPlay(int key, double now)
        {
            if (double.IsNaN(now) || double.IsInfinity(now) || now < lastObservedTime)
                return false;
            lastObservedTime = now;

            while (recentPlays.Count > 0 && now >= recentPlays.Peek() + voiceWindow)
                recentPlays.Dequeue();
            if (recentPlays.Count >= maxVoices ||
                (lastPlayByKey.TryGetValue(key, out double last) && now < last + minInterval))
                return false;

            recentPlays.Enqueue(now);
            lastPlayByKey[key] = now;
            return true;
        }
    }
}
