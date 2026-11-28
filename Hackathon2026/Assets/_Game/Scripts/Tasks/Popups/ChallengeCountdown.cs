using System;
using GameChangers.Core;
using GameChangers.Tasks.Challenges;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace GameChangers.Tasks.Popups
{
    public sealed class ChallengeCountdown : MonoBehaviour
    {
        [SerializeField] private Image fill;
        [SerializeField] private TMP_Text seconds;
        [SerializeField] private TMP_Text timeoutBanner;
        [SerializeField, Min(0f)] private float timeoutSeconds = 0.6f;
        [SerializeField] private Color green = new Color(0.32f, 0.87f, 0.49f);
        [SerializeField] private Color yellow = new Color(1f, 0.82f, 0.30f);
        [SerializeField] private Color red = new Color(1f, 0.32f, 0.36f);

        private ChallengeTimer timer;
        private Action onTimeout;
        private Action onRestart;
        private float bannerRemaining;
        private int lastTickSecond;

        public bool IsRetrying { get; private set; }

        public void Begin(float limit, Action timeout, Action restart)
        {
            if (limit <= 0f)
            {
                Stop();
                return;
            }
            timer = new ChallengeTimer(limit);
            onTimeout = timeout;
            onRestart = restart;
            Restart();
            gameObject.SetActive(true);
        }

        public void Stop()
        {
            timer = null;
            onTimeout = null;
            onRestart = null;
            IsRetrying = false;
            gameObject.SetActive(false);
        }

        private void Awake()
        {
            if (fill && seconds && timeoutBanner)
                return;
            Debug.LogError($"{name}: countdown requires fill, seconds and timeout banner references", this);
            enabled = false;
        }

        private void Update()
        {
            if (timer == null)
                return;
            if (IsRetrying)
            {
                bannerRemaining -= Time.unscaledDeltaTime;
                if (bannerRemaining <= 0f)
                {
                    Restart();
                    onRestart?.Invoke();
                }
                return;
            }

            timer.Tick(Time.unscaledDeltaTime);
            Draw();
            if (timer.IsExpired)
            {
                IsRetrying = true;
                bannerRemaining = timeoutSeconds;
                timeoutBanner.gameObject.SetActive(true);
                GameEvents.RaiseUiCue(UiCue.Fail);
                onTimeout?.Invoke();
            }
        }

        private void Restart()
        {
            timer.Restart();
            lastTickSecond = 4;
            IsRetrying = false;
            timeoutBanner.gameObject.SetActive(false);
            Draw();
        }

        private void Draw()
        {
            float ratio = timer.Remaining / timer.LimitSeconds;
            fill.fillAmount = ratio;
            Color color = ratio > 0.5f
                ? Color.Lerp(yellow, green, (ratio - 0.5f) * 2f)
                : Color.Lerp(red, yellow, ratio * 2f);
            if (timer.Remaining <= 3f)
                color.a = 0.55f + 0.45f * Mathf.Abs(Mathf.Sin(Time.unscaledTime * 10f));
            fill.color = color;
            int remainingSeconds = Mathf.CeilToInt(timer.Remaining);
            seconds.text = $"{remainingSeconds} s";
            if (remainingSeconds > 0 && remainingSeconds < lastTickSecond)
            {
                lastTickSecond = remainingSeconds;
                GameEvents.RaiseUiCue(UiCue.CountdownTick);
            }
        }
    }
}
