using System;
using GameChangers.Core;
using GameChangers.Model;
using GameChangers.Tasks.Challenges;
using TMPro;
using UnityEngine;

namespace GameChangers.Tasks.Popups
{
    public sealed class ChallengePopup : TaskPopupBase
    {
        private enum Phase
        {
            List,
            Challenge,
            Succeeded
        }

        [SerializeField] private GameObject listRoot;
        [SerializeField] private TMP_Text title;
        [SerializeField] private TMP_Text[] optionLabels = new TMP_Text[TaskDefinition.MaxOptions];
        [SerializeField] private GameObject[] highlights = new GameObject[TaskDefinition.MaxOptions];
        [SerializeField] private TMP_Text hint;
        [SerializeField, TextArea] private string listHintText = "↑/↓ choose    E confirm    Esc back";
        [SerializeField] private string currentSuffix = " (current)";

        [SerializeField] private OptionChallenge[] optionChallenges = new OptionChallenge[TaskDefinition.MaxOptions];
        [SerializeField] private GameObject challengeRoot;
        [SerializeField] private TMP_Text challengeTitle;
        [SerializeField] private TMP_Text challengeHint;
        [SerializeField] private GameObject meterRoot;
        [SerializeField] private UnityEngine.UI.Image meterFill;
        [SerializeField] private GameObject sequenceRoot;
        [SerializeField] private TMP_Text[] sequenceSlots = new TMP_Text[OptionChallenge.MaxSequenceLength];
        [SerializeField] private Color pendingColor = Color.white;
        [SerializeField] private Color correctColor = Color.green;
        [SerializeField] private Color wrongColor = Color.red;
        [SerializeField, Min(0f)] private float wrongFlashSeconds = 0.25f;
        [SerializeField, Min(0f)] private float successDelaySeconds = 0.2f;
        [SerializeField] private string mashHintText = "Mash E    Esc back";
        [SerializeField] private string sequenceHintText = "Type the keys    Esc back";
        [SerializeField] private GameObject timingRoot;
        [SerializeField] private RectTransform timingNeedle;
        [SerializeField] private RectTransform timingZone;
        [SerializeField] private UnityEngine.UI.Graphic timingFlash;
        [SerializeField] private string timingHintText = "Press E in the green zone    Esc back";
        [SerializeField] private string timingSuccessText = "Plugged in";
        [SerializeField] private ChallengeCountdown countdown;
        [SerializeField] private UnityEngine.UI.Image socketPanel;
        [SerializeField] private Sprite[] pluggedSocketSprites;

        private Phase phase;
        private int selected;
        private ChallengeKind activeKind;
        private MashMeter meter;
        private KeySequenceModel sequence;
        private KeySequenceModel avoidInitialSequence;
        private TimingNeedle timing;
        private System.Random timingRandom;
        private float wrongFlashRemaining;
        private float successRemaining;
        private Sprite emptySocketSprite;
        private Vector2 socketPanelPosition;
        private float socketPixelScale;

        internal OptionChallenge SettingsAt(int option) => optionChallenges[option];
        internal KeySequenceModel ActiveSequence => sequence;
        internal void AvoidInitialSequence(KeySequenceModel previous) => avoidInitialSequence = previous;

        private void Awake()
        {
            string missing = GetMissingReference();
            if (missing == null)
            {
                if (socketPanel)
                {
                    emptySocketSprite = socketPanel.sprite;
                    var rect = socketPanel.rectTransform;
                    socketPanelPosition = rect.anchoredPosition;
                    socketPixelScale = Mathf.Min(rect.rect.width / emptySocketSprite.rect.width,
                        rect.rect.height / emptySocketSprite.rect.height);
                }
                return;
            }

            Debug.LogError($"{name}: {missing} is not assigned", this);
            enabled = false;
        }

