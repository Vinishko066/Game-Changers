using System;
using GameChangers.Model;
using GameChangers.Core;
using GameChangers.Tasks.Challenges;
using TMPro;
using UnityEngine;

namespace GameChangers.Tasks.Popups
{
    public sealed class DialPopup : TaskPopupBase
    {
        [SerializeField] private TMP_Text title;
        [SerializeField] private TMP_Text hint;
        [SerializeField] private UnityEngine.UI.Image gaugeFill;
        [SerializeField] private RectTransform needle;
        [SerializeField] private TMP_Text[] zoneLabels = new TMP_Text[TaskDefinition.MaxOptions];
        [SerializeField] private RectTransform[] highlights = new RectTransform[TaskDefinition.MaxOptions];
        [SerializeField] private int[] zoneOptions = { 0, 1, 2 };
        [SerializeField, Min(0.01f)] private float chargeSeconds = 2.5f;
        [SerializeField, Min(0f)] private float successDelaySeconds = 0.2f;
        [SerializeField] private Color pendingColor = Color.white;
        [SerializeField] private Color activeColor = new Color(1f, 0.85f, 0.46f);
        [SerializeField] private string idleHint = "Hold E to charge, release to set";
        [SerializeField] private string chargingHint = "Release E to set    Esc abort";
        [SerializeField] private string successHint = "Temperature set";
        [SerializeField] private string currentSuffix = " (current)";
        [SerializeField, Min(0f)] private float coopTimeLimitSeconds;
        [SerializeField] private ChallengeCountdown countdown;
        [SerializeField] private HelperChallenge helper = new HelperChallenge();

        private ChargeGauge gauge;
        private int? lockedOption;
        private float successRemaining;

        internal HelperChallenge Helper => helper;
        internal float CoopTimeLimitSeconds => coopTimeLimitSeconds;

        private void Awake()
        {
            string missing = GetMissingReference();
            if (missing == null)
                return;

            Debug.LogError($"{name}: {missing} is not assigned", this);
            enabled = false;
        }

        private string GetMissingReference()
        {
            if (!title) return nameof(title);
            if (!hint) return nameof(hint);
            if (!gaugeFill) return nameof(gaugeFill);
            if (!needle) return nameof(needle);
            if (!countdown && coopTimeLimitSeconds > 0f) return nameof(countdown);
            if (zoneLabels == null || zoneLabels.Length < 3 || Array.Exists(zoneLabels, label => !label))
                return nameof(zoneLabels);
            if (highlights == null || highlights.Length != zoneLabels.Length || Array.Exists(highlights, highlight => !highlight))
                return nameof(highlights);
            return null;
        }

        protected override void OnBegin()
        {
            if (!enabled)
            {
                Cancel();
                return;
            }

            int count = Task.OptionCount;
            if (!HasValidMapping(count))
            {
                Debug.LogError($"{name}: task '{Task.name}' requires one distinct zone per option and an assigned label for each zone", this);
                Cancel();
                return;
            }

            gauge = new ChargeGauge(chargeSeconds, count);
            title.text = Task.DisplayName;
            SetHint(hint, idleHint);
            for (int i = 0; i < zoneLabels.Length; i++)
            {
                bool visible = i < count;
                zoneLabels[i].gameObject.SetActive(visible);
                if (!visible)
                    continue;

                int option = zoneOptions[i];
                string label = Task.GetOptionLabel(option);
                zoneLabels[i].text = CurrentChoice == option ? label + currentSuffix : label;
                float left = (float)i / count;
                float right = (float)(i + 1) / count;
                SetHorizontalAnchors(zoneLabels[i].rectTransform, left, right);
                SetHorizontalAnchors(highlights[i], left, right);
            }
            RenderGauge();
            if (countdown && IsCoop && !IsSharedSession)
                countdown.Begin(coopTimeLimitSeconds, ResetCharge, null);
        }

        private bool HasValidMapping(int count)
        {
            if (count < TaskDefinition.MinOptions || count > TaskDefinition.MaxOptions ||
                zoneOptions == null || zoneOptions.Length != count || zoneLabels.Length < count)
                return false;

            var seen = new bool[count];
            foreach (int option in zoneOptions)
            {
                if (option < 0 || option >= count || seen[option])
                    return false;
                seen[option] = true;
            }
            return true;
        }

        protected override void OnSubmit()
        {
            if (countdown && countdown.IsRetrying) return;
            if (lockedOption.HasValue || gauge.IsCharging)
                return;

            gauge.StartCharge();
            SetHint(hint, chargingHint);
            RenderGauge();
        }

        protected override void OnSubmitReleased()
        {
            if (countdown && countdown.IsRetrying) return;
            if (lockedOption.HasValue)
                return;

            // Releasing the key that opened the station cannot start or finish a charge.
            int? zone = gauge.Release();
            if (!zone.HasValue)
                return;

            lockedOption = zoneOptions[zone.Value];
            PlayCue(UiCue.Confirm);
            PlayCue(UiCue.Success);
            if (countdown) countdown.Stop();
            SetHint(hint, successHint);
            successRemaining = IsSharedSession ? 0f : successDelaySeconds;
            if (successRemaining <= 0f)
                Complete(lockedOption.Value);
        }

        protected override void OnCancel()
        {
            if (lockedOption.HasValue)
                return;

            PlayCue(UiCue.Back);
            if (IsCoop)
            {
                Cancel();
                return;
            }
            if (!gauge.IsCharging)
            {
                Cancel();
                return;
            }

            ResetCharge();
        }

        private void Update()
        {
            if (successRemaining > 0f)
            {
                successRemaining -= Time.unscaledDeltaTime;
                if (successRemaining <= 0f)
                    Complete(lockedOption.Value);
            }
            else if (gauge != null && gauge.IsCharging)
            {
                int previousZone = gauge.ZoneIndex;
                gauge.Tick(Time.unscaledDeltaTime);
                if (gauge.ZoneIndex != previousZone) PlayCue(UiCue.Step, gauge.Value);
                RenderGauge();
            }
        }

        private void RenderGauge()
        {
            gaugeFill.fillAmount = gauge.Value;
            SetHorizontalAnchors(needle, gauge.Value, gauge.Value);
            for (int i = 0; i < highlights.Length; i++)
            {
                bool active = gauge.IsCharging && i == gauge.ZoneIndex;
                highlights[i].gameObject.SetActive(active);
                zoneLabels[i].color = active ? activeColor : pendingColor;
            }
        }

        private void ResetCharge()
        {
            gauge.Abort();
            SetHint(hint, idleHint);
            RenderGauge();
        }

        private static void SetHorizontalAnchors(RectTransform rect, float start, float end)
        {
            rect.anchorMin = new Vector2(start, rect.anchorMin.y);
            rect.anchorMax = new Vector2(end, rect.anchorMax.y);
        }
    }
}
