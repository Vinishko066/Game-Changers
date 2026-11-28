using GameChangers.Model;
using TMPro;
using UnityEngine;

namespace GameChangers.Tasks.Popups
{
    public sealed class SocketTaskPopup : TaskPopupBase
    {
        private const int Top = 0;
        private const int Bottom = 1;

        [SerializeField] private TMP_Text title;
        [SerializeField] private TMP_Text[] optionLabels = new TMP_Text[TaskDefinition.OptionCount];
        [SerializeField] private GameObject[] highlights = new GameObject[TaskDefinition.OptionCount];
        [SerializeField] private TMP_Text hint;

        private int selected;

        private void Awake()
        {
            string missing = null;
            if (!title)
                missing = nameof(title);
            else if (!hint)
                missing = nameof(hint);
            else if (!HasBothReferences(optionLabels))
                missing = nameof(optionLabels);
            else if (!HasBothReferences(highlights))
                missing = nameof(highlights);

            if (missing != null)
            {
                Debug.LogError($"{name}: {missing} is not assigned", this);
                enabled = false;
            }
        }

        protected override void OnBegin()
        {
            title.text = Task.DisplayName;
            for (int index = 0; index < TaskDefinition.OptionCount; index++)
            {
                var label = Task.GetOptionLabel(index);
                optionLabels[index].text = CurrentChoice == index ? $"{label} (current)" : label;
            }

            selected = CurrentChoice ?? Top;
            hint.text = "↑/↓ choose    E plug in    Esc back";
            RefreshHighlights();
        }

        protected override void OnNavigate(Vector2 direction)
        {
            if (direction.y == 0f)
                return;

            selected = direction.y > 0f ? Top : Bottom;
            RefreshHighlights();
        }

        protected override void OnSubmit() => Complete(selected);

        private void RefreshHighlights()
        {
            for (int index = 0; index < highlights.Length; index++)
                highlights[index].SetActive(index == selected);
        }

        private static bool HasBothReferences<T>(T[] references) where T : UnityEngine.Object =>
            references != null && references.Length == TaskDefinition.OptionCount &&
            references[Top] && references[Bottom];
    }
}
