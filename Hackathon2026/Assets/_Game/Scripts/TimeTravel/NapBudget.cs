namespace GameChangers.TimeTravel
{
    // How many naps into the Future a run allows. The way back to the Now is always free.
    public sealed class NapBudget
    {
        public NapBudget(int limit) => Limit = limit < 0 ? 0 : limit;

        // 0 means no limit.
        public int Limit { get; }
        public int Used { get; private set; }
        public bool IsLimited => Limit > 0;
        public int Left => IsLimited ? Limit - Used : int.MaxValue;

        public bool CanTravelFrom(TimeLayer from) => from == TimeLayer.Future || Left > 0;

        // Call when a trip starts. Returns false (and spends nothing) when the trip is not allowed.
        public bool TrySpend(TimeLayer from)
        {
            if (!CanTravelFrom(from))
                return false;
            if (from == TimeLayer.Now && IsLimited)
                Used++;
            return true;
        }
    }
}
