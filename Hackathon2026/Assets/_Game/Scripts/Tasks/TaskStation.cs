using GameChangers.Interaction;
using GameChangers.Model;
using GameChangers.TimeTravel;
using UnityEngine;

namespace GameChangers.Tasks
{
    public sealed class TaskStation : Interactable
    {
        [SerializeField] private TaskDefinition task;
        [SerializeField] private TaskPopupHost host;

        public override string PromptText =>
            string.IsNullOrEmpty(base.PromptText) && task ? task.DisplayName : base.PromptText;

        protected override void Awake()
        {
            base.Awake();
            if (!task || !host)
            {
                Debug.LogError($"{name}: {(!task ? nameof(task) : nameof(host))} is not assigned", this);
                enabled = false;
            }
        }

        public override bool CanInteract(TimeLayer layer) => base.CanInteract(layer) && host && !host.IsOpen;

        public override void Interact(InteractionContext context)
        {
            host.Open(task, context.Input);
        }
    }
}
