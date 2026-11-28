using GameChangers.Core;
using GameChangers.Interaction;

namespace GameChangers.TimeTravel
{
    public sealed class TimeTravelSpot : Interactable
    {
        public override bool CanInteract(TimeLayer layer)
        {
            var travel = GameContext.TimeTravel;
            return base.CanInteract(layer) && travel && !travel.IsTraveling;
        }

        public override void Interact(InteractionContext context)
        {
            var travel = GameContext.TimeTravel;
            if (travel)
                travel.Travel();
        }
    }
}
