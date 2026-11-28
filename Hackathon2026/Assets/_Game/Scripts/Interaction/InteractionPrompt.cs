using GameChangers.Core;
using GameChangers.Player;
using TMPro;
using UnityEngine;

namespace GameChangers.Interaction
{
    public sealed class InteractionPrompt : MonoBehaviour
    {
        [SerializeField] private GameObject root;
        [SerializeField] private TMP_Text label;
        [SerializeField] private string keyLabel = "E";

        private void Awake()
        {
            if (!root || !label)
            {
                Debug.LogError($"{name}: {(!root ? nameof(root) : nameof(label))} is not assigned", this);
                enabled = false;
                return;
            }

            root.SetActive(false);
        }

        private void OnEnable()
        {
            GameEvents.InteractionFocusChanged += OnInteractionFocusChanged;
        }

        private void OnDisable()
        {
            GameEvents.InteractionFocusChanged -= OnInteractionFocusChanged;
        }

        private void OnInteractionFocusChanged(PlayerInteractor actor, Interactable focus)
        {
            if (focus)
                label.text = $"{keyLabel}: {focus.PromptText}";

            root.SetActive(focus != null);
        }
    }
}
