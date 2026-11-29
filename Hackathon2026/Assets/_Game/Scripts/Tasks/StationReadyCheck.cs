using System;

namespace GameChangers.Tasks
{
    // Co-op stations open only when both players stand at the same station and press Interact.
    // The first player to press becomes the owner. Pure, so the rules have EditMode tests.
    public sealed class StationReadyCheck<TPlayer, TStation> where TPlayer : class where TStation : class
    {
        public TPlayer ReadyPlayer { get; private set; }
        public TStation Station { get; private set; }
        public bool IsWaiting => ReadyPlayer != null;

        public bool IsReady(TPlayer player) => player != null && ReadyPlayer == player;

        public ReadyCheckResult Press(TPlayer player, TStation station, out TPlayer owner)
        {
            if (player == null)
                throw new ArgumentNullException(nameof(player));
            if (station == null)
                throw new ArgumentNullException(nameof(station));

            owner = null;
            if (ReadyPlayer == null)
            {
                ReadyPlayer = player;
                Station = station;
                return ReadyCheckResult.Waiting;
            }

            if (ReadyPlayer == player)
            {
                if (Station == station)
                {
                    Clear();
                    return ReadyCheckResult.Unready;
                }

                Station = station;
                return ReadyCheckResult.Waiting;
            }

            if (Station != station)
                return ReadyCheckResult.Busy;

            owner = ReadyPlayer;
            Clear();
            return ReadyCheckResult.Start;
        }

        // The ready player walked away or the room changed: drop the ready state.
        public bool Leave(TPlayer player)
        {
            if (!IsReady(player))
                return false;
            Clear();
            return true;
        }

        public void Clear()
        {
            ReadyPlayer = null;
            Station = null;
        }
    }
}
