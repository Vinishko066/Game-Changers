using GameChangers.Core;
using GameChangers.Model;
using UnityEngine;

namespace GameChangers.Future
{
    public sealed class ConsequenceView : MonoBehaviour
    {
        [SerializeField] private ConsequenceDefinition consequence;
        [SerializeField] private GameObject[] targets;
        [SerializeField, Tooltip("Show targets when the consequence is NOT active")] private bool invert;

        private void Awake()
        {
            if (!consequence)
            {
                DisableWithError("consequence is not assigned");
                return;
            }

            if (targets == null || targets.Length == 0)
            {
                DisableWithError("targets has no entries");
                return;
            }

            for (int i = 0; i < targets.Length; i++)
            {
                var target = targets[i];
                if (!target)
                {
                    DisableWithError($"targets[{i}] is not assigned");
                    return;
                }

                var targetTransform = target.transform;
                if (targetTransform == transform || !targetTransform.IsChildOf(transform))
                {
                    DisableWithError($"targets[{i}] ('{target.name}') must be a strict descendant of this holder");
                    return;
                }
            }
        }

        private void OnEnable()
        {
            GameEvents.ChoiceChanged += OnChoiceChanged;
            Refresh();
        }

        private void OnDisable()
        {
            GameEvents.ChoiceChanged -= OnChoiceChanged;
        }

        private void Start() => Refresh();

        private void OnChoiceChanged(TaskDefinition task, int option) => Refresh();

        private void Refresh()
        {
            if (!GameContext.IsReady)
                return;

            bool active = GameContext.Run.HasConsequence(consequence) != invert;
            foreach (var target in targets)
                target.SetActive(active);
        }

        private void DisableWithError(string message)
        {
            Debug.LogError($"{name}: {message}", this);
            enabled = false;
        }
    }
}
