using GameChangers.Core;
using GameChangers.Interaction;
using GameChangers.Input;
using UnityEngine;

namespace GameChangers.Endings
{
    public sealed class SubmitDoor : Interactable
    {
        [SerializeField] private string lockedPromptText = "Finish all tasks first";
        [SerializeField] private LocalPlayers players;

        private Collider2D threshold;

        private static bool CanSubmit => GameContext.IsReady && GameContext.Run.AllTasksChosen;

        private bool NeedsTeam => players && players.IsCoop;
        private int Present => DoorPresence.Count(Overlaps(players.First), Overlaps(players.Second));
        public override string PromptText => !CanSubmit ? lockedPromptText : NeedsTeam && Present < 2
            ? $"Waiting for the whole team ({Present}/2)" : base.PromptText;

        protected override void Awake()
        {
            base.Awake();
            foreach (var collider in GetComponents<Collider2D>())
                if (collider.isTrigger)
                {
                    threshold = collider;
                    break;
                }
        }

        private bool Overlaps(InputReader player) => player && threshold &&
            player.TryGetComponent<Collider2D>(out var body) && threshold.Distance(body).isOverlapped;

        public override void Interact(InteractionContext context)
        {
            if (CanSubmit && (!NeedsTeam || Present == 2))
                GameEvents.RaiseSubmitRequested(context.Input);
        }
    }
}
