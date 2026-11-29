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

        private Vector3 bodyScale;
        private Vector3[] zStart;

        public CharacterDefinition Character { get; private set; }

        private void Awake()
        {
            if (!body || zs == null)
            {
                Debug.LogError($"{name}: body or zs is not assigned", this);
                enabled = false;
                return;
            }

            bodyScale = body.transform.localScale;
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
            for (int index = 0; index < zs.Length; index++)
            {
                var z = zs[index];
                if (!z)
                    continue;
                float phase = Mathf.Repeat(time / zCycleSeconds + index / (float)zs.Length, 1f);
                z.transform.localPosition = zStart[index] + new Vector3(0.12f * Mathf.Sin(phase * 6f), zRise * phase, 0f);
                var color = z.color;
                color.a = Mathf.Sin(phase * Mathf.PI);
                z.color = color;
            }
        }
    }
}
