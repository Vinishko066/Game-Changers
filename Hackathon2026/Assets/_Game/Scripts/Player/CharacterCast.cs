using System.Collections.Generic;
using GameChangers.Input;
using UnityEngine;

namespace GameChangers.Player
{
    // Dresses the players in their picked characters and puts everyone else to sleep in the room.
    public sealed class CharacterCast : MonoBehaviour
    {
        [SerializeField] private CharacterRoster roster;
        [SerializeField] private LocalPlayers players;
        [Tooltip("Filled in order. Beanbags first; the desk seat takes the fourth sleeper in single player.")]
        [SerializeField] private SleepingCharacter[] beds;

        public CharacterRoster Roster => roster;
        public CharacterDefinition First { get; private set; }
        public CharacterDefinition Second { get; private set; }
        public IReadOnlyList<SleepingCharacter> Beds => beds;

        private void Awake()
        {
            string missing = !roster ? nameof(roster) : !players ? nameof(players) : beds == null ? nameof(beds) : null;
            if (missing == null)
                foreach (var bed in beds)
                    if (!bed) missing = nameof(beds);
            if (missing != null)
            {
                Debug.LogError($"{name}: {missing} is not assigned", this);
                enabled = false;
                return;
            }

            foreach (var character in roster.Characters)
            {
                string error = "missing";
                if (!character || !character.IsValid(out error))
                    Debug.LogError($"{name}: roster entry {(character ? character.name : "null")} is invalid: {error}", this);
            }
        }

        // The room looks right behind the intro too, before anyone picks.
        private void Start() => ApplySelection();

        public void ApplySelection()
        {
            if (!isActiveAndEnabled)
                return;
            var (first, second, sleepers) = CastPlanner.Plan(roster.Characters, roster.Find(PartySelection.FirstId),
                roster.Find(PartySelection.SecondId), players.Second, beds.Length);
            First = first;
            Second = second;
            Dress(players.First, first);
            Dress(players.Second, second);
            for (int index = 0; index < beds.Length; index++)
                beds[index].Show(index < sleepers.Count ? sleepers[index] : null);
        }

        private static void Dress(InputReader player, CharacterDefinition character)
        {
            if (!player || !character)
                return;
            var visual = player.GetComponentInChildren<PlayerWalkVisual>(true);
            if (visual)
                visual.Apply(character);
        }
    }
}
