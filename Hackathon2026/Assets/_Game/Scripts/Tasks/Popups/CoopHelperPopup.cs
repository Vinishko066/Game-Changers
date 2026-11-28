using System;
using GameChangers.Core;
using GameChangers.Tasks.Challenges;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace GameChangers.Tasks.Popups
{
    public sealed class CoopHelperPopup : TaskPopupBase
    {
        [SerializeField] private TMP_Text heading;
        [SerializeField] private TMP_Text hint;
        [SerializeField] private GameObject mashRoot;
        [SerializeField] private Image mashFill;
        [SerializeField] private GameObject sequenceRoot;
        [SerializeField] private TMP_Text[] sequenceSlots;
        [SerializeField] private GameObject balanceRoot;
        [SerializeField] private RectTransform balanceIndicator;
        [SerializeField] private RectTransform balanceZone;
        [SerializeField] private Image balanceMeter;
        [SerializeField] private Color correctColor = new Color(0.4f, 0.94f, 0.54f);
        [SerializeField] private Color wrongColor = new Color(1f, 0.34f, 0.38f);
        [SerializeField, Min(0f)] private float wrongFlashSeconds = 0.25f;

        private HelperChallenge settings;
        private string displayHeading;
        private string displayHint;
        private KeySequenceModel avoidedSequence;
        private SequenceDirection? avoidFirst;
        private MashMeter mash;
        private KeySequenceModel sequence;
        private HoldBalanceModel balance;
        private bool held;
        private float wrongRemaining;

        internal SequenceDirection? FirstKey => sequence?.GetKey(0);

        internal void Configure(string header, string instruction, HelperChallenge challenge = null,
            KeySequenceModel ownerSequence = null, SequenceDirection? previousFirstKey = null)
        {
            displayHeading = header;
            displayHint = instruction;
            settings = challenge;
            avoidedSequence = ownerSequence;
            avoidFirst = previousFirstKey;
        }

        private void Awake()
        {
            if (heading && hint && mashRoot && mashFill && sequenceRoot && balanceRoot && balanceIndicator &&
                balanceZone && balanceMeter && sequenceSlots != null &&
                sequenceSlots.Length >= OptionChallenge.MaxSequenceLength && !Array.Exists(sequenceSlots, slot => !slot))
                return;
            Debug.LogError($"{name}: co-op helper presentation references are incomplete", this);
            enabled = false;
        }

        protected override void OnBegin()
        {
            heading.text = displayHeading;
            SetHint(hint, displayHint);
            ChallengeKind kind = settings?.Kind ?? ChallengeKind.None;
            mashRoot.SetActive(kind == ChallengeKind.Mash);
            sequenceRoot.SetActive(kind == ChallengeKind.KeySequence);
            balanceRoot.SetActive(kind == ChallengeKind.HoldBalance);
            switch (kind)
            {
                case ChallengeKind.Mash:
                    mash = new MashMeter(settings.MashFill, settings.MashDecay);
                    mashFill.fillAmount = 0f;
                    break;
                case ChallengeKind.KeySequence:
                    sequence = new KeySequenceModel(avoidedSequence.Length, new System.Random(), avoidedSequence, avoidFirst);
                    for (int i = 0; i < sequenceSlots.Length; i++)
                    {
                        bool visible = i < sequence.Length;
                        sequenceSlots[i].gameObject.SetActive(visible);
                        if (visible) sequenceSlots[i].text = Arrow(sequence.GetKey(i));
                    }
                    PaintSequence(Color.white);
                    break;
                case ChallengeKind.HoldBalance:
                    float zone = TimingNeedle.RandomZoneStart(settings.BalanceZoneHeight, new System.Random());
                    balance = new HoldBalanceModel(zone, settings.BalanceZoneHeight, settings.BalanceSeconds,
                        settings.PushAcceleration, settings.Gravity, settings.Damping, settings.DrainMultiplier);
                    SetY(balanceZone, balance.ZoneStart, balance.ZoneEnd);
                    SetY(balanceIndicator, 0f, 0f);
                    balanceMeter.fillAmount = 0f;
                    break;
            }
        }

        protected override void OnSubmit()
        {
            if (mash != null)
            {
                mash.Press();
                PlayCue(UiCue.Step, mash.Value);
                mashFill.fillAmount = mash.Value;
                if (mash.IsFull)
                {
                    PlayCue(UiCue.Success);
                    Complete(0);
                }
            }
            else if (balance != null)
                held = true;
        }

        protected override void OnSubmitReleased() => held = false;

        protected override void OnNavigate(Vector2 direction)
        {
            if (sequence == null || wrongRemaining > 0f || !KeySequenceModel.TryGetDirection(direction, out var key))
                return;
            var result = sequence.Input(key);
            if (result == SequenceInputResult.Wrong)
            {
                PlayCue(UiCue.Wrong);
                wrongRemaining = wrongFlashSeconds;
                PaintSequence(wrongRemaining > 0f ? wrongColor : Color.white);
                return;
            }
            sequenceSlots[sequence.Progress - 1].color = correctColor;
            PlayCue(UiCue.Step, (float)sequence.Progress / sequence.Length);
            if (result == SequenceInputResult.Completed)
            {
                PlayCue(UiCue.Success);
                Complete(0);
            }
        }

        private void Update()
        {
            if (mash != null)
            {
                mash.Tick(Time.unscaledDeltaTime);
                mashFill.fillAmount = mash.Value;
            }
            if (balance != null)
            {
                bool wasInside = balance.Position >= balance.ZoneStart && balance.Position <= balance.ZoneEnd;
                balance.Tick(Time.unscaledDeltaTime, held);
                if (!wasInside && balance.Position >= balance.ZoneStart && balance.Position <= balance.ZoneEnd)
                    PlayCue(UiCue.Step, balance.Progress);
                SetY(balanceIndicator, balance.Position, balance.Position);
                balanceMeter.fillAmount = balance.Progress;
                if (balance.IsComplete)
                {
                    PlayCue(UiCue.Success);
                    Complete(0);
                }
            }
            if (wrongRemaining > 0f)
            {
                wrongRemaining -= Time.unscaledDeltaTime;
                if (wrongRemaining <= 0f) PaintSequence(Color.white);
            }
        }

        private void PaintSequence(Color color)
        {
            for (int i = 0; i < sequence.Length; i++) sequenceSlots[i].color = color;
        }

        private static void SetY(RectTransform rect, float min, float max)
        {
            rect.anchorMin = new Vector2(rect.anchorMin.x, min);
            rect.anchorMax = new Vector2(rect.anchorMax.x, max);
        }

        private static string Arrow(SequenceDirection direction) => direction switch
        {
            SequenceDirection.Up => "↑",
            SequenceDirection.Down => "↓",
            SequenceDirection.Left => "←",
            _ => "→"
        };
    }
}
