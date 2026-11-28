using System;
using GameChangers.Input;
using TMPro;
using UnityEngine;

namespace GameChangers.UI
{
    public sealed class IntroScreen : MonoBehaviour
    {
        [SerializeField] private GameObject root;
        [SerializeField] private TMP_Text title;
        [SerializeField] private TMP_Text premise;
        [SerializeField] private TMP_Text controls;
        [SerializeField] private TMP_Text hint;
        [SerializeField] private string titleText = "Game Changers";
        [SerializeField, TextArea] private string premiseText =
            "Two students. One hackathon room. Two times.\nEvery choice you make now changes the room in the future.";
        [SerializeField, TextArea] private string controlsText =
            "WASD / Arrows: move    E: interact\nNap on the pink beanbag to see the future.\nSubmit your project at the door.";

        private InputReader input;
        private Action onStart;

        private void Awake()
        {
            string missing = !root ? nameof(root) : !title ? nameof(title) : !premise ? nameof(premise) :
                !controls ? nameof(controls) : !hint ? nameof(hint) : null;
            if (missing != null)
            {
                Debug.LogError($"{name}: {missing} is not assigned", this);
                enabled = false;
                return;
            }

            root.SetActive(false);
        }

        public void Show(InputReader input, Action onStart)
        {
            if (!isActiveAndEnabled || this.onStart != null)
                return;
            if (!input)
                throw new ArgumentNullException(nameof(input));

            this.onStart = onStart ?? throw new ArgumentNullException(nameof(onStart));
            this.input = input;
            title.text = titleText;
            premise.text = premiseText;
            controls.text = controlsText;
            hint.text = "Press E to start";
            root.SetActive(true);
            input.SubmitPressed += Submit;
        }

        private void Submit()
        {
            var callback = onStart;
            Hide();
            callback?.Invoke();
        }

        private void OnDisable() => Hide();

        private void Hide()
        {
            if (input)
                input.SubmitPressed -= Submit;

            input = null;
            onStart = null;
            if (root)
                root.SetActive(false);
        }
    }
}
