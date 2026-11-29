using GameChangers.Core;
using GameChangers.Flow;
using GameChangers.Interaction;
using GameChangers.TimeTravel;
using TMPro;
using UnityEngine;

namespace GameChangers.UI
{
    // The message bar for flavor lines (objects, sleeping teammates, nap notices). It never covers the
    // interaction prompts: it sits above the P1 prompt slot, climbs above the P2 prompt while that shows,
    // and grows with the text so a two-line message stays inside its panel.
    public sealed class FlavorMessageView : MonoBehaviour
    {
        [SerializeField] private GameObject root;
        [SerializeField] private TMP_Text text;
        [SerializeField, Min(0.5f)] private float displaySeconds = 2.5f;
        [Tooltip("Always leave room above these (the P1 prompt), so the message does not jump when a prompt appears.")]
        [SerializeField] private RectTransform[] reserveAbove;
        [Tooltip("Move above these while they are showing (the P2 prompt in co-op).")]
        [SerializeField] private RectTransform[] stackAbove;
        [SerializeField, Min(0f)] private float gap = 14f;
        [SerializeField, Min(0f)] private float minHeight = 72f;
        [Tooltip("Panel height minus text height.")]
        [SerializeField, Min(0f)] private float padding = 26f;
        [Tooltip("Lines longer than this many seconds of reading stay up longer.")]
        [SerializeField, Min(0f)] private float secondsPerExtraLine = 1f;

        private readonly Vector3[] corners = new Vector3[4];
        private float hideAt;

        public RectTransform Panel => root ? (RectTransform)root.transform : null;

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

        // After the prompts have updated this frame.
        private void LateUpdate()
        {
            if (root.activeSelf)
                Place();
        }

        private void Show(Interactable source, string line)
        {
            text.text = line;
            var panel = Panel;
            float width = text.rectTransform.rect.width;
            Vector2 preferred = text.GetPreferredValues(line, width > 1f ? width : panel.rect.width - padding, 0f);
            int extraLines = Mathf.Max(0, Mathf.RoundToInt(preferred.y / Mathf.Max(1f, text.fontSize * 1.2f)) - 1);
            panel.sizeDelta = new Vector2(panel.sizeDelta.x, Mathf.Max(minHeight, preferred.y + padding));
            hideAt = Time.unscaledTime + displaySeconds + extraLines * secondsPerExtraLine;
            root.SetActive(true);
            Place();
        }

        private void Place()
        {
            var parent = transform.parent as RectTransform;
            if (!parent)
                return;
            float bottom = float.NegativeInfinity;
            if (reserveAbove != null)
                foreach (var rect in reserveAbove)
                    if (rect) bottom = Mathf.Max(bottom, Top(parent, rect) + gap);
            if (stackAbove != null)
                foreach (var rect in stackAbove)
                    if (rect && rect.gameObject.activeInHierarchy) bottom = Mathf.Max(bottom, Top(parent, rect) + gap);
            if (float.IsNegativeInfinity(bottom))
                return;

            var panel = Panel;
            float half = panel.rect.height * panel.localScale.y * 0.5f;
            var position = transform.localPosition;
            position.y = bottom + half - panel.localPosition.y;
            transform.localPosition = position;
        }

        private float Top(RectTransform parent, RectTransform rect)
        {
            rect.GetWorldCorners(corners);
            return parent.InverseTransformPoint(corners[1]).y;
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
