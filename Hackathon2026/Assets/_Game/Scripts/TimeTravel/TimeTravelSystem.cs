using System.Collections;
using GameChangers.Core;
using GameChangers.Flow;
using GameChangers.UI;
using UnityEngine;

namespace GameChangers.TimeTravel
{
    public sealed class TimeTravelSystem : MonoBehaviour
    {
        [SerializeField] private ScreenFader fader;
        [SerializeField] private GameFlowController flow;
        [SerializeField] private TimeLayer initialLayer = TimeLayer.Now;
        [SerializeField, Min(0f)] private float holdInDark = 0.1f;
        [Tooltip("Naps into the Future per run. 0 = no limit. Waking up back in the Now is always allowed.")]
        [SerializeField, Min(0)] private int napsPerRun = 2;
        [SerializeField] private string noNapsText = "No naps left this run";
        [SerializeField, TextArea] private string lastLookText = "Last nap! Look closely: this is your final peek at the future.";
        [SerializeField, TextArea] private string noNapsLeftText = "You're wide awake now. No more naps: trust what you saw.";

        private NapBudget naps;

        public TimeLayer CurrentLayer { get; private set; }
        public bool IsTraveling { get; private set; }
        public int NapsPerRun => naps?.Limit ?? napsPerRun;
        public int NapsLeft => naps?.Left ?? napsPerRun;
        public bool NapsLimited => NapsPerRun > 0;
        public bool OutOfNaps => naps != null && !naps.CanTravelFrom(CurrentLayer);

        public string BlockedReason => flow && !flow.CanTravel ? flow.TravelBlockedReason :
            OutOfNaps ? noNapsText : string.Empty;

        private void Awake()
        {
            CurrentLayer = initialLayer;
            naps = new NapBudget(napsPerRun);
            if (!fader)
            {
                Debug.LogError($"{name}: fader is not assigned", this);
                enabled = false;
            }
        }

        private void Start() => GameEvents.RaiseTimeLayerChanged(CurrentLayer);

        public bool Travel()
        {
            if (!isActiveAndEnabled || IsTraveling || (flow && !flow.CanTravel) || !naps.TrySpend(CurrentLayer))
                return false;

            StartCoroutine(TravelRoutine());
            return true;
        }

        private IEnumerator TravelRoutine()
        {
            IsTraveling = true;
            var target = CurrentLayer == TimeLayer.Now ? TimeLayer.Future : TimeLayer.Now;
            GameEvents.RaiseTravelStarted(target);
            if (!IsTraveling)
                yield break;

            yield return fader.FadeOut();
            CurrentLayer = target;
            GameEvents.RaiseTimeLayerChanged(CurrentLayer);
            if (!IsTraveling)
                yield break;

            if (holdInDark > 0f)
                yield return new WaitForSecondsRealtime(holdInDark);

            yield return fader.FadeIn();
            IsTraveling = false;
            GameEvents.RaiseTravelFinished(CurrentLayer);
            if (naps.IsLimited && naps.Left == 0)
                GameEvents.RaiseFlavorLineShown(null, CurrentLayer == TimeLayer.Future ? lastLookText : noNapsLeftText);
        }

        private void OnDisable()
        {
            if (!IsTraveling)
                return;

            StopAllCoroutines();
            if (fader)
                fader.ResetFade();
            IsTraveling = false;
        }
    }
}
