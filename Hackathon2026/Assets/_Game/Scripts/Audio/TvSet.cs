using GameChangers.Core;
using GameChangers.Interaction;
using UnityEngine;

namespace GameChangers.Audio
{
    // The lounge TV in the Now. Interact steps Off → channel 1 → … → Off; a channel replaces the Now music.
    // The Future TV is broken art only, so this interactable is available in the Now alone.
    public sealed class TvSet : Interactable
    {
        [SerializeField] private AudioService audioService;
        [SerializeField] private SoundBank bank;
        [SerializeField] private SpriteRenderer screen;
        [SerializeField] private string[] channelNames = { "Lo-fi", "Chiptune", "Jazz", "Synthwave" };
        [SerializeField] private Color[] screenColors =
        {
            new Color(0.95f, 0.6f, 0.75f), new Color(0.45f, 0.95f, 0.55f),
            new Color(0.95f, 0.8f, 0.4f), new Color(0.75f, 0.45f, 1f)
        };
        [SerializeField] private Color offColor = new Color(0.05f, 0.07f, 0.08f);

        public int Channel { get; private set; } = -1;
        public string ChannelName => Channel < 0 ? "Off" : channelNames[Channel];

        public override string PromptText => Channel < 0
            ? "Turn on the TV"
            : $"TV: {ChannelName} · next channel";

        protected override void Awake()
        {
            base.Awake();
            string missing = !audioService ? nameof(audioService) : !bank ? nameof(bank) : !screen ? nameof(screen) : null;
            if (missing == null && (channelNames.Length != bank.TvChannels.Count || screenColors.Length < channelNames.Length))
                missing = "channels (names, colors and bank clips must match)";
            if (missing != null)
            {
                Debug.LogError($"{name}: {missing} is not assigned", this);
                enabled = false;
                return;
            }

            screen.color = offColor;
        }

        public override bool CanInteract(GameChangers.TimeTravel.TimeLayer layer) => base.CanInteract(layer) && enabled;

        public override void Interact(InteractionContext context)
        {
            if (!enabled)
                return;
            Channel = Channel + 1 >= channelNames.Length ? -1 : Channel + 1;
            screen.color = Channel < 0 ? offColor : screenColors[Channel];
            audioService.SetNowMusicOverride(Channel < 0 ? null : bank.TvChannels[Channel]);
            GameEvents.RaiseUiCue(UiCue.Navigate);
        }
    }
}
