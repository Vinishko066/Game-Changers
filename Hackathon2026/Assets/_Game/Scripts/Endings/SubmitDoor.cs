using GameChangers.Core;
using GameChangers.Interaction;
using UnityEngine;

namespace GameChangers.Endings
{
    public sealed class SubmitDoor : Interactable
    {
        [SerializeField] private string lockedPromptText = "Finish all tasks first";

        private static bool CanSubmit => GameContext.IsReady && GameContext.Run.AllTasksChosen;

        public override string PromptText => CanSubmit ? base.PromptText : lockedPromptText;

        public override void Interact(InteractionContext context)
        {
            if (CanSubmit)
                GameEvents.RaiseSubmitRequested(context.Input);
        }
    }
}
