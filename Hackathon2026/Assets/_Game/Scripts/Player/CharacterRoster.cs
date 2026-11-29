using System.Collections.Generic;
using UnityEngine;

namespace GameChangers.Player
{
    // Everyone who can be picked, in select-screen order. Unpicked students sleep in the room.
    [CreateAssetMenu(menuName = "GameChangers/Character Roster")]
    public sealed class CharacterRoster : ScriptableObject
    {
        [SerializeField] private CharacterDefinition[] characters;

        public IReadOnlyList<CharacterDefinition> Characters => characters ?? System.Array.Empty<CharacterDefinition>();
        public int Count => Characters.Count;

        public CharacterDefinition Find(string id)
        {
            if (string.IsNullOrEmpty(id))
                return null;
            foreach (var character in Characters)
                if (character && character.Id == id)
                    return character;
            return null;
        }

        public int IndexOf(CharacterDefinition character)
        {
            for (int index = 0; index < Count; index++)
                if (Characters[index] == character)
                    return index;
            return -1;
        }
    }
}
