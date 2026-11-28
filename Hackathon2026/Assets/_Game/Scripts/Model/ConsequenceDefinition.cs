using UnityEngine;

namespace GameChangers.Model
{
    [CreateAssetMenu(menuName = "GameChangers/Consequence")]
    public sealed class ConsequenceDefinition : ScriptableObject
    {
        [SerializeField] private string id;
        [SerializeField] private string displayName;

        public string Id => id;
        public string DisplayName => displayName;

        internal static ConsequenceDefinition CreateForTests(string id)
        {
            var consequence = CreateInstance<ConsequenceDefinition>();
            consequence.id = id;
            consequence.displayName = id;
            return consequence;
        }
    }
}
