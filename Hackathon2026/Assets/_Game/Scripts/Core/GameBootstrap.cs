using System;
using System.Collections.Generic;
using GameChangers.Model;
using GameChangers.TimeTravel;
using UnityEngine;

namespace GameChangers.Core
{
    [DefaultExecutionOrder(-1000)]
    public sealed class GameBootstrap : MonoBehaviour
    {
        [SerializeField] private GameConfig config;
        [SerializeField] private TimeTravelSystem timeTravel;

        private void Awake()
        {
            var error = ValidateConfig();
            if (error != null)
            {
                GameContext.Clear();
                Debug.LogError($"{name}: {error}", this);
                enabled = false;
                return;
            }

            var seed = config.Seed != 0 ? config.Seed : new System.Random().Next(1, int.MaxValue);
            var setup = RunSetup.Create(config.Tasks, seed);
            GameContext.Initialize(config, new Run(setup, config.Tasks), timeTravel);
            Debug.Log($"Run started, seed {seed}", this);
        }

        private string ValidateConfig()
        {
            if (!config)
                return "config is not assigned";
            if (!timeTravel)
                return "timeTravel is not assigned";
            if (config.Tasks.Count == 0)
                return $"GameConfig '{config.name}' has no tasks";

            var ids = new HashSet<string>(StringComparer.Ordinal);
            for (int i = 0; i < config.Tasks.Count; i++)
            {
                var task = config.Tasks[i];
                if (!task)
                    return $"GameConfig '{config.name}': task at index {i} is not assigned";
                if (!task.IsValid(out var error))
                    return $"task '{task.name}' at index {i}: {error}";
                if (!task.PopupPrefab)
                    return $"task '{task.name}': popup prefab is not assigned";
                if (!ids.Add(task.Id))
                    return $"GameConfig '{config.name}': duplicate task id '{task.Id}' at index {i}";
            }

            return ValidateEndings();
        }

        private string ValidateEndings()
        {
            var fallback = config.FallbackEnding;
            if (!fallback)
                return "fallbackEnding is not assigned";
            if (!fallback.IsValid(out var error))
                return $"fallback ending '{fallback.name}': {error}";

            var ids = new HashSet<string>(StringComparer.Ordinal) { fallback.Id };
            for (int i = 0; i < config.Endings.Count; i++)
            {
                var ending = config.Endings[i];
                if (!ending)
                    return $"GameConfig '{config.name}': ending at index {i} is not assigned";
                if (ending == fallback)
                    return $"GameConfig '{config.name}': fallback ending '{fallback.name}' is also listed at index {i}";
                if (!ending.IsValid(out error))
                    return $"ending '{ending.name}' at index {i}: {error}";
                if (!ids.Add(ending.Id))
                    return $"GameConfig '{config.name}': duplicate ending id '{ending.Id}' at index {i}";
            }

            return null;
        }
    }
}
