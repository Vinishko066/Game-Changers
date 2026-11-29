using System;
using System.Collections.Generic;
using GameChangers.Model;
using GameChangers.TimeTravel;

namespace GameChangers.Player
{
    public readonly struct SleepTalkContext
    {
        public SleepTalkContext(TimeLayer layer, int chosen, int required, int napsLeft,
            IEnumerable<ConsequenceDefinition> active, string characterId, int pokeStreak)
        {
            Layer = layer;
            Chosen = chosen;
            Required = required;
            NapsLeft = napsLeft;
            Active = active ?? Array.Empty<ConsequenceDefinition>();
            CharacterId = characterId;
            PokeStreak = pokeStreak;
        }

        public TimeLayer Layer { get; }
        public int Chosen { get; }
        public int Required { get; }
        // -1 when naps are unlimited.
        public int NapsLeft { get; }
        public IEnumerable<ConsequenceDefinition> Active { get; }
        public string CharacterId { get; }
        public int PokeStreak { get; }
    }

    // Pure: which lines a sleeper may mumble right now, and one pick that avoids repeating the last line.
    public static class SleepTalk
    {
        public const string BoardLinePrefix = "board_line";

        public static List<string> Candidates(SleepTalkTable table, in SleepTalkContext context)
        {
            var lines = new List<string>();
            if (!table)
                return lines;

            if (context.PokeStreak >= table.annoyedAfter)
            {
                Add(lines, table.annoyed);
                if (lines.Count > 0)
                    return lines;
            }

            if (context.Layer == TimeLayer.Future)
            {
                foreach (var consequence in context.Active)
                {
                    if (!consequence)
                        continue;
                    if (consequence.Id != null && consequence.Id.StartsWith(BoardLinePrefix, StringComparison.Ordinal))
                    {
                        if (!string.IsNullOrEmpty(table.boardQuote))
                            lines.Add(string.Format(table.boardQuote, consequence.DisplayName));
                        continue;
                    }
                    Add(lines, table.Find(table.futureByConsequence, consequence.Id));
                }
                if (lines.Count == 0)
                    Add(lines, table.futureQuiet);
            }
            else
            {
                if (context.Chosen <= 0)
                    Add(lines, table.nowStart);
                else if (context.Chosen < context.Required)
                    Add(lines, table.nowProgress);
                else
                    Add(lines, table.nowDone);
                if (context.NapsLeft == 0)
                    Add(lines, table.nowNoNaps);
            }

            Add(lines, table.Find(table.byCharacter, context.CharacterId));
            return lines;
        }

        public static string Pick(SleepTalkTable table, in SleepTalkContext context, Random random, string last)
        {
            var lines = Candidates(table, context);
            if (lines.Count == 0)
                return null;
            if (lines.Count > 1)
                lines.Remove(last);
            return lines[(random ?? new Random()).Next(lines.Count)];
        }

        private static void Add(List<string> lines, string[] source)
        {
            if (source == null)
                return;
            foreach (var line in source)
                if (!string.IsNullOrWhiteSpace(line))
                    lines.Add(line);
        }
    }
}
