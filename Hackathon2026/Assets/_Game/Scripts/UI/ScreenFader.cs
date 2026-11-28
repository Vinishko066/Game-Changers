using System.Collections;
using UnityEngine;

namespace GameChangers.UI
{
    [RequireComponent(typeof(CanvasGroup))]
    public sealed class ScreenFader : MonoBehaviour
    {
        [SerializeField, Min(0.01f)] private float halfDuration = 0.35f;

        private CanvasGroup group;

        private void Awake()
        {
            group = GetComponent<CanvasGroup>();
            group.blocksRaycasts = false;
            ResetFade();
        }

        public IEnumerator FadeOut() => FadeTo(1f);

        public IEnumerator FadeIn() => FadeTo(0f);

        internal void ResetFade()
        {
            if (group)
                group.alpha = 0f;
        }

        private IEnumerator FadeTo(float target)
        {
            float start = group.alpha;
            float elapsed = 0f;
            while (elapsed < halfDuration)
            {
                yield return null;
                elapsed += Time.unscaledDeltaTime;
                group.alpha = Mathf.Lerp(start, target, elapsed / halfDuration);
            }

            group.alpha = target;
        }
    }
}
