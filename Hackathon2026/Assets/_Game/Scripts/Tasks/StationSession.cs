namespace GameChangers.Tasks
{
    public sealed class StationSession
    {
        private readonly int? current;
        private int? completedOption;
        private bool commitTaken;

        public StationSession(int? currentChoice) => current = currentChoice;

        public StationSessionState State { get; private set; }
        public int? SelectedOption { get; private set; }
        public bool HasHelper { get; private set; }
        public bool OwnerDone => completedOption.HasValue;
        public bool HelperDone { get; private set; }

        public bool Pick(int? option, bool hasChallenge)
        {
            if (State != StationSessionState.Picking || (!option.HasValue && !hasChallenge))
                return false;

            SelectedOption = option;
            if (option.HasValue && (!hasChallenge || current == option))
            {
                completedOption = option;
                State = StationSessionState.Succeeded;
            }
            else
                State = HasHelper ? StationSessionState.Running : StationSessionState.WaitingForHelper;
            return true;
        }

        public bool Join()
        {
            if (HasHelper || (State != StationSessionState.Picking && State != StationSessionState.WaitingForHelper))
                return false;
            HasHelper = true;
            if (State == StationSessionState.WaitingForHelper)
                State = StationSessionState.Running;
            return true;
        }

        public bool FinishOwner(int option)
        {
            if (State != StationSessionState.Running || OwnerDone || (SelectedOption.HasValue && SelectedOption != option))
                return false;
            completedOption = option;
            FinishIfReady();
            return true;
        }

        public bool FinishHelper()
        {
            if (State != StationSessionState.Running || HelperDone)
                return false;
            HelperDone = true;
            FinishIfReady();
            return true;
        }

        public bool Retry()
        {
            if (State != StationSessionState.Running)
                return false;
            completedOption = null;
            HelperDone = false;
            return true;
        }

        public bool Cancel()
        {
            if (State == StationSessionState.Succeeded || State == StationSessionState.Cancelled)
                return false;
            State = StationSessionState.Cancelled;
            completedOption = null;
            HelperDone = false;
            return true;
        }

        public bool TryTakeCommit(out int option)
        {
            option = completedOption.GetValueOrDefault();
            if (State != StationSessionState.Succeeded || commitTaken)
                return false;
            commitTaken = true;
            return true;
        }

        private void FinishIfReady()
        {
            if (OwnerDone && HelperDone)
                State = StationSessionState.Succeeded;
        }
    }
}
