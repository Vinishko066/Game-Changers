using System;
using GameChangers.Model;
using GameChangers.Core;
using TMPro;
using UnityEngine;

namespace GameChangers.Tasks.Popups
{
    public sealed class SocketTaskPopup : TaskPopupBase
    {
        [SerializeField] private TMP_Text title;
        [SerializeField] private TMP_Text[] optionLabels = new TMP_Text[TaskDefinition.MaxOptions];
        [SerializeField] private GameObject[] highlights = new GameObject[TaskDefinition.MaxOptions];
        [SerializeField] private TMP_Text hint;

        private int selected;

        private void Awake()
        {
            string error;
            if (!title)
                error = $"{nameof(title)} is not assigned";
            else if (!hint)
                error = $"{nameof(hint)} is not assigned";
            else if (optionLabels == null)
                error = $"{nameof(optionLabels)} is not assigned";
            else if (highlights == null)
                error = $"{nameof(highlights)} is not assigned";
            else if (optionLabels.Length != highlights.Length)
                error = "optionLabels and highlights must have the same length";
            else if (optionLabels.Length < TaskDefinition.MinOptions || Array.Exists(optionLabels, label => !label))
                error = $"{nameof(optionLabels)} is not assigned";
            else if (Array.Exists(highlights, highlight => !highlight))
                error = $"{nameof(highlights)} is not assigned";
            else
                return;

            Debug.LogError($"{name}: {error}", this);
            enabled = false;
        }

        protected override void OnBegin()
        {
            int optionCount = Task.OptionCount;
            if (optionLabels.Length < optionCount)
            {
                Debug.LogError($"{name}: task '{Task.name}' has {optionCount} options but the popup has only {optionLabels.Length} socket slots", this);
                Cancel();
                return;
            }

            title.text = Task.DisplayName;
            for (int index = 0; index < optionLabels.Length; index++)
            {
                bool hasOption = index < optionCount;
                if (hasOption)
                {
                    var label = Task.GetOptionLabel(index);
                    optionLabels[index].text = CurrentChoice == index ? $"{label} (current)" : label;
                }

                optionLabels[index].gameObject.SetActive(hasOption);
            }

            int current = CurrentChoice.GetValueOrDefault();
            selected = current >= 0 && current < optionCount ? current : 0;
            SetHint(hint, "↑/↓ choose    E plug in    Esc back");
            RefreshHighlights();
        }

        protected override void OnNavigate(Vector2 direction)
        {
            if (direction.y == 0f)
                return;

            int step = direction.y > 0f ? -1 : 1;
            int previousSelection = selected;
            selected = Mathf.Clamp(selected + step, 0, Task.OptionCount - 1);
            if (selected != previousSelection) PlayCue(UiCue.Navigate);
            RefreshHighlights();
        }

        protected override void OnSubmit()
        {
            PlayCue(UiCue.Confirm);
            Complete(selected);
        }

        private void RefreshHighlights()
        {
            for (int index = 0; index < highlights.Length; index++)
                highlights[index].SetActive(index == selected);
        }
    }
}
