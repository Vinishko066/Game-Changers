using GameChangers.Interaction;
using UnityEngine;

namespace GameChangers.DebugTools
{
    public sealed class DebugLogInteractable : Interactable
    {
        public override void Interact(InteractionContext context)
        {
            Debug.Log($"Interacted with {name}", this);
        }
    }
}