        private string GetMissingReference()
        {
            if (!listRoot) return nameof(listRoot);
            if (!title) return nameof(title);
            if (!hint) return nameof(hint);
            if (optionLabels == null || optionLabels.Length < TaskDefinition.MinOptions ||
                Array.Exists(optionLabels, label => !label))
                return nameof(optionLabels);
            if (highlights == null || highlights.Length != optionLabels.Length ||
                Array.Exists(highlights, highlight => !highlight))
                return $"{nameof(highlights)} (one per option label)";
            if (optionChallenges == null || Array.Exists(optionChallenges, settings => settings == null))
                return nameof(optionChallenges);
            if (!challengeRoot) return nameof(challengeRoot);
            if (!challengeTitle) return nameof(challengeTitle);
            if (!challengeHint) return nameof(challengeHint);
            if (socketPanel && (!socketPanel.sprite || pluggedSocketSprites == null ||
                pluggedSocketSprites.Length != optionLabels.Length || Array.Exists(pluggedSocketSprites, sprite => !sprite)))
                return nameof(pluggedSocketSprites);
            if (!countdown && Array.Exists(optionChallenges, option => option.CoopTimeLimitSeconds > 0f))
                return nameof(countdown);
            if (Uses(ChallengeKind.Mash))
            {
                if (!meterRoot) return nameof(meterRoot);
                if (!meterFill) return nameof(meterFill);
            }
            if (Uses(ChallengeKind.KeySequence))
            {
                if (!sequenceRoot) return nameof(sequenceRoot);
                if (sequenceSlots == null || sequenceSlots.Length < OptionChallenge.MaxSequenceLength ||
                    Array.Exists(sequenceSlots, slot => !slot))
                    return $"{nameof(sequenceSlots)} (at least {OptionChallenge.MaxSequenceLength})";
            }
            if (Uses(ChallengeKind.Timing))
            {
                if (!timingRoot) return nameof(timingRoot);
                if (!timingNeedle) return nameof(timingNeedle);
                if (!timingZone) return nameof(timingZone);
                if (!timingFlash) return nameof(timingFlash);
            }
            return null;
        }

        private bool Uses(ChallengeKind kind) => Array.Exists(optionChallenges, option => option.Kind == kind);

        protected override void OnBegin()
        {
            if (!enabled)
            {
                Cancel();
                return;
            }

            int optionCount = Task.OptionCount;
            if (optionLabels.Length < optionCount || optionChallenges.Length < optionCount)
            {
                Debug.LogError($"{name}: task '{Task.name}' has {optionCount} options but the popup has " +
                    $"{optionLabels.Length} label slots and {optionChallenges.Length} challenge slots", this);
                Cancel();
                return;
            }

            title.text = Task.DisplayName;
            for (int index = 0; index < optionLabels.Length; index++)
            {
                bool hasOption = index < optionCount;
                if (hasOption)
                {
                    string label = Task.GetOptionLabel(index);
                    optionLabels[index].text = CurrentChoice == index ? label + currentSuffix : label;
                }

                optionLabels[index].gameObject.SetActive(hasOption);
            }

            int current = CurrentChoice.GetValueOrDefault();
            selected = current >= 0 && current < optionCount ? current : 0;
            RefreshHighlights();
            if (ForcedOption.HasValue)
            {
                selected = ForcedOption.Value;
                StartChallenge(optionChallenges[selected]);
            }
            else
                ShowList();
        }

        protected override void OnNavigate(Vector2 direction)
        {
            if (countdown && countdown.IsRetrying) return;
            if (phase == Phase.List)
            {
                if (direction.x == 0f && direction.y == 0f)
                    return;

                bool vertical = Mathf.Abs(direction.y) >= Mathf.Abs(direction.x);
                bool previous = vertical ? direction.y > 0f : direction.x < 0f;
                int step = previous ? -1 : 1;
                int previousSelection = selected;
                selected = Mathf.Clamp(selected + step, 0, Task.OptionCount - 1);
                if (selected != previousSelection) PlayCue(UiCue.Navigate);
                RefreshHighlights();
            }
            else if (phase == Phase.Challenge && activeKind == ChallengeKind.KeySequence &&
                     wrongFlashRemaining <= 0f && KeySequenceModel.TryGetDirection(direction, out var key))
            {
                EnterSequenceKey(key);
            }
        }

