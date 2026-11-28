using GameChangers.TimeTravel;
using UnityEngine;

namespace GameChangers.Interaction
{
    public abstract class Interactable : MonoBehaviour
    {
        [SerializeField] private string promptText;
        [SerializeField] private TimeLayerMask availableIn = TimeLayerMask.Now;

        public virtual string PromptText => promptText;
        public TimeLayerMask AvailableIn => availableIn;

        protected virtual void Awake()
        {
            foreach (var collider in GetComponents<Collider2D>())
            {
                if (collider.isTrigger)
                    return;
            }

            Debug.LogError($"{name}: a trigger Collider2D is required", this);
            enabled = false;
        }

        public virtual bool CanInteract(TimeLayer layer) => availableIn.Contains(layer);

        public abstract void Interact(InteractionContext context);
    }
}
