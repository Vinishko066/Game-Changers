using GameChangers.Core;
using GameChangers.Flow;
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

        private Interactable lastFocus;
        private bool exploring;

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
            GameEvents.FlowStateChanged += OnFlowStateChanged;
        }

        private void OnDisable()
        {
            GameEvents.InteractionFocusChanged -= OnInteractionFocusChanged;
            GameEvents.FlowStateChanged -= OnFlowStateChanged;
        }

        private void OnInteractionFocusChanged(PlayerInteractor actor, Interactable focus)
        {
            lastFocus = focus;
            Refresh();
        }

        private void OnFlowStateChanged(GameFlowState state)
        {
            exploring = state == GameFlowState.Explore;
            Refresh();
        }

        private void Refresh()
        {
            bool show = exploring && lastFocus;
            if (show)
                label.text = $"{keyLabel}: {lastFocus.PromptText}";

            root.SetActive(show);
        }
    }
}
