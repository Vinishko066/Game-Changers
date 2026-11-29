using System;
using System.Collections.Generic;

namespace GameChangers.Player
{
    // Decides who plays and who sleeps where. Pure, so the seating rules have EditMode tests.
    public static class CastPlanner
    {
        // Players keep their picks. Without a valid pick P1 gets the first free character, and P2 (when
        // present) the next one. The rest fill the beds in roster order; extras beyond the beds stay hidden.
        public static (T first, T second, IReadOnlyList<T> sleepers) Plan<T>(IReadOnlyList<T> roster, T pickedFirst,
            T pickedSecond, bool hasSecond, int beds) where T : class
        {
            if (roster == null)
                throw new ArgumentNullException(nameof(roster));
            if (beds < 0)
                throw new ArgumentOutOfRangeException(nameof(beds));

            T first = Contains(roster, pickedFirst) ? pickedFirst : null;
            T second = hasSecond && Contains(roster, pickedSecond) && pickedSecond != first ? pickedSecond : null;
            first ??= FirstFree(roster, second, null);
            if (hasSecond)
                second ??= FirstFree(roster, first, null);

            var sleepers = new List<T>();
            foreach (var character in roster)
            {
                if (character == null || character == first || character == second)
                    continue;
                if (sleepers.Count == beds)
                    break;
                sleepers.Add(character);
            }
            return (first, second, sleepers);
        }

        private static bool Contains<T>(IReadOnlyList<T> roster, T character) where T : class
        {
            if (character == null)
                return false;
            foreach (var entry in roster)
                if (entry == character)
                    return true;
            return false;
        }

        private static T FirstFree<T>(IReadOnlyList<T> roster, T taken, T alsoTaken) where T : class
        {
            foreach (var character in roster)
                if (character != null && character != taken && character != alsoTaken)
                    return character;
            return null;
        }
    }
}
