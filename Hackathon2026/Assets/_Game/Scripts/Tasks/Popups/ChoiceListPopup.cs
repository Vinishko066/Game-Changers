using System;
using GameChangers.Model;
using GameChangers.Core;
using TMPro;
using UnityEngine;

namespace GameChangers.Tasks.Popups
{
    public sealed class ChoiceListPopup : TaskPopupBase
    {
        [SerializeField] private TMP_Text title;
        [SerializeField] private TMP_Text[] optionLabels = new TMP_Text[TaskDefinition.MaxOptions];
        [SerializeField] private GameObject[] highlights = new GameObject[TaskDefinition.MaxOptions];
        [SerializeField] private TMP_Text hint;
        [SerializeField, TextArea] private string hintText = "↑/↓ choose    E confirm    Esc back";
        [SerializeField] private string currentSuffix = " (current)";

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
            title.text = Task.DisplayName;
            int optionCount = Task.OptionCount;
            if (optionLabels.Length < optionCount)
            {
                Debug.LogError($"{name}: task '{Task.name}' has {optionCount} options but the popup has only {optionLabels.Length} slots", this);
                Cancel();
                return;
            }

            for (int index = 0; index < optionLabels.Length; index++)
            {
                bool hasOption = index < optionCount;
                if (hasOption)
                {
                    string label = Task.GetOptionLabel(index);
                    optionLabels[index].text = CurrentChoice == index ? label + currentSuffix : label;
                }

                optionLabels[index].gameObject.SetActive(hasOption);
            }

            SetHint(hint, hintText);
            int current = CurrentChoice.GetValueOrDefault();
            selected = current >= 0 && current < optionCount ? current : 0;
            RefreshHighlights();
        }

        protected override void OnNavigate(Vector2 direction)
        {
            if (direction.x == 0f && direction.y == 0f)
                return;

            bool vertical = Mathf.Abs(direction.y) >= Mathf.Abs(direction.x);
            bool previous = vertical ? direction.y > 0f : direction.x < 0f;
            int step = previous ? -1 : 1;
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
