using GameChangers.Core;
using GameChangers.Flow;
using GameChangers.Interaction;
using GameChangers.TimeTravel;
using TMPro;
using UnityEngine;

namespace GameChangers.UI
{
    public sealed class FlavorMessageView : MonoBehaviour
    {
        [SerializeField] private GameObject root;
        [SerializeField] private TMP_Text text;
        [SerializeField, Min(0.5f)] private float displaySeconds = 2.5f;

        private float hideAt;

        private void Awake()
        {
            if (!root || !text || root == gameObject || !root.transform.IsChildOf(transform)
                || !text.transform.IsChildOf(root.transform))
            {
                Debug.LogError($"{name}: assign a child panel and its text", this);
                enabled = false;
                return;
            }

            Hide();
        }

        private void OnEnable()
        {
            GameEvents.FlavorLineShown += Show;
            GameEvents.FlowStateChanged += OnFlowStateChanged;
            GameEvents.TravelStarted += OnTravelStarted;
        }

        private void OnDisable()
        {
            GameEvents.FlavorLineShown -= Show;
            GameEvents.FlowStateChanged -= OnFlowStateChanged;
            GameEvents.TravelStarted -= OnTravelStarted;
            if (hideAt > 0)
                Hide();
        }

        private void Update()
        {
            if (hideAt > 0 && Time.unscaledTime >= hideAt)
                Hide();
        }

        private void Show(Interactable source, string line)
        {
            text.text = line;
            hideAt = Time.unscaledTime + displaySeconds;
            root.SetActive(true);
        }

        private void OnFlowStateChanged(GameFlowState state)
        {
            if (state != GameFlowState.Explore)
                Hide();
        }

        private void OnTravelStarted(TimeLayer target) => Hide();

        private void Hide()
        {
            hideAt = 0;
            root.SetActive(false);
        }
    }
}
