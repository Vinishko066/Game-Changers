using System;
using GameChangers.Tasks;
using UnityEngine;

namespace GameChangers.Model
{
    [CreateAssetMenu(menuName = "GameChangers/Task")]
    public sealed class TaskDefinition : ScriptableObject
    {
        public const int OptionCount = 2;

        [SerializeField] private string id;
        [SerializeField] private string displayName;
        [SerializeField] private string[] optionLabels = new string[OptionCount];
        [SerializeField] private ConsequenceDefinition[] consequencePool = new ConsequenceDefinition[OptionCount];
        [SerializeField] private bool randomizeMapping = true;
        [SerializeField] private TaskPopupBase popupPrefab;

        public string Id => id;
        public string DisplayName => displayName;
        public bool RandomizeMapping => randomizeMapping;
        public TaskPopupBase PopupPrefab => popupPrefab;

        public string GetOptionLabel(int option) => optionLabels[option];
        public ConsequenceDefinition GetPoolEntry(int index) => consequencePool[index];

        public bool IsValid(out string error)
        {
            if (string.IsNullOrWhiteSpace(id))
                error = "id is empty";
            else if (optionLabels == null || optionLabels.Length != OptionCount ||
                Array.Exists(optionLabels, string.IsNullOrWhiteSpace))
                error = $"expected {OptionCount} non-empty option labels";
            else if (consequencePool == null || consequencePool.Length != OptionCount ||
                Array.Exists(consequencePool, consequence => !consequence))
                error = $"expected {OptionCount} assigned consequences";
            else if (consequencePool[0] == consequencePool[1])
                error = "the two consequences must be different assets";
            else
                error = null;

            return error == null;
        }

        private void OnValidate()
        {
            Array.Resize(ref optionLabels, OptionCount);
            Array.Resize(ref consequencePool, OptionCount);
        }

        internal static TaskDefinition CreateForTests(
            string id, ConsequenceDefinition a, ConsequenceDefinition b, bool randomizeMapping)
        {
            var task = CreateInstance<TaskDefinition>();
            task.id = id;
            task.displayName = id;
            task.optionLabels = new[] { "Option A", "Option B" };
            task.consequencePool = new[] { a, b };
            task.randomizeMapping = randomizeMapping;
            return task;
        }
    }
}
