using System;
using System.Collections.Generic;

namespace GameChangers.Model
{
    public sealed class RunSetup
    {
        private readonly Dictionary<TaskDefinition, (ConsequenceDefinition First, ConsequenceDefinition Second)> mappings;

        public int Seed { get; }

        private RunSetup(int seed, Dictionary<TaskDefinition, (ConsequenceDefinition, ConsequenceDefinition)> mappings)
        {
            Seed = seed;
            this.mappings = mappings;
        }

        public static RunSetup Create(IReadOnlyList<TaskDefinition> tasks, int seed)
        {
            if (tasks == null)
                throw new ArgumentNullException(nameof(tasks));

            var random = new Random(seed);
            var mappings = new Dictionary<TaskDefinition, (ConsequenceDefinition, ConsequenceDefinition)>(tasks.Count);
            foreach (var task in tasks)
            {
                var first = task.GetPoolEntry(0);
                var second = task.GetPoolEntry(1);
                if (task.RandomizeMapping && random.Next(TaskDefinition.OptionCount) == 1)
                    (first, second) = (second, first);

                mappings.Add(task, (first, second));
            }

            return new RunSetup(seed, mappings);
        }

        public ConsequenceDefinition GetConsequence(TaskDefinition task, int option)
        {
            if (ReferenceEquals(task, null) || !mappings.TryGetValue(task, out var mapping))
                throw new ArgumentException("The task does not belong to this setup.", nameof(task));
            if (option < 0 || option >= TaskDefinition.OptionCount)
                throw new ArgumentOutOfRangeException(nameof(option), option, "The option does not belong to this task.");

            return option == 0 ? mapping.First : mapping.Second;
        }
    }
}
