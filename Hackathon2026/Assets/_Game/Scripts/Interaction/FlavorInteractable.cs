using GameChangers.Core;
using UnityEngine;

namespace GameChangers.Interaction
{
    public sealed class FlavorInteractable : Interactable
    {
        [SerializeField, TextArea] private string[] lines;
        [SerializeField] private bool loop;

        private int index;

        protected override void Awake()
        {
            base.Awake();
            if (lines != null && lines.Length > 0)
                return;

            Debug.LogError($"{name}: at least one flavor line is required", this);
            enabled = false;
        }

        public override void Interact(InteractionContext context)
        {
            GameEvents.RaiseFlavorLineShown(this, lines[index]);
            if (index + 1 < lines.Length)
                index++;
            else if (loop)
                index = 0;
        }
    }
}
