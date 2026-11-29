namespace GameChangers.Flow
{
    // The hackathon clock of one run: it counts while the team plays and stops on the intro and the ending.
    public sealed class RunClock
    {
        public float Seconds { get; private set; }

        public static bool Counts(GameFlowState state) => state != GameFlowState.Intro && state != GameFlowState.Ending;

        public void Tick(GameFlowState state, float deltaSeconds)
        {
            if (Counts(state) && deltaSeconds > 0f)
                Seconds += deltaSeconds;
        }
    }
}
