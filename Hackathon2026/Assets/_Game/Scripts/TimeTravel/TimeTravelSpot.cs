using GameChangers.Core;
using GameChangers.Interaction;
using UnityEngine;

namespace GameChangers.TimeTravel
{
    public sealed class TimeTravelSpot : Interactable
    {
        [SerializeField] private string wakeUpText = "Wake up in the Now";

        public override string PromptText
        {
            get
            {
                var travel = GameContext.TimeTravel;
                if (!travel)
                    return base.PromptText;
                if (!string.IsNullOrEmpty(travel.BlockedReason))
                    return travel.BlockedReason;
                if (travel.CurrentLayer == TimeLayer.Future)
                    return wakeUpText;
                if (!travel.NapsLimited)
                    return base.PromptText;
                int left = travel.NapsLeft;
                return $"{base.PromptText} ({left} {(left == 1 ? "nap" : "naps")} left)";
            }
        }

        public override bool CanInteract(TimeLayer layer)
        {
            var travel = GameContext.TimeTravel;
            return base.CanInteract(layer) && travel && !travel.IsTraveling;
        }

        public override void Interact(InteractionContext context)
        {
            var travel = GameContext.TimeTravel;
            if (!travel)
                return;
            if (travel.OutOfNaps)
            {
                GameEvents.RaiseUiCue(UiCue.Wrong);
                return;
            }
            travel.Travel();
        }
    }
}
