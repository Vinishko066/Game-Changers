using System;
using System.Collections.Generic;
using GameChangers.Tasks;
using UnityEngine;

namespace GameChangers.Model
{
    [CreateAssetMenu(menuName = "GameChangers/Task")]
    public sealed class TaskDefinition : ScriptableObject
    {
        public const int MinOptions = 2;
        public const int MaxOptions = 6;

        [SerializeField] private string id;
        [SerializeField] private string displayName;
        [SerializeField] private string[] optionLabels = new string[MinOptions];
        [SerializeField] private ConsequenceDefinition[] consequencePool = new ConsequenceDefinition[MinOptions];
        [SerializeField] private bool randomizeMapping = true;
        [SerializeField] private bool isOptional;
        [SerializeField] private TaskPopupBase popupPrefab;

        public string Id => id;
        public string DisplayName => displayName;
        public int OptionCount => optionLabels?.Length ?? 0;
        public bool RandomizeMapping => randomizeMapping;
        public bool IsOptional => isOptional;
        public TaskPopupBase PopupPrefab => popupPrefab;

        public string GetOptionLabel(int option) => optionLabels[option];
        public ConsequenceDefinition GetPoolEntry(int index) => consequencePool[index];

        public bool IsValid(out string error)
        {
            if (string.IsNullOrWhiteSpace(id))
                error = "id is empty";
            else if (OptionCount < MinOptions || OptionCount > MaxOptions)
                error = $"expected {MinOptions}-{MaxOptions} option labels, got {OptionCount}";
            else if (Array.Exists(optionLabels, string.IsNullOrWhiteSpace))
                error = "option labels must not be empty";
            else if (consequencePool == null || consequencePool.Length != OptionCount)
                error = $"expected {OptionCount} consequences to match the option labels, got {consequencePool?.Length ?? 0}";
            else if (Array.Exists(consequencePool, consequence => !consequence))
                error = "consequencePool has an unassigned entry";
            else if (new HashSet<ConsequenceDefinition>(consequencePool).Count != OptionCount)
                error = "consequences must be different assets";
            else
                error = null;

            return error == null;
        }

        private void OnValidate()
        {
            optionLabels ??= new string[MinOptions];
            if (optionLabels.Length > MaxOptions)
                Array.Resize(ref optionLabels, MaxOptions);

            Array.Resize(ref consequencePool, optionLabels.Length);
        }

        internal static TaskDefinition CreateForTests(
            string id, ConsequenceDefinition a, ConsequenceDefinition b, bool randomizeMapping) =>
            CreateForTests(id, randomizeMapping, a, b);

        internal static TaskDefinition CreateForTests(
            string id, bool randomizeMapping, params ConsequenceDefinition[] pool)
        {
            var labels = new string[pool.Length];
            for (int i = 0; i < labels.Length; i++)
                labels[i] = $"Option {(char)('A' + i)}";
            return CreateForTests(id, labels, pool, randomizeMapping);
        }

        internal static TaskDefinition CreateForTests(
            string id, string[] labels, ConsequenceDefinition[] pool, bool randomizeMapping, bool isOptional = false)
        {
            var task = CreateInstance<TaskDefinition>();
            task.id = id;
            task.displayName = id;
            task.optionLabels = (string[])labels?.Clone();
            task.consequencePool = (ConsequenceDefinition[])pool?.Clone();
            task.randomizeMapping = randomizeMapping;
            task.isOptional = isOptional;
            return task;
        }
    }
}
