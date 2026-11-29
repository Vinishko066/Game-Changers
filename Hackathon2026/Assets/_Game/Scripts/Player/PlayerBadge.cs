using UnityEngine;

namespace GameChangers.Player
{
    public sealed class PlayerBadge : MonoBehaviour
    {
        [SerializeField] private GameObject label;
        public void SetVisible(bool visible) => label.SetActive(visible);
    }
}
