using System;
using System.Collections.Generic;
using System.Linq;
using GameChangers.Endings;
using GameChangers.Model;
using UnityEngine;

namespace GameChangers.Core
{
    [CreateAssetMenu(menuName = "GameChangers/Game Config")]
    public sealed class GameConfig : ScriptableObject
    {
        [SerializeField] private TaskDefinition[] tasks = Array.Empty<TaskDefinition>();
        [SerializeField, Tooltip("0 = random every run")] private int seed;
        [SerializeField] private EndingDefinition[] endings = Array.Empty<EndingDefinition>();
        [SerializeField] private EndingDefinition fallbackEnding;

        public IReadOnlyList<TaskDefinition> Tasks => tasks ?? Array.Empty<TaskDefinition>();
        public int Seed => seed;
        public IReadOnlyList<EndingDefinition> Endings => endings ?? Array.Empty<EndingDefinition>();
        public EndingDefinition FallbackEnding => fallbackEnding;
        public IReadOnlyList<EndingDefinition> AllEndings =>
            Endings.Append(fallbackEnding).Where(ending => ending != null).Distinct().ToArray();
    }
}
