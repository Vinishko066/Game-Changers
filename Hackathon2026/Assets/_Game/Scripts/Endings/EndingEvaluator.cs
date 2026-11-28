using System;
using System.Collections.Generic;
using GameChangers.Model;

namespace GameChangers.Endings
{
    public static class EndingEvaluator
    {
        public static bool Matches(Run run, EndingDefinition ending)
        {
            if (run == null)
                throw new ArgumentNullException(nameof(run));
            if (ending == null)
                throw new ArgumentNullException(nameof(ending));

            foreach (var required in ending.RequiresAll)
                if (!run.HasConsequence(required))
                    return false;

            foreach (var forbidden in ending.Forbids)
                if (run.HasConsequence(forbidden))
                    return false;

            return true;
        }

        public static EndingDefinition Evaluate(Run run, IReadOnlyList<EndingDefinition> ordered, EndingDefinition fallback)
        {
            if (run == null)
                throw new ArgumentNullException(nameof(run));
            if (ordered == null)
                throw new ArgumentNullException(nameof(ordered));
            if (fallback == null)
                throw new ArgumentNullException(nameof(fallback));

            foreach (var ending in ordered)
                if (Matches(run, ending))
                    return ending;

            return fallback;
        }
    }
}
