using System.Collections.Generic;
using GameChangers.Core;
using GameChangers.Endings;
using GameChangers.Flow;
using GameChangers.Input;
using GameChangers.Interaction;
using GameChangers.Model;
using GameChangers.Player;
using GameChangers.TimeTravel;
using UnityEngine;

namespace GameChangers.Audio
{
    public sealed class AudioService : MonoBehaviour
    {
        [SerializeField, Range(0f, 1f)] private float musicVolume = 0.35f;
        [SerializeField, Range(0f, 1f)] private float sfxVolume = 0.8f;
        [SerializeField, Min(0f)] private float crossfadeSeconds = 0.6f;
        [SerializeField, Range(0f, 1f)] private float endingDuck = 0.3f;
        [SerializeField, Min(1)] private int sfxVoices = 8;
        [SerializeField] private SoundBank bank;

        private readonly System.Random random = new System.Random();
        private readonly Dictionary<PlayerInteractor, Interactable> focusByPlayer = new();
        private readonly AudioSource[] music = new AudioSource[2];
        private readonly float[] gains = new float[2];
        private readonly float[] startGains = new float[2];
        private AudioSource[] voices;
        private CueLimiter limiter;
        private int activeMusic = -1;
        private int nextVoice;
        private double fadeStart;
        private bool ducked;
        private AudioClip nowOverride;
        private TimeLayer currentLayer = TimeLayer.Now;

        private void Awake()
        {
            if (!bank)
            {
                Debug.LogError($"{name}: sound bank is not assigned", this);
                enabled = false;
                return;
            }

            music[0] = CreateSource(true);
            music[1] = CreateSource(true);
            voices = new AudioSource[Mathf.Max(1, sfxVoices)];
            for (int index = 0; index < voices.Length; index++)
                voices[index] = CreateSource(false);
            limiter = new CueLimiter(0.045, voices.Length, 0.18);
        }

        private AudioSource CreateSource(bool loop)
        {
            var source = gameObject.AddComponent<AudioSource>();
            source.playOnAwake = false;
            source.loop = loop;
            source.spatialBlend = 0f;
            return source;
        }

        private void OnEnable()
        {
            GameEvents.UiCueRaised += OnCue;
            GameEvents.InteractionFocusChanged += OnFocus;
            GameEvents.FlavorLineShown += OnFlavor;
            GameEvents.PopupOpened += OnPopupOpened;
            GameEvents.PopupClosed += OnPopupClosed;
            GameEvents.TravelStarted += OnTravel;
            GameEvents.TimeLayerChanged += PlayMusic;
            GameEvents.SubmitRequested += OnSubmit;
            GameEvents.EndingReached += OnEnding;
            GameEvents.FlowStateChanged += OnFlow;
        }

        private void OnDisable()
        {
            GameEvents.UiCueRaised -= OnCue;
            GameEvents.InteractionFocusChanged -= OnFocus;
            GameEvents.FlavorLineShown -= OnFlavor;
            GameEvents.PopupOpened -= OnPopupOpened;
            GameEvents.PopupClosed -= OnPopupClosed;
            GameEvents.TravelStarted -= OnTravel;
            GameEvents.TimeLayerChanged -= PlayMusic;
            GameEvents.SubmitRequested -= OnSubmit;
            GameEvents.EndingReached -= OnEnding;
            GameEvents.FlowStateChanged -= OnFlow;
            focusByPlayer.Clear();
            foreach (var source in music)
                if (source) source.Stop();
            if (voices != null)
                foreach (var voice in voices) voice.Stop();
            activeMusic = -1;
        }

        public void PlaySfx(AudioClip clip, float pitch = 1f, float volume = 1f)
        {
            if (!isActiveAndEnabled || !clip ||
                !limiter.TryPlay(clip.GetInstanceID(), Time.unscaledTimeAsDouble))
                return;

            int index = nextVoice;
            for (int offset = 0; offset < voices.Length; offset++)
            {
                int candidate = (nextVoice + offset) % voices.Length;
                if (voices[candidate].isPlaying) continue;
                index = candidate;
                break;
            }

            AudioSource voice = voices[index];
            voice.Stop();
            voice.clip = clip;
            voice.pitch = pitch;
            voice.volume = sfxVolume * Mathf.Clamp01(volume);
            voice.Play();
            nextVoice = (index + 1) % voices.Length;
        }

