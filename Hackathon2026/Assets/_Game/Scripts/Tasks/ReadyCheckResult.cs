namespace GameChangers.Tasks
{
    public enum ReadyCheckResult
    {
        // This player is now ready and waits for the partner.
        Waiting,
        // This player pressed again at the same station and is no longer ready.
        Unready,
        // The partner was ready at the same station: open it for both.
        Start,
        // The partner is ready at a different station.
        Busy
    }
}
