using System;
using System.Collections.Generic;

namespace GameChangers.Model
{
    public sealed class RunSetup
    {
        private readonly Dictionary<TaskDefinition, ConsequenceDefinition[]> mappings;

        public int Seed { get; }

        private RunSetup(int seed, Dictionary<TaskDefinition, ConsequenceDefinition[]> mappings)
        {
            Seed = seed;
            this.mappings = mappings;
        }

        public static RunSetup Create(IReadOnlyList<TaskDefinition> tasks, int seed)
        {
            if (tasks == null)
                throw new ArgumentNullException(nameof(tasks));

            var random = new Random(seed);
            var mappings = new Dictionary<TaskDefinition, ConsequenceDefinition[]>(tasks.Count);
            foreach (var task in tasks)
            {
                var mapping = new ConsequenceDefinition[task.OptionCount];
                for (int option = 0; option < mapping.Length; option++)
                    mapping[option] = task.GetPoolEntry(option);

                if (task.RandomizeMapping)
                {
                    for (int i = mapping.Length - 1; i > 0; i--)
                    {
                        int j = random.Next(i + 1);
                        (mapping[i], mapping[j]) = (mapping[j], mapping[i]);
                    }
                }

                mappings.Add(task, mapping);
            }

            return new RunSetup(seed, mappings);
        }

        public ConsequenceDefinition GetConsequence(TaskDefinition task, int option)
        {
            if (ReferenceEquals(task, null) || !mappings.TryGetValue(task, out var mapping))
                throw new ArgumentException("The task does not belong to this setup.", nameof(task));
            if (option < 0 || option >= mapping.Length)
                throw new ArgumentOutOfRangeException(nameof(option), option, "The option does not belong to this task.");

            return mapping[option];
        }
    }
}
