using GameChangers.Core;
using GameChangers.Flow;
using GameChangers.Input;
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
        [SerializeField] private LocalPlayers players;
        [SerializeField] private GameObject secondRoot;
        [SerializeField] private TMP_Text secondLabel;
        [SerializeField] private Color firstColor = new Color(0.65f, 0.87f, 1f);
        [SerializeField] private Color secondColor = new Color(1f, 0.79f, 0.49f);

        private Interactable lastFocus;
        private Interactable secondFocus;
        private InputReader firstInput;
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
            if (secondRoot) secondRoot.SetActive(false);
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
            if (players && actor.Input == players.Second)
                secondFocus = focus;
            else
            {
                firstInput = actor.Input;
                lastFocus = focus;
            }
            Refresh();
        }

        private void OnFlowStateChanged(GameFlowState state)
        {
            exploring = state == GameFlowState.Explore;
            Refresh();
        }

        private void Refresh()
        {
            bool coop = players && players.IsCoop;
            Draw(root, label, firstInput, lastFocus, coop ? "P1 · " : string.Empty, coop ? firstColor : Color.white);
            if (secondRoot && secondLabel && players)
            {
                string connection = players.ConnectionMessage;
                if (!string.IsNullOrEmpty(connection))
                {
                    secondLabel.color = secondColor;
                    secondLabel.text = connection;
                    secondRoot.SetActive(true);
                }
                else
                    Draw(secondRoot, secondLabel, players.Second, secondFocus, "P2 · ", secondColor);
            }
        }

        private void Update() => Refresh();

        private void Draw(GameObject panel, TMP_Text text, InputReader owner, Interactable focus, string prefix, Color color)
        {
            bool show = exploring && focus && owner && owner.Mode == InputMode.Gameplay;
            if (show)
            {
                string prompt = $"{prefix}{(owner ? owner.InteractKey : keyLabel)}: {focus.PromptText}";
                if (text.text != prompt) text.text = prompt;
                if (text.color != color) text.color = color;
            }
            if (panel.activeSelf != show) panel.SetActive(show);
        }
    }
}
