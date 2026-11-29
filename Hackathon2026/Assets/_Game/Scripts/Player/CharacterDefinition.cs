using UnityEngine;

namespace GameChangers.Player
{
    // One selectable student: the walk frames for the player and the poses for a sleeping teammate.
    [CreateAssetMenu(menuName = "GameChangers/Character")]
    public sealed class CharacterDefinition : ScriptableObject
    {
        [SerializeField] private string id;
        [SerializeField] private string displayName;
        [Tooltip("Front-facing pose: the select portrait and the teammate sleeping on a beanbag.")]
        [SerializeField] private Sprite idle;
        [SerializeField] private Sprite sideFirst;
        [SerializeField] private Sprite sideSecond;
        [SerializeField] private bool sideFramesFaceRight = true;
        [SerializeField] private Sprite downFirst;
        [SerializeField] private Sprite downSecond;
        [SerializeField] private Sprite upFirst;
        [SerializeField] private Sprite upSecond;

        public string Id => id;
        public string DisplayName => displayName;
        public Sprite Idle => idle;
        public Sprite SideFirst => sideFirst;
        public Sprite SideSecond => sideSecond;
        public bool SideFramesFaceRight => sideFramesFaceRight;
        public Sprite DownFirst => downFirst;
        public Sprite DownSecond => downSecond;
        public Sprite UpFirst => upFirst;
        public Sprite UpSecond => upSecond;

        public bool IsValid(out string error)
        {
            error = string.IsNullOrWhiteSpace(id) ? "id is empty" :
                string.IsNullOrWhiteSpace(displayName) ? "display name is empty" :
                !idle ? "idle is not assigned" :
                !sideFirst || !sideSecond ? "side frames are not assigned" :
                !downFirst || !downSecond ? "down frames are not assigned" :
                !upFirst || !upSecond ? "up frames are not assigned" : null;
            return error == null;
        }
    }
}
