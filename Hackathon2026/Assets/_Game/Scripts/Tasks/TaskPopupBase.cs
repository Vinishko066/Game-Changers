using System;
using GameChangers.Input;
using GameChangers.Model;
using UnityEngine;

namespace GameChangers.Tasks
{
    public abstract class TaskPopupBase : MonoBehaviour
    {
        public event Action<int> Completed;
        public event Action Cancelled;

        protected TaskDefinition Task { get; private set; }
        protected int? CurrentChoice { get; private set; }

        private InputReader input;
        private bool begun;
        private bool finished;

        public void Begin(TaskDefinition task, int? currentChoice, InputReader input)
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
            this.input = input;
            input.NavigatePerformed += OnNavigate;
            input.SubmitPressed += OnSubmit;
            input.CancelPressed += OnCancel;
            OnBegin();
        }

        protected abstract void OnBegin();
        protected virtual void OnNavigate(Vector2 direction) { }
        protected virtual void OnSubmit() { }
        protected virtual void OnCancel() => Cancel();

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
                input.CancelPressed -= OnCancel;
            }

            input = null;
        }
    }
}
