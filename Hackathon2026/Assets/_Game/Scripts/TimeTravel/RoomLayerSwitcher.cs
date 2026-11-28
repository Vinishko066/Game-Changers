using GameChangers.Core;
using UnityEngine;

namespace GameChangers.TimeTravel
{
    public sealed class RoomLayerSwitcher : MonoBehaviour
    {
        [SerializeField] private GameObject nowLayer;
        [SerializeField] private GameObject futureLayer;

        private void Awake()
        {
            if (!nowLayer || !futureLayer)
            {
                Debug.LogError($"{name}: {(!nowLayer ? nameof(nowLayer) : nameof(futureLayer))} is not assigned", this);
                enabled = false;
            }
        }

        private void OnEnable()
        {
            GameEvents.TimeLayerChanged += ApplyLayer;
        }

        private void OnDisable()
        {
            GameEvents.TimeLayerChanged -= ApplyLayer;
        }

        private void ApplyLayer(TimeLayer layer)
        {
            nowLayer.SetActive(layer == TimeLayer.Now);
            futureLayer.SetActive(layer == TimeLayer.Future);
        }
    }
}
