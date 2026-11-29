using GameChangers.Core;
using GameChangers.Endings;
using GameChangers.TimeTravel;
using UnityEngine;

namespace GameChangers.Audio
{
    [CreateAssetMenu(menuName = "GameChangers/Sound Bank")]
    public sealed class SoundBank : ScriptableObject
    {
        [SerializeField] private AudioClip uiNavigate;
        [SerializeField] private AudioClip uiConfirm;
        [SerializeField] private AudioClip uiBack;
        [SerializeField] private AudioClip challengeStep;
        [SerializeField] private AudioClip challengeWrong;
        [SerializeField] private AudioClip challengeSuccess;
        [SerializeField] private AudioClip challengeFail;
        [SerializeField] private AudioClip countdownTick;
        [SerializeField] private AudioClip focus;
        [SerializeField] private AudioClip talk;
        [SerializeField] private AudioClip popupOpen;
        [SerializeField] private AudioClip popupClose;
        [SerializeField] private AudioClip travelToFuture;
        [SerializeField] private AudioClip travelToNow;
        [SerializeField] private AudioClip doorKnock;
        [SerializeField] private AudioClip endingGood;
        [SerializeField] private AudioClip endingBad;
        [SerializeField] private AudioClip endingSecret;
        [SerializeField] private AudioClip commitSocket;
        [SerializeField] private AudioClip commitServer;
        [SerializeField] private AudioClip commitAc;
        [SerializeField] private AudioClip[] footsteps;
        [SerializeField] private AudioClip musicNow;
        [SerializeField] private AudioClip musicFuture;
        [Tooltip("TV channels in order: each replaces the Now music while it plays.")]
        [SerializeField] private AudioClip[] musicTv;

        internal AudioClip PopupOpen => popupOpen;
        internal AudioClip PopupClose => popupClose;
        internal AudioClip Focus => focus;
        internal AudioClip Talk => talk;
        internal AudioClip DoorKnock => doorKnock;
        internal AudioClip Travel(TimeLayer target) => target == TimeLayer.Future ? travelToFuture : travelToNow;
        internal AudioClip Music(TimeLayer layer) => layer == TimeLayer.Future ? musicFuture : musicNow;

        internal AudioClip Cue(UiCue cue) => cue switch
        {
            UiCue.Navigate => uiNavigate,
            UiCue.Confirm => uiConfirm,
            UiCue.Back => uiBack,
            UiCue.Step => challengeStep,
            UiCue.Wrong => challengeWrong,
            UiCue.Success => challengeSuccess,
            UiCue.Fail => challengeFail,
            UiCue.CountdownTick => countdownTick,
            _ => null
        };

        internal AudioClip Ending(EndingTone tone) => tone switch
        {
            EndingTone.Good => endingGood,
            EndingTone.Bad => endingBad,
            EndingTone.Secret => endingSecret,
            _ => null
        };

        public AudioClip CommitSocket => commitSocket;
        public AudioClip CommitServer => commitServer;
        public AudioClip CommitAc => commitAc;
        public System.Collections.Generic.IReadOnlyList<AudioClip> Footsteps => footsteps;
        public System.Collections.Generic.IReadOnlyList<AudioClip> TvChannels =>
            musicTv ?? System.Array.Empty<AudioClip>();
    }
}
