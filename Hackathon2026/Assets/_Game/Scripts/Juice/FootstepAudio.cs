using System;
using GameChangers.Input;
using UnityEngine;

namespace GameChangers.Juice
{
    [RequireComponent(typeof(Rigidbody2D), typeof(InputReader), typeof(AudioSource))]
    public sealed class FootstepAudio : MonoBehaviour
    {
        [SerializeField] private AudioClip[] footsteps;
        [SerializeField, Min(0.01f)] private float stepInterval = 0.3f;
        [SerializeField, Min(0f)] private float speedThreshold = 0.2f;
        [SerializeField, Range(0f, 1f)] private float volume = 0.32f;

        private readonly System.Random random = new System.Random();
        private Rigidbody2D body;
        private InputReader input;
        private AudioSource source;
        private double nextStep;

        private void Awake()
        {
            body = GetComponent<Rigidbody2D>();
            input = GetComponent<InputReader>();
            source = GetComponent<AudioSource>();
            if (footsteps == null || footsteps.Length == 0 || Array.Exists(footsteps, clip => !clip))
            {
                Debug.LogError($"{name}: footstep clips are not assigned", this);
                enabled = false;
                return;
            }

            source.playOnAwake = false;
            source.loop = false;
            source.spatialBlend = 0f;
            source.volume = volume;
        }

        private void OnDisable()
        {
            if (source) source.Stop();
        }

        private void Update()
        {
            // The owner input goes neutral during both local and global modals.
            if (input.Move == Vector2.zero || body.linearVelocity.sqrMagnitude <= speedThreshold * speedThreshold)
            {
                if (source.isPlaying) source.Stop();
                return;
            }

            double now = Time.unscaledTimeAsDouble;
            if (now < nextStep) return;
            nextStep = now + stepInterval;
            source.clip = footsteps[random.Next(footsteps.Length)];
            source.Play();
        }
    }
}
