using System.Collections.Generic;
using GameChangers.Core;
using GameChangers.Input;
using GameChangers.Interaction;
using GameChangers.TimeTravel;
using UnityEngine;

namespace GameChangers.Player
{
    [RequireComponent(typeof(InputReader))]
    public sealed class PlayerInteractor : MonoBehaviour
    {
        [SerializeField, Min(0f)] private float radius = 0.9f;
        [SerializeField] private Vector2 offset = new Vector2(0f, 0.2f);
        [SerializeField] private LayerMask interactableMask;

        private readonly List<Collider2D> hits = new List<Collider2D>();
        private TimeLayer currentLayer = TimeLayer.Now;
        private ContactFilter2D contactFilter;
        private InputReader input;
        private Interactable focus;

        public InputReader Input => input;

        private Vector2 QueryOrigin => (Vector2)transform.position + offset;

        private void Awake()
        {
            input = GetComponent<InputReader>();
            contactFilter = new ContactFilter2D { useTriggers = true };
            contactFilter.SetLayerMask(interactableMask);
        }

        private void OnEnable()
        {
            input.InteractPressed += OnInteractPressed;
            GameEvents.TimeLayerChanged += OnTimeLayerChanged;
        }

        private void OnDisable()
        {
            GameEvents.TimeLayerChanged -= OnTimeLayerChanged;
            if (input)
                input.InteractPressed -= OnInteractPressed;

            SetFocus(null);
        }

        private void OnTimeLayerChanged(TimeLayer layer) => currentLayer = layer;

        private void FixedUpdate()
        {
            var origin = QueryOrigin;
            int count = Physics2D.OverlapCircle(origin, radius, contactFilter, hits);
            Interactable nearest = null;
            float nearestDistance = float.PositiveInfinity;

            for (int i = 0; i < count; i++)
            {
                var hit = hits[i];
                if (!hit.isTrigger || !hit.TryGetComponent<Interactable>(out var candidate) ||
                    !candidate.isActiveAndEnabled || !candidate.CanInteract(currentLayer))
                    continue;

                var distance = (hit.ClosestPoint(origin) - origin).sqrMagnitude;
                if (distance < nearestDistance || (distance == nearestDistance && candidate == focus))
                {
                    nearest = candidate;
                    nearestDistance = distance;
                }
            }

            SetFocus(nearest);
        }

        private void SetFocus(Interactable next)
        {
            if (ReferenceEquals(focus, next))
                return;

            focus = next;
            GameEvents.RaiseInteractionFocusChanged(this, focus);
        }

        private void OnInteractPressed()
        {
            if (focus && focus.isActiveAndEnabled && focus.CanInteract(currentLayer))
                focus.Interact(new InteractionContext(input, transform));
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.DrawWireSphere(QueryOrigin, radius);
        }
    }
}
