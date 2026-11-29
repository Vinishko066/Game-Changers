using System.Linq;
using GameChangers.Core;
using GameChangers.Interaction;
using GameChangers.TimeTravel;
using UnityEngine;

namespace GameChangers.Player
{
    // The logic half of a sleeper (in Room/Shared): poke the teammate asleep on this bed and they mumble a line.
    public sealed class SleeperTalk : Interactable
    {
        [SerializeField] private SleepingCharacter bed;
        [SerializeField] private SleepTalkTable table;
        [Tooltip("Pokes closer together than this count as one streak; a long streak makes the sleeper grumpy.")]
        [SerializeField, Min(0.5f)] private float streakSeconds = 6f;
        [Tooltip("{0} = the student's name, {1} = the line. The name sits on its own line, like a speaker tag.")]
        [SerializeField] private string lineFormat = DefaultLineFormat;

        public const string DefaultLineFormat = "<b><color=#6C48A6>{0}</color></b> <i>(asleep)</i>\n{1}";

        private readonly System.Random random = new System.Random();
        private string lastLine;
        private int streak;
        private float lastPoke = float.NegativeInfinity;

        public string LastLine => lastLine;

        protected override void Awake()
        {
            base.Awake();
            if (!enabled)
                return;
            if (!bed || !table)
            {
                Debug.LogError($"{name}: {(bed ? nameof(table) : nameof(bed))} is not assigned", this);
                enabled = false;
            }
        }

        private CharacterDefinition Sleeper => bed && bed.gameObject.activeInHierarchy ? bed.Character : null;

        public override string PromptText => Sleeper ? $"Poke {Sleeper.DisplayName}" : base.PromptText;

        public override bool CanInteract(TimeLayer layer) => enabled && Sleeper && base.CanInteract(layer);

        public override void Interact(InteractionContext context)
        {
            var sleeper = Sleeper;
            if (!enabled || !sleeper)
                return;

            float now = Time.unscaledTime;
            streak = now - lastPoke <= streakSeconds ? streak + 1 : 1;
            lastPoke = now;

            string line = SleepTalk.Pick(table, BuildContext(sleeper), random, lastLine);
            if (string.IsNullOrEmpty(line))
                return;
            lastLine = line;
            bed.Poke();
            GameEvents.RaiseFlavorLineShown(this, string.Format(lineFormat, sleeper.DisplayName, line));
        }

        private SleepTalkContext BuildContext(CharacterDefinition sleeper)
        {
            var travel = GameContext.TimeTravel;
            var layer = travel ? travel.CurrentLayer : TimeLayer.Now;
            int napsLeft = travel && travel.NapsLimited ? travel.NapsLeft : -1;
            int chosen = 0, required = 0;
            var run = GameContext.Run;
            if (run != null)
            {
                foreach (var task in run.Tasks.Where(task => !task.IsOptional))
                {
                    required++;
                    if (run.TryGetChoice(task, out _))
                        chosen++;
                }
            }

            return new SleepTalkContext(layer, chosen, required, napsLeft,
                run?.ActiveConsequences, sleeper.Id, streak);
        }
    }
}
