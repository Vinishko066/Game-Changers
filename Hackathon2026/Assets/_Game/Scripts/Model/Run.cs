using System;
using System.Collections.Generic;
using System.Linq;

namespace GameChangers.Model
{
    public sealed class Run
    {
        private readonly Dictionary<TaskDefinition, int> choices = new Dictionary<TaskDefinition, int>();

        public RunSetup Setup { get; }
        public IReadOnlyList<TaskDefinition> Tasks { get; }
        public bool AllTasksChosen => Tasks.All(task => task.IsOptional || choices.ContainsKey(task));

        public IReadOnlyCollection<ConsequenceDefinition> ActiveConsequences
        {
            get
            {
                var consequences = new HashSet<ConsequenceDefinition>();
                foreach (var choice in choices)
                    consequences.Add(Setup.GetConsequence(choice.Key, choice.Value));

                return consequences;
            }
        }

        public Run(RunSetup setup, IReadOnlyList<TaskDefinition> tasks)
        {
            Setup = setup ?? throw new ArgumentNullException(nameof(setup));
            if (tasks == null)
                throw new ArgumentNullException(nameof(tasks));

            Tasks = Array.AsReadOnly(tasks.ToArray());
        }

        public bool TryGetChoice(TaskDefinition task, out int option)
        {
            option = default;
            return !ReferenceEquals(task, null) && choices.TryGetValue(task, out option);
        }

        public void SetChoice(TaskDefinition task, int option)
        {
            if (!Tasks.Contains(task))
                throw new ArgumentException("The task does not belong to this run.", nameof(task));

            Setup.GetConsequence(task, option);
            choices[task] = option;
        }

        public bool HasConsequence(ConsequenceDefinition consequence)
        {
            foreach (var choice in choices)
            {
                if (Setup.GetConsequence(choice.Key, choice.Value) == consequence)
                    return true;
            }

            return false;
        }
    }
}
