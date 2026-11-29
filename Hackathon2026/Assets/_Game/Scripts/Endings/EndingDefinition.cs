using System;
using System.Collections.Generic;
using GameChangers.Model;
using UnityEngine;

namespace GameChangers.Endings
{
    [CreateAssetMenu(menuName = "GameChangers/Ending")]
    public sealed class EndingDefinition : ScriptableObject
    {
        [SerializeField] private string id;
        [SerializeField] private string title;
        [SerializeField, TextArea(3, 8)] private string body;
        [SerializeField] private Sprite art;
        [SerializeField] private bool artIncludesTitle;
        [SerializeField] private int galleryOrder;
        [Tooltip("Riddle on the darkened gallery card before the ending is found.")]
        [SerializeField, TextArea] private string galleryHint;
        [SerializeField] private EndingTone tone;
        [SerializeField] private ConsequenceDefinition[] requiresAll = Array.Empty<ConsequenceDefinition>();
        [SerializeField] private ConsequenceDefinition[] forbids = Array.Empty<ConsequenceDefinition>();

        public string Id => id;
        public string Title => title;
        public string Body => body;
        public Sprite Art => art;
        public bool ArtIncludesTitle => artIncludesTitle;
        public int GalleryOrder => galleryOrder;
        public string GalleryHint => galleryHint;
        public EndingTone Tone => tone;
        public IReadOnlyList<ConsequenceDefinition> RequiresAll => requiresAll ?? Array.Empty<ConsequenceDefinition>();
        public IReadOnlyList<ConsequenceDefinition> Forbids => forbids ?? Array.Empty<ConsequenceDefinition>();

        public bool IsValid(out string error)
        {
            if (string.IsNullOrWhiteSpace(id))
                error = "id is empty";
            else if (string.IsNullOrWhiteSpace(title))
                error = "title is empty";
            else if (requiresAll != null && Array.Exists(requiresAll, consequence => !consequence))
                error = "requiresAll contains an unassigned consequence";
            else if (forbids != null && Array.Exists(forbids, consequence => !consequence))
                error = "forbids contains an unassigned consequence";
            else
                error = null;

            return error == null;
        }

        internal static EndingDefinition CreateForTests(string id, ConsequenceDefinition[] requiresAll,
            ConsequenceDefinition[] forbids)
        {
            var ending = CreateInstance<EndingDefinition>();
            ending.id = id;
            ending.title = id;
            ending.requiresAll = requiresAll;
            ending.forbids = forbids;
            return ending;
        }
    }
}
