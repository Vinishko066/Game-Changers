using GameChangers.Input;
using UnityEngine;

namespace GameChangers.Interaction
{
    public readonly struct InteractionContext
    {
        public InputReader Input { get; }
        public Transform Actor { get; }

        public InteractionContext(InputReader input, Transform actor)
        {
            Input = input;
            Actor = actor;
        }
    }
}
