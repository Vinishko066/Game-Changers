using System;
using UnityEngine;

namespace GameChangers.Player
{
    // What the sleeping teammates mumble when poked. SleepTalk picks a pool by the time and the run state:
    // Now = the team's progress (never which socket is safe), Future = what the choices did to the room.
    [CreateAssetMenu(menuName = "GameChangers/Sleep Talk Table")]
    public sealed class SleepTalkTable : ScriptableObject
    {
        [Serializable]
        public sealed class KeyedLines
        {
            [Tooltip("A consequence id (Future) or a character id.")]
            public string id;
            [TextArea] public string[] lines;

            public KeyedLines() { }
            public KeyedLines(string id, params string[] lines)
            {
                this.id = id;
                this.lines = lines;
            }
        }

        [Header("Now")]
        [Tooltip("No station is set yet.")]
        [TextArea] public string[] nowStart =
        {
            "...three jobs... the socket... the server... the AC... zzz...",
            "...the pink beanbag... one nap and you see tomorrow...",
            "...wake me when the project builds...",
            "...whatever you plug in... we only find out later...",
        };
        [Tooltip("Some stations are set, not all.")]
        [TextArea] public string[] nowProgress =
        {
            "...is it done yet? ...no? ...zzz...",
            "...you changed something... I felt it in my dream...",
            "...you can redo a job... nothing is final until the door...",
            "...peek at the future before you submit... trust me...",
        };
        [Tooltip("Every required station is set.")]
        [TextArea] public string[] nowDone =
        {
            "...all done? ...then go knock on the door...",
            "...submit it... before the deadline eats us...",
            "...the door... the judges... I'm not ready... zzz...",
        };
        [Tooltip("Added in the Now once the run has no naps left.")]
        [TextArea] public string[] nowNoNaps =
        {
            "...no more naps for you... the beanbag is mine now...",
            "...you've seen enough of tomorrow... trust it...",
        };

        [Header("Future")]
        [Tooltip("Lines per active consequence id.")]
        public KeyedLines[] futureByConsequence =
        {
            new KeyedLines("room_on_fire",
                "...why is it so warm... and so orange...",
                "...something smells like a burnt charger...",
                "...this is fine... zzz... this is fine..."),
            new KeyedLines("power_out",
                "...who turned off the sun...",
                "...so dark... perfect... best sleep ever...",
                "...my laptop died before I did..."),
            new KeyedLines("laptops_charged",
                "...100% battery... the sweetest dream...",
                "...all the laptops glow... so cozy..."),
            new KeyedLines("ai_drank_water",
                "...the server is drinking... so thirsty...",
                "...the water cooler is empty... was it the AI?..."),
            new KeyedLines("room_trashed",
                "...pizza... papers... I'm sleeping on a keyboard...",
                "...who broke the chair... it was me, wasn't it..."),
            new KeyedLines("room_cold",
                "...so cold... who stole my blanket...",
                "...I can see my breath... penguin mode..."),
            new KeyedLines("room_hot",
                "...so hot... I'm melting into the beanbag...",
                "...turn it down... my code is sweating..."),
            new KeyedLines("ac_off_window_open",
                "...who opened the window... the wind is in my dreams...",
                "...a breeze... and something with wings..."),
        };
        [Tooltip("For whiteboard lines (ids starting with board_line). {0} = the line on the board.")]
        public string boardQuote = "...\"{0}\"... who wrote that on the board?...";
        [Tooltip("In the Future, when nothing the team chose shows yet.")]
        [TextArea] public string[] futureQuiet =
        {
            "...tomorrow looks just like today... boring... do something...",
            "...nothing changed... did you even work?...",
        };

        [Header("Any time")]
        [Tooltip("One per character, mixed into the other pools.")]
        public KeyedLines[] byCharacter =
        {
            new KeyedLines("hero", "...pink hair... pink beanbag... pink dreams..."),
            new KeyedLines("green_cap", "...my thinking cap is thinking... without me..."),
            new KeyedLines("overalls", "...I can fix it... I just need more tape... zzz..."),
            new KeyedLines("orange_hoodie", "...hood up... deadline down..."),
            new KeyedLines("purple_dress", "...I made the slides... you present them..."),
        };
        [Tooltip("When the same sleeper is poked this many times in a row.")]
        [Min(2)] public int annoyedAfter = 3;
        [TextArea] public string[] annoyed =
        {
            "...five more minutes...",
            "...poke me again and I push straight to main...",
            "...I'm not here... leave a message after the zzz...",
            "...ZZZ! ...go away...",
        };

        public string[] Find(KeyedLines[] table, string id)
        {
            if (table == null || string.IsNullOrEmpty(id))
                return null;
            foreach (var entry in table)
                if (entry != null && entry.id == id)
                    return entry.lines;
            return null;
        }
    }
}