        protected override void OnSubmit()
        {
            if (countdown && countdown.IsRetrying) return;
            if (phase == Phase.List)
            {
                PlayCue(UiCue.Confirm);
                if (IsOptionPicker)
                {
                    Complete(selected);
                    return;
                }
                OptionChallenge settings = optionChallenges[selected];
                if (CurrentChoice == selected || settings.Kind == ChallengeKind.None)
                    Succeed(0f);
                else
                    StartChallenge(settings);
            }
            else if (phase == Phase.Challenge && activeKind == ChallengeKind.Mash)
            {
                meter.Press();
                PlayCue(UiCue.Step, meter.Value);
                meterFill.fillAmount = meter.Value;
                if (meter.IsFull)
                    Succeed(successDelaySeconds);
            }
            else if (phase == Phase.Challenge && activeKind == ChallengeKind.Timing && wrongFlashRemaining <= 0f)
            {
                if (timing.IsInZone(timing.Position))
                {
                    SetHint(challengeHint, timingSuccessText);
                    Succeed(successDelaySeconds);
                }
                else
                {
                    PlayCue(UiCue.Wrong);
                    ResetTiming(optionChallenges[selected]);
                    wrongFlashRemaining = wrongFlashSeconds;
                    timingFlash.gameObject.SetActive(wrongFlashRemaining > 0f);
                }
            }
        }

        protected override void OnCancel()
        {
            if (phase == Phase.List || phase == Phase.Challenge) PlayCue(UiCue.Back);
            if (phase == Phase.List)
                Cancel();
            else if (phase == Phase.Challenge && IsCoop)
                Cancel();
            else if (phase == Phase.Challenge)
                ShowList();
        }

        private void Update()
        {
            float deltaSeconds = Time.unscaledDeltaTime;
            if (phase == Phase.Succeeded && successRemaining > 0f)
            {
                successRemaining -= deltaSeconds;
                if (successRemaining <= 0f)
                    Complete(selected);
            }
            else if (phase == Phase.Challenge && (!countdown || !countdown.IsRetrying))
            {
                if (activeKind == ChallengeKind.Mash)
                {
                    meter.Tick(deltaSeconds);
                    meterFill.fillAmount = meter.Value;
                }
                else if (wrongFlashRemaining > 0f)
                {
                    wrongFlashRemaining -= deltaSeconds;
                    if (wrongFlashRemaining <= 0f)
                    {
                        if (activeKind == ChallengeKind.Timing)
                            timingFlash.gameObject.SetActive(false);
                        else
                            SetSequenceColor(pendingColor);
                    }
                }
                else if (activeKind == ChallengeKind.Timing)
                {
                    timing.Tick(deltaSeconds);
                    SetHorizontalAnchors(timingNeedle, timing.Position, timing.Position);
                }
            }
        }

        private void ShowList()
        {
            if (countdown) countdown.Stop();
            phase = Phase.List;
            ShowSocketConnection(CurrentChoice);
            SetHint(hint, listHintText);
            challengeRoot.SetActive(false);
            listRoot.SetActive(true);
        }

        private void RefreshHighlights()
        {
            for (int index = 0; index < highlights.Length; index++)
                highlights[index].SetActive(index == selected);
        }

