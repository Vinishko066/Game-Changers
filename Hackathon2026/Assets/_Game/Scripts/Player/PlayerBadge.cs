using UnityEngine;

namespace GameChangers.Player
{
    public sealed class PlayerBadge : MonoBehaviour
    {
        [SerializeField] private GameObject label;
        public void Show() => label.SetActive(true);
    }
}
