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

        private InputReader input;
        private Action onContinue;
        private bool badEnding;

        private void Awake()
        {
            string missing = !root ? nameof(root) : !art ? nameof(art) : !title ? nameof(title) :
                !body ? nameof(body) : !progress ? nameof(progress) : !hint ? nameof(hint) : null;
            if (missing != null)
            {
                Debug.LogError($"{name}: {missing} is not assigned", this);
                enabled = false;
                return;
            }

            root.SetActive(false);
        }

        public void Show(EndingDefinition ending, int found, int total, InputReader input, Action onContinue)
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
            body.text = ending.Body;
            progress.text = $"You found {found} of {total} endings";
            badEnding = ending.Tone == EndingTone.Bad;
            RefreshHint();
            root.SetActive(true);
            input.SubmitPressed += Continue;
            input.ControlsChanged += RefreshHint;
        }

        private void RefreshHint()
        {
            if (input)
                hint.text = badEnding ? $"Try again: press {input.InteractKey}" : $"Press {input.InteractKey} to play again";
        }

        private void Continue()
        {
            GameEvents.RaiseUiCue(UiCue.Confirm);
            var callback = onContinue;
            Unsubscribe();
            callback?.Invoke();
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
