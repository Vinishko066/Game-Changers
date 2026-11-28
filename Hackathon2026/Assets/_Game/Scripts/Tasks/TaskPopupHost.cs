using GameChangers.Core;
using GameChangers.Input;
using GameChangers.Model;
using UnityEngine;

namespace GameChangers.Tasks
{
    public sealed class TaskPopupHost : MonoBehaviour
    {
        [SerializeField] private RectTransform popupParent;

        private TaskPopupBase popup;
        private TaskDefinition openTask;

        public bool IsOpen => popup != null;

        private void Awake()
        {
            if (!popupParent)
            {
                Debug.LogError($"{name}: popupParent is not assigned", this);
                enabled = false;
            }
        }

        public bool Open(TaskDefinition task, InputReader input)
        {
            if (!isActiveAndEnabled || IsOpen || !GameContext.IsReady || !task || !task.PopupPrefab || !input)
                return false;

            var instance = Instantiate(task.PopupPrefab, popupParent);
            if (!instance.isActiveAndEnabled)
            {
                Destroy(instance.gameObject);
                return false;
            }

            int? current = GameContext.Run.TryGetChoice(task, out var option) ? option : null;
            popup = instance;
            openTask = task;
            popup.Completed += OnCompleted;
            popup.Cancelled += Close;
            popup.Begin(task, current, input);
            if (popup == instance)
                GameEvents.RaisePopupOpened(task);

            return true;
        }

        private void OnCompleted(int option)
        {
            GameContext.Run.SetChoice(openTask, option);
            GameEvents.RaiseChoiceChanged(openTask, option);
            Close();
        }

        private void Close()
        {
            var task = openTask;
            ReleasePopup();
            GameEvents.RaisePopupClosed(task);
        }

        private void OnDestroy()
        {
            if (popup)
                ReleasePopup();
        }

        private void ReleasePopup()
        {
            var instance = popup;
            popup = null;
            openTask = null;
            instance.Completed -= OnCompleted;
            instance.Cancelled -= Close;
            Destroy(instance.gameObject);
        }
    }
}