        private void Update()
        {
            if (activeMusic >= 0)
                UpdateMusic();
        }

        // The TV replaces the Now music while a channel plays. The Future keeps its own loop.
        public void SetNowMusicOverride(AudioClip clip)
        {
            nowOverride = clip;
            if (isActiveAndEnabled && activeMusic >= 0 && currentLayer == TimeLayer.Now)
                PlayMusic(TimeLayer.Now);
        }

        public AudioClip CurrentMusic => activeMusic >= 0 ? music[activeMusic].clip : null;

        private void PlayMusic(TimeLayer layer)
        {
            currentLayer = layer;
            AudioClip clip = layer == TimeLayer.Now && nowOverride ? nowOverride : bank.Music(layer);
            if (!clip || (activeMusic >= 0 && music[activeMusic].clip == clip)) return;
            AudioClip previous = activeMusic >= 0 ? music[activeMusic].clip : null;
            // Only loops of the same length share an arrangement worth continuing; otherwise start at the top.
            bool pairedLoops = previous && IsBankLoop(previous) && IsBankLoop(clip) && previous.samples == clip.samples;

            int next = activeMusic == 0 ? 1 : 0;
            if (activeMusic < 0)
            {
                gains[next] = 1f;
                gains[1 - next] = 0f;
            }
            startGains[0] = gains[0];
            startGains[1] = gains[1];

            if (music[next].clip != clip || !music[next].isPlaying)
            {
                music[next].clip = clip;
                music[next].volume = MusicGain(next);
                if (pairedLoops)
                {
                    // The paired loops share tempo and length, so retain the position in the arrangement.
                    music[next].timeSamples = music[activeMusic].timeSamples % clip.samples;
                }
                else
                    music[next].timeSamples = 0;
                music[next].Play();
            }
            activeMusic = next;
            fadeStart = Time.unscaledTimeAsDouble;
            UpdateMusic();
        }

        private void UpdateMusic()
        {
            float progress = crossfadeSeconds > 0f
                ? Mathf.Clamp01((float)((Time.unscaledTimeAsDouble - fadeStart) / crossfadeSeconds))
                : 1f;
            int outgoing = 1 - activeMusic;
            gains[activeMusic] = Mathf.Lerp(startGains[activeMusic], 1f, progress);
            gains[outgoing] = Mathf.Lerp(startGains[outgoing], 0f, progress);
            music[activeMusic].volume = MusicGain(activeMusic);
            music[outgoing].volume = MusicGain(outgoing);
            if (progress >= 1f && music[outgoing].isPlaying)
                music[outgoing].Stop();
        }

        private bool IsBankLoop(AudioClip clip) => clip == bank.Music(TimeLayer.Now) || clip == bank.Music(TimeLayer.Future);

        private float MusicGain(int index) => gains[index] * musicVolume * (ducked ? endingDuck : 1f);

        private void OnCue(UiCue cue, float progress) =>
            PlaySfx(bank.Cue(cue), cue == UiCue.Step ? Mathf.Lerp(1f, 1.5f, progress) : 1f);

        private void OnFocus(PlayerInteractor player, Interactable focus)
        {
            if (!player) return;
            if (!focus)
            {
                focusByPlayer.Remove(player);
                return;
            }
            if (focusByPlayer.TryGetValue(player, out var previous) && previous == focus) return;
            focusByPlayer[player] = focus;
            PlaySfx(bank.Focus);
        }

        private void OnFlavor(Interactable source, string line) => PlaySfx(bank.Talk, 0.9f + 0.25f * (float)random.NextDouble());
        private void OnPopupOpened(TaskDefinition task, InputReader owner) => PlaySfx(bank.PopupOpen);
        private void OnPopupClosed(TaskDefinition task, InputReader owner) => PlaySfx(bank.PopupClose);
        private void OnTravel(TimeLayer target) => PlaySfx(bank.Travel(target));
        private void OnSubmit(InputReader owner) => PlaySfx(bank.DoorKnock);

        private void OnEnding(EndingDefinition ending)
        {
            ducked = true;
            if (activeMusic >= 0) UpdateMusic();
            PlaySfx(bank.Ending(ending.Tone));
        }

        private void OnFlow(GameFlowState state)
        {
            if (state != GameFlowState.Intro) return;
            ducked = false;
            PlayMusic(TimeLayer.Now);
        }
    }
}
