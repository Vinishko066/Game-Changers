using GameChangers.Input;

namespace GameChangers.Flow
{
    public static class PlayerInputPolicy
    {
        public static InputMode ModeFor(GameFlowState state, bool ownsPopup, bool ownsDialog)
        {
            switch (state)
            {
                case GameFlowState.Explore:
                case GameFlowState.Popup:
                    return ownsPopup ? InputMode.UI : InputMode.Gameplay;
                case GameFlowState.Intro:
                case GameFlowState.ConfirmSubmit:
                case GameFlowState.Ending:
                    return ownsDialog ? InputMode.UI : InputMode.None;
                default:
                    return InputMode.None;
            }
        }
    }
}
