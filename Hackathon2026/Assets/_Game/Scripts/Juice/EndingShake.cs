using GameChangers.Core;
using GameChangers.Endings;
using UnityEngine;

namespace GameChangers.Juice
{
    public sealed class EndingShake : MonoBehaviour
    {
        [SerializeField] private RectTransform panel;
        [SerializeField, Min(0.01f)] private float duration = 0.35f;
        [SerializeField, Min(0f)] private float goodAmplitude = 5f;
        [SerializeField, Min(0f)] private float badAmplitude = 15f;
        [SerializeField, Min(0f)] private float secretAmplitude = 11f;

        private Vector2 origin;
        private float amplitude;
        private double startedAt = -1d;

        private void Awake()
        {
            if (panel) return;

            Debug.LogError($"{name}: ending shake panel is not assigned", this);
            enabled = false;
        }

        private void OnEnable() => GameEvents.EndingReached += OnEnding;

        private void OnDisable()
        {
            GameEvents.EndingReached -= OnEnding;
            RestorePanel();
        }

        private void OnEnding(EndingDefinition ending)
        {
            RestorePanel();
            origin = panel.anchoredPosition;
            amplitude = ending.Tone switch
            {
                EndingTone.Good => goodAmplitude,
                EndingTone.Bad => badAmplitude,
                EndingTone.Secret => secretAmplitude,
                _ => 0f
            };
            startedAt = Time.unscaledTimeAsDouble;
        }

        private void Update()
        {
            if (startedAt < 0d) return;

            float elapsed = (float)(Time.unscaledTimeAsDouble - startedAt);
            if (elapsed >= duration)
            {
                RestorePanel();
                return;
            }

            float remaining = 1f - elapsed / duration;
            var offset = new Vector2(Mathf.Sin(elapsed * 84f), 0.55f * Mathf.Cos(elapsed * 103f));
            panel.anchoredPosition = origin + offset * (amplitude * remaining * remaining);
        }

        private void RestorePanel()
        {
            if (startedAt < 0d) return;
            if (panel) panel.anchoredPosition = origin;
            startedAt = -1d;
        }
    }
}
