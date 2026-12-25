using System;
using GameChangers.Core;
using System.Collections.Generic;
using GameChangers.Input;
using GameChangers.Model;
using TMPro;
using UnityEngine;

namespace GameChangers.Tasks
{
    public abstract class TaskPopupBase : MonoBehaviour
    {
        public event Action<int> Completed;
        public event Action Cancelled;

        [Tooltip("Optional full-screen dim behind this popup. The co-op split layout hides it and draws one shared dim instead.")]
        [SerializeField] private GameObject backdrop;

        protected TaskDefinition Task { get; private set; }
        protected int? CurrentChoice { get; private set; }
        protected bool IsCoop { get; private set; }
        protected bool IsSharedSession { get; private set; }
        protected bool IsOptionPicker { get; private set; }
        protected int? ForcedOption { get; private set; }

        private InputReader input;
        private bool begun;
        private bool finished;
        // Raw hint text per label, so a device switch can relabel what is already on screen.
        private readonly Dictionary<TMP_Text, string> hints = new Dictionary<TMP_Text, string>();

        public void Begin(TaskDefinition task, int? currentChoice, InputReader input, bool isCoop = false)
        {
            if (begun)
                throw new InvalidOperationException("A task popup can only be started once.");
            if (!task)
                throw new ArgumentNullException(nameof(task));
            if (!input)
                throw new ArgumentNullException(nameof(input));

            begun = true;
            Task = task;
            CurrentChoice = currentChoice;
            IsCoop = isCoop;
            this.input = input;
            input.NavigatePerformed += OnNavigate;
            input.SubmitPressed += OnSubmit;
            input.SubmitReleased += OnSubmitReleased;
            input.CancelPressed += OnCancel;
            input.ControlsChanged += OnControlsChanged;
            OnBegin();
        }

        internal void BeginShared(TaskDefinition task, int? currentChoice, InputReader input, bool pickOnly = false,
            int? selected = null)
        {
            IsSharedSession = true;
            IsOptionPicker = pickOnly;
            ForcedOption = selected;
            Begin(task, currentChoice, input, true);
        }

        internal void Retire() => Finish();

        internal void HideBackdrop()
        {
            if (backdrop) backdrop.SetActive(false);
        }

        protected abstract void OnBegin();
        protected virtual void OnNavigate(Vector2 direction) { }
        protected virtual void OnSubmit() { }
        protected virtual void OnSubmitReleased() { }
        protected virtual void OnCancel()
        {
            PlayCue(UiCue.Back);
            Cancel();
        }

        protected void PlayCue(UiCue cue, float progress = 0f)
        {
            if (begun && !finished)
                GameEvents.RaiseUiCue(cue, progress);
        }

        protected string FormatControls(string text) =>
            ControlLabels.Format(text, input ? input.Layout : ControlLayout.Keyboard);

        // Shows a hint in the owner's current device labels and keeps it updated if the device changes.
        protected void SetHint(TMP_Text target, string text)
        {
            if (!target)
                return;
            hints[target] = text;
            target.text = FormatControls(text);
        }

        protected virtual void OnControlsChanged()
        {
            foreach (var hint in hints)
                if (hint.Key)
                    hint.Key.text = FormatControls(hint.Value);
        }

        protected void Complete(int option)
        {
            if (Finish())
                Completed?.Invoke(option);
        }

        protected void Cancel()
        {
            if (Finish())
                Cancelled?.Invoke();
        }

        private bool Finish()
        {
            if (!begun || finished)
                return false;

            finished = true;
            UnsubscribeInput();
            return true;
        }

        protected virtual void OnDestroy() => UnsubscribeInput();

        private void UnsubscribeInput()
        {
            if (input)
            {
                input.NavigatePerformed -= OnNavigate;
                input.SubmitPressed -= OnSubmit;
                input.SubmitReleased -= OnSubmitReleased;
                input.CancelPressed -= OnCancel;
                input.ControlsChanged -= OnControlsChanged;
            }

            input = null;
        }
    }
}
