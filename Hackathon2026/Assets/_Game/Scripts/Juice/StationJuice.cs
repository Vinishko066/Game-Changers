using GameChangers.Audio;
using GameChangers.Core;
using GameChangers.Model;
using GameChangers.Tasks;
using UnityEngine;

namespace GameChangers.Juice
{
    public sealed class StationJuice : MonoBehaviour
    {
        [SerializeField] private TaskStation station;
        [SerializeField] private AudioService audioService;
        [SerializeField] private AudioClip commitClip;
        [SerializeField] private ParticleSystem sparks;

        private void Awake()
        {
            if (station && station.Task && audioService && commitClip && sparks)
                return;

            Debug.LogError($"{name}: station juice references are incomplete", this);
            enabled = false;
        }

        private void OnEnable() => GameEvents.ChoiceChanged += OnChoice;
        private void OnDisable() => GameEvents.ChoiceChanged -= OnChoice;

        private void OnChoice(TaskDefinition task, int option)
        {
            if (task != station.Task) return;

            audioService.PlaySfx(commitClip);
            if (!sparks.gameObject.activeInHierarchy) return;
            sparks.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            sparks.Play();
        }
    }
}
