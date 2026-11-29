using System;
using GameChangers.Core;
using GameChangers.Input;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace GameChangers.Endings
{
    public sealed class EndingScreen : MonoBehaviour
    {
        [SerializeField] private GameObject root;
        [SerializeField] private Image art;
        [SerializeField] private TMP_Text title;
        [SerializeField] private TMP_Text body;
        [SerializeField] private TMP_Text progress;
        [SerializeField] private TMP_Text hint;
        [SerializeField] private Button replayButton;

        private InputReader input;
        private Action onContinue;

        private void Awake()
        {
            string missing = !root ? nameof(root) : !art ? nameof(art) : !title ? nameof(title) :
                !body ? nameof(body) : !progress ? nameof(progress) : !hint ? nameof(hint) :
                !replayButton ? nameof(replayButton) : null;
            if (missing != null)
            {
                Debug.LogError($"{name}: {missing} is not assigned", this);
                enabled = false;
                return;
            }

            root.SetActive(false);
            replayButton.onClick.AddListener(Continue);
        }

        public void Show(EndingDefinition ending, int found, int total, InputReader input, Action onContinue) =>
            Show(ending, found, total, input, onContinue, null);

        // runLine: the optional "Submitted in 3:42 · Record 2:58" line under the found counter.
        public void Show(EndingDefinition ending, int found, int total, InputReader input, Action onContinue, string runLine)
        {
            if (!isActiveAndEnabled || this.onContinue != null)
                return;
            if (!ending)
                throw new ArgumentNullException(nameof(ending));
            if (!input)
                throw new ArgumentNullException(nameof(input));

            this.onContinue = onContinue ?? throw new ArgumentNullException(nameof(onContinue));
            this.input = input;
            art.sprite = ending.Art;
            art.gameObject.SetActive(ending.Art != null);
            title.text = ending.Title;
            title.gameObject.SetActive(!ending.Art || !ending.ArtIncludesTitle);
            body.text = ending.Body;
            body.gameObject.SetActive(!string.IsNullOrWhiteSpace(ending.Body));
            progress.text = string.IsNullOrEmpty(runLine)
                ? $"{found} / {total} endings found"
                : $"{found} / {total} endings found\n<size=85%>{runLine}</size>";
            RefreshHint();
            root.SetActive(true);
            input.SubmitPressed += Continue;
            input.ControlsChanged += RefreshHint;
        }

        private void RefreshHint()
        {
            if (input)
                hint.text = $"Press {input.InteractKey} to play again";
        }

        private void Continue()
        {
            if (onContinue == null)
                return;

            GameEvents.RaiseUiCue(UiCue.Confirm);
            var callback = onContinue;
            Unsubscribe();
            callback?.Invoke();
        }

        private void OnDestroy()
        {
            if (replayButton)
                replayButton.onClick.RemoveListener(Continue);
        }

        private void OnDisable()
        {
            Unsubscribe();
            if (root)
                root.SetActive(false);
        }

        private void Unsubscribe()
        {
            if (input)
            {
                input.SubmitPressed -= Continue;
                input.ControlsChanged -= RefreshHint;
            }

            input = null;
            onContinue = null;
        }
    }
}
