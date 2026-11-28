using System.Linq;
using System.Text;
using GameChangers.Core;
using GameChangers.Endings;
using GameChangers.Input;
using GameChangers.Model;
using GameChangers.Tasks;
using UnityEngine;

namespace GameChangers.DebugTools
{
    public sealed class DebugOverlay : MonoBehaviour
    {
        private const float Margin = 12f;
        private const float MaxWidth = 760f;

        [SerializeField] private InputReader input;
        [SerializeField] private LocalPlayers players;
        [SerializeField] private TaskPopupHost popupHost;

        private bool visible;
        private GUIStyle labelStyle;

        private void Awake()
        {
            if (!Debug.isDebugBuild)
            {
                enabled = false;
                return;
            }

            if (!input)
            {
                Debug.LogError($"{name}: input is not assigned", this);
                enabled = false;
            }
        }

        private void OnEnable()
        {
            if (!Debug.isDebugBuild || !input)
                return;

            input.ToggleOverlayPressed += Toggle;
            input.ResetProgressPressed += ResetEndingProgress;
        }

        private void OnDisable()
        {
            if (input)
            {
                input.ToggleOverlayPressed -= Toggle;
                input.ResetProgressPressed -= ResetEndingProgress;
            }

            visible = false;
        }

        private void Toggle() => visible = !visible;

        private void ResetEndingProgress()
        {
            if (!GameContext.IsReady)
                return;

            EndingProgress.ResetAll(GameContext.Config.AllEndings);
            Debug.Log("Ending progress reset", this);
        }

        private void OnGUI()
        {
            if (!visible)
                return;

            labelStyle ??= new GUIStyle(GUI.skin.label)
            {
                wordWrap = true,
                normal = { textColor = Color.white }
            };

            var width = Mathf.Clamp(Screen.width - Margin * 2f, 1f, MaxWidth);
            var height = Mathf.Max(1f, Screen.height - Margin * 2f);
            GUILayout.BeginArea(new Rect(Margin, Margin, width, height));
            var previousBackground = GUI.backgroundColor;
            GUI.backgroundColor = new Color(0f, 0f, 0f, 0.8f);
            GUILayout.BeginVertical(GUI.skin.box);
            GUI.backgroundColor = previousBackground;
            GUILayout.Label(BuildText(), labelStyle);
            GUILayout.EndVertical();
            GUILayout.EndArea();
        }

        private string BuildText()
        {
            if (!GameContext.IsReady)
                return "Run not initialized";

            var run = GameContext.Run;
            var text = new StringBuilder().Append("Seed: ").Append(run.Setup.Seed).AppendLine();
            text.AppendLine(players && players.IsCoop ? "Mode: Co-op" : "Mode: Single Player");
            text.Append("P1: ").Append(input.DeviceLabel);
            if (players && players.Second) text.Append("  P2: ").Append(players.Second.DeviceLabel);
            text.AppendLine();
            text.Append("Stations: ").AppendLine(popupHost && popupHost.IsOpen ? popupHost.DescribePopups() : "—");
            var travel = GameContext.TimeTravel;
            text.Append("Time: ").Append(travel ? travel.CurrentLayer.ToString() : "—");
            if (travel && travel.IsTraveling)
                text.Append(" (traveling)");

            text.AppendLine();
            foreach (var task in run.Tasks)
            {
                text.Append(task.DisplayName);
                if (task.IsOptional)
                    text.Append(" (optional)");
                text.Append(": ");
                for (int option = 0; option < task.OptionCount; option++)
                {
                    text.Append('"').Append(task.GetOptionLabel(option)).Append("\" → ")
                        .Append(run.Setup.GetConsequence(task, option).DisplayName).Append(", ");
                }

                var chosen = run.TryGetChoice(task, out var choice) ? task.GetOptionLabel(choice) : "—";
                text.Append("chosen: ").Append(chosen).AppendLine();
            }

            var active = run.ActiveConsequences;
            text.Append("Active consequences: ")
                .AppendLine(active.Count == 0 ? "none" : string.Join(", ", active.Select(c => c.DisplayName)));
            text.Append("All tasks chosen: ").AppendLine(run.AllTasksChosen ? "yes" : "no");
            var config = GameContext.Config;
            var preview = run.AllTasksChosen ? EndingEvaluator.Evaluate(run, config.Endings, config.FallbackEnding).Title : "—";
            text.Append("If submitted now: ").AppendLine(preview);
            var all = config.AllEndings;
            text.Append("Endings found: ").Append(EndingProgress.FoundCount(all)).Append(" / ").Append(all.Count);
            return text.ToString();
        }
    }
}
