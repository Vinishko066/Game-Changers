using System;
using GameChangers.Input;
using TMPro;
using UnityEngine;

namespace GameChangers.UI
{
    public sealed class ConfirmDialog : MonoBehaviour
    {
        [SerializeField] private GameObject root;
        [SerializeField] private TMP_Text message;
        [SerializeField] private GameObject yesHighlight;
        [SerializeField] private GameObject noHighlight;
        [SerializeField] private TMP_Text hint;

        private InputReader input;
        private Action<bool> onResult;
        private bool yesSelected;

        private void Awake()
        {
            string missing = !root ? nameof(root) : !message ? nameof(message) : !yesHighlight ? nameof(yesHighlight) :
                !noHighlight ? nameof(noHighlight) : !hint ? nameof(hint) : null;
            if (missing != null)
            {
                Debug.LogError($"{name}: {missing} is not assigned", this);
                enabled = false;
                return;
            }

            root.SetActive(false);
        }

        public void Show(string text, InputReader input, Action<bool> onResult)
        {
            if (!isActiveAndEnabled || this.onResult != null)
                return;
            if (!input)
                throw new ArgumentNullException(nameof(input));

            this.onResult = onResult ?? throw new ArgumentNullException(nameof(onResult));
            this.input = input;
            yesSelected = false;
            message.text = text;
            hint.text = input.InteractKey == "A" ? "←/→ choose    A confirm    B cancel" :
                "←/→ choose    E confirm    Esc cancel";
            RefreshHighlights();
            root.SetActive(true);
            input.NavigatePerformed += Navigate;
            input.SubmitPressed += Submit;
            input.CancelPressed += Cancel;
        }

        private void Navigate(Vector2 direction)
        {
            if (direction == Vector2.zero)
                return;

            yesSelected = !yesSelected;
            RefreshHighlights();
        }

        private void RefreshHighlights()
        {
            yesHighlight.SetActive(yesSelected);
            noHighlight.SetActive(!yesSelected);
        }

        private void Submit() => Finish(yesSelected);
        private void Cancel() => Finish(false);

        private void Finish(bool answer)
        {
            var callback = onResult;
            Hide();
            callback?.Invoke(answer);
        }

        private void OnDisable() => Hide();

        private void Hide()
        {
            if (input)
            {
                input.NavigatePerformed -= Navigate;
                input.SubmitPressed -= Submit;
                input.CancelPressed -= Cancel;
            }

            input = null;
            onResult = null;
            if (root)
                root.SetActive(false);
        }
    }
}
