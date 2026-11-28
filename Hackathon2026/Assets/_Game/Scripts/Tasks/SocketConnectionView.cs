using GameChangers.Core;
using GameChangers.Model;
using UnityEngine;

namespace GameChangers.Tasks
{
    [RequireComponent(typeof(SpriteRenderer))]
    public sealed class SocketConnectionView : MonoBehaviour
    {
        [SerializeField] private TaskDefinition task;
        [SerializeField] private Sprite[] pluggedSocketSprites;
        [SerializeField] private SpriteRenderer loosePlug;
        [SerializeField] private ConsequenceDefinition disconnectedWhen;

        private SpriteRenderer panel;
        private Sprite emptySprite;
        private Vector3 emptyPosition;

        private void Awake()
        {
            panel = GetComponent<SpriteRenderer>();
            emptySprite = panel.sprite;
            emptyPosition = transform.localPosition;
            if (!task || !emptySprite || !loosePlug || pluggedSocketSprites == null ||
                pluggedSocketSprites.Length != task.OptionCount ||
                System.Array.Exists(pluggedSocketSprites, sprite => !sprite))
            {
                Debug.LogError($"{name}: socket needs a task, an empty panel, a loose plug and one sprite per option", this);
                enabled = false;
            }
        }

        private void OnEnable()
        {
            GameEvents.ChoiceChanged += OnChoiceChanged;
            Refresh();
        }

        private void OnDisable() => GameEvents.ChoiceChanged -= OnChoiceChanged;

        private void Start() => Refresh();

        private void OnChoiceChanged(TaskDefinition changedTask, int option)
        {
            if (changedTask == task)
                Refresh();
        }

        private void Refresh()
        {
            if (!GameContext.IsReady)
                return;

            bool connected = GameContext.Run.TryGetChoice(task, out int option) &&
                (!disconnectedWhen || !GameContext.Run.HasConsequence(disconnectedWhen));
            var sprite = connected ? pluggedSocketSprites[option] : emptySprite;
            // The empty and connected illustrations share their lower-left corner.
            var pivotOffset = sprite.pivot / sprite.pixelsPerUnit - emptySprite.pivot / emptySprite.pixelsPerUnit;
            panel.sprite = sprite;
            transform.localPosition = emptyPosition + transform.localRotation *
                Vector3.Scale(pivotOffset, transform.localScale);
            loosePlug.enabled = !connected;
        }
    }
}
