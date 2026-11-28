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

        public TimeLayer CurrentLayer { get; private set; }
        public bool IsTraveling { get; private set; }
        public string BlockedReason => flow && !flow.CanTravel ? flow.TravelBlockedReason : string.Empty;

        private void Awake()
        {
            CurrentLayer = initialLayer;
            if (!fader)
            {
                Debug.LogError($"{name}: fader is not assigned", this);
                enabled = false;
            }
        }

        private void Start() => GameEvents.RaiseTimeLayerChanged(CurrentLayer);

        public bool Travel()
        {
            if (!isActiveAndEnabled || IsTraveling || (flow && !flow.CanTravel))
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
