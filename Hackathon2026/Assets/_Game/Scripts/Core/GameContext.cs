using GameChangers.Model;
using GameChangers.TimeTravel;
using UnityEngine;

namespace GameChangers.Core
{
    public static class GameContext
    {
        public static GameConfig Config { get; private set; }
        public static Run Run { get; private set; }
        public static TimeTravelSystem TimeTravel { get; private set; }
        public static bool IsReady => Config != null && Run != null;

        /// <summary>Initializes the current run. Only GameBootstrap calls this method.</summary>
        internal static void Initialize(GameConfig config, Run run, TimeTravelSystem timeTravel)
        {
            Config = config;
            Run = run;
            TimeTravel = timeTravel;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void Reset() => Clear();

        internal static void Clear()
        {
            Config = null;
            Run = null;
            TimeTravel = null;
        }
    }
}
