using GameChangers.Model;
using UnityEngine;

namespace GameChangers.Core
{
    public static class GameContext
    {
        public static GameConfig Config { get; private set; }
        public static Run Run { get; private set; }
        public static bool IsReady => Config != null && Run != null;

        /// <summary>Initializes the current run. Only GameBootstrap calls this method.</summary>
        internal static void Initialize(GameConfig config, Run run)
        {
            Config = config;
            Run = run;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void Reset()
        {
            Config = null;
            Run = null;
        }
    }
}
