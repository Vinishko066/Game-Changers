using UnityEngine;

namespace GameChangers.Player
{
    // A teammate who was not picked, asleep on a beanbag or at the desk, with floating "Z"s.
    public sealed class SleepingCharacter : MonoBehaviour
    {
        [SerializeField] private SpriteRenderer body;
        [SerializeField] private SpriteRenderer[] zs;
        [Tooltip("At the desk the student is seen from behind, head down; on a beanbag, slumped facing us.")]
        [SerializeField] private bool backView;
        [SerializeField] private float tiltDegrees = 18f;
        [SerializeField, Min(0.1f)] private float zCycleSeconds = 2.4f;
        [SerializeField] private float zRise = 0.6f;
        [SerializeField, Min(0f)] private float breathScale = 0.025f;

        [Tooltip("How long a poked sleeper stirs: sits up a little and the Zs stop.")]
        [SerializeField, Min(0.1f)] private float pokeSeconds = 1.2f;

        private Vector3 bodyScale;
        private Vector3 bodyPosition;
        private Vector3[] zStart;
        private float stirUntil;

        public CharacterDefinition Character { get; private set; }
        public bool IsStirring => Time.unscaledTime < stirUntil;

        // A poke wakes them for a moment; they flinch and drop back to sleep.
        public void Poke() => stirUntil = Time.unscaledTime + pokeSeconds;

        private void Awake()
        {
            if (!body || zs == null)
            {
                Debug.LogError($"{name}: body or zs is not assigned", this);
                enabled = false;
                return;
            }

            bodyScale = body.transform.localScale;
            bodyPosition = body.transform.localPosition;
            zStart = new Vector3[zs.Length];
            for (int index = 0; index < zs.Length; index++)
                zStart[index] = zs[index] ? zs[index].transform.localPosition : Vector3.zero;
        }

        public void Show(CharacterDefinition character)
        {
            Character = character;
            if (!character)
            {
                gameObject.SetActive(false);
                return;
            }

            body.sprite = backView ? character.UpFirst : character.Idle;
            body.transform.localRotation = Quaternion.Euler(0f, 0f, tiltDegrees);
            gameObject.SetActive(true);
        }

        public void Hide() => Show(null);

        private void Update()
        {
            float time = Time.unscaledTime;
            float breath = 1f + breathScale * Mathf.Sin(time * Mathf.PI * 2f / 3.2f);
            body.transform.localScale = new Vector3(bodyScale.x, bodyScale.y * breath, bodyScale.z);
            bool stirring = time < stirUntil;
            float stir = stirring ? 1f - (stirUntil - time) / pokeSeconds : 1f;
            // Half upright with a small jolt at the start, then settle back into the sleeping tilt.
            float tilt = stirring ? Mathf.Lerp(tiltDegrees * 0.35f, tiltDegrees, stir * stir) : tiltDegrees;
            body.transform.localRotation = Quaternion.Euler(0f, 0f, tilt);
            float hop = stirring ? 0.08f * Mathf.Sin(Mathf.Clamp01(stir * 4f) * Mathf.PI) : 0f;
            body.transform.localPosition = bodyPosition + new Vector3(0f, hop, 0f);
            for (int index = 0; index < zs.Length; index++)
            {
                var z = zs[index];
                if (!z)
                    continue;
                if (stirring)
                {
                    var hidden = z.color;
                    hidden.a = 0f;
                    z.color = hidden;
                    continue;
                }
                float phase = Mathf.Repeat(time / zCycleSeconds + index / (float)zs.Length, 1f);
                z.transform.localPosition = zStart[index] + new Vector3(0.12f * Mathf.Sin(phase * 6f), zRise * phase, 0f);
                var color = z.color;
                color.a = Mathf.Sin(phase * Mathf.PI);
                z.color = color;
            }
        }
    }
}
