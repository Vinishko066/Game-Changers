using System;
using System.Collections.Generic;
using GameChangers.Model;
using UnityEngine;

namespace GameChangers.Core
{
    [CreateAssetMenu(menuName = "GameChangers/Game Config")]
    public sealed class GameConfig : ScriptableObject
    {
        [SerializeField] private TaskDefinition[] tasks = Array.Empty<TaskDefinition>();
        [SerializeField, Tooltip("0 = random every run")] private int seed;

        public IReadOnlyList<TaskDefinition> Tasks => tasks ?? Array.Empty<TaskDefinition>();
        public int Seed => seed;
    }
}