        private void StartChallenge(OptionChallenge settings, bool restarting = false)
        {
            switch (settings.Kind)
            {
                case ChallengeKind.Mash:
                    meter = new MashMeter(settings.MashFillPerPress, settings.MashDecayPerSecond);
                    meterFill.fillAmount = 0f;
                    SetHint(challengeHint, mashHintText);
                    break;
                case ChallengeKind.KeySequence:
                    sequence = new KeySequenceModel(settings.SequenceLength, new System.Random(),
                        restarting ? sequence : avoidInitialSequence);
                    wrongFlashRemaining = 0f;
                    for (int index = 0; index < sequenceSlots.Length; index++)
                    {
                        TMP_Text slot = sequenceSlots[index];
                        bool hasKey = index < sequence.Length;
                        if (hasKey)
                        {
                            slot.text = GetArrow(sequence.GetKey(index));
                            slot.color = pendingColor;
                        }

                        slot.gameObject.SetActive(hasKey);
                    }

                    SetHint(challengeHint, sequenceHintText);
                    break;
                case ChallengeKind.Timing:
                    timingRandom ??= new System.Random();
                    ResetTiming(settings);
                    ShowSocketConnection(null);
                    wrongFlashRemaining = 0f;
                    timingFlash.gameObject.SetActive(false);
                    SetHint(challengeHint, timingHintText);
                    break;
                default:
                    Debug.LogError($"{name}: unsupported challenge kind {settings.Kind}", this);
                    return;
            }

            phase = Phase.Challenge;
            activeKind = settings.Kind;
            challengeTitle.text = Task.GetOptionLabel(selected);
            if (meterRoot) meterRoot.SetActive(activeKind == ChallengeKind.Mash);
            if (sequenceRoot) sequenceRoot.SetActive(activeKind == ChallengeKind.KeySequence);
            if (timingRoot) timingRoot.SetActive(activeKind == ChallengeKind.Timing);
            listRoot.SetActive(false);
            challengeRoot.SetActive(true);
            if (!restarting && countdown && IsCoop && !IsSharedSession)
                countdown.Begin(settings.CoopTimeLimitSeconds, null, () => StartChallenge(settings, true));
        }

        private void ResetTiming(OptionChallenge settings)
        {
            float zoneStart = TimingNeedle.RandomZoneStart(settings.TimingZoneWidth, timingRandom);
            timing = new TimingNeedle(settings.TimingSpeed, zoneStart, settings.TimingZoneWidth);
            SetHorizontalAnchors(timingZone, timing.ZoneStart, timing.ZoneEnd);
            SetHorizontalAnchors(timingNeedle, timing.Position, timing.Position);
        }

        private static void SetHorizontalAnchors(RectTransform rect, float start, float end)
        {
            rect.anchorMin = new Vector2(start, rect.anchorMin.y);
            rect.anchorMax = new Vector2(end, rect.anchorMax.y);
        }

        private void EnterSequenceKey(SequenceDirection key)
        {
            SequenceInputResult result = sequence.Input(key);
            if (result == SequenceInputResult.Wrong)
            {
                PlayCue(UiCue.Wrong);
                wrongFlashRemaining = wrongFlashSeconds;
                SetSequenceColor(wrongFlashRemaining > 0f ? wrongColor : pendingColor);
                return;
            }

            sequenceSlots[sequence.Progress - 1].color = correctColor;
            PlayCue(UiCue.Step, (float)sequence.Progress / sequence.Length);
            if (result == SequenceInputResult.Completed)
                Succeed(successDelaySeconds);
        }

        private void SetSequenceColor(Color color)
        {
            for (int index = 0; index < sequence.Length; index++)
                sequenceSlots[index].color = color;
        }

        private void Succeed(float delaySeconds)
        {
            if (phase == Phase.Challenge) PlayCue(UiCue.Success);
            if (countdown) countdown.Stop();
            phase = Phase.Succeeded;
            ShowSocketConnection(selected);
            successRemaining = IsSharedSession ? 0f : delaySeconds;
            if (successRemaining <= 0f)
                Complete(selected);
        }

        private void ShowSocketConnection(int? option)
        {
            if (!socketPanel)
                return;

            Sprite sprite = option.HasValue ? pluggedSocketSprites[option.Value] : emptySocketSprite;
            var rect = socketPanel.rectTransform;
            var size = sprite.rect.size * socketPixelScale;
            rect.sizeDelta = size;
            // The socket artwork shares a lower-left corner across its four states.
            rect.anchoredPosition = socketPanelPosition +
                Vector2.Scale(size - emptySocketSprite.rect.size * socketPixelScale, rect.pivot);
            socketPanel.sprite = sprite;
        }

        private static string GetArrow(SequenceDirection direction) => direction switch
        {
            SequenceDirection.Up => "↑",
            SequenceDirection.Down => "↓",
            SequenceDirection.Left => "←",
            SequenceDirection.Right => "→",
            _ => throw new ArgumentOutOfRangeException(nameof(direction))
        };
    }
}
