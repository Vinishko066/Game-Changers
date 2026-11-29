using System;
using System.Collections.Generic;
using System.Linq;
using GameChangers.Endings;
using UnityEngine;
using UnityEngine.UI;

namespace GameChangers.UI
{
    public sealed class EndingGallery : MonoBehaviour
    {
        [SerializeField] private Image artworkTemplate;
        [SerializeField] private Button backButton;

        private bool populated;

        public bool IsOpen => gameObject.activeSelf;
        public event Action BackRequested;

        private void OnEnable() => backButton.onClick.AddListener(RequestBack);
        private void OnDisable() => backButton.onClick.RemoveListener(RequestBack);

        public void Show(IReadOnlyList<EndingDefinition> endings)
        {
            if (!populated)
            {
                Populate(endings);
                populated = true;
            }

            gameObject.SetActive(true);
        }

        public void Hide() => gameObject.SetActive(false);

        private void RequestBack() => BackRequested?.Invoke();

        private void Populate(IReadOnlyList<EndingDefinition> endings)
        {
            var illustrated = endings.Where(ending => ending.Art).OrderBy(ending => ending.GalleryOrder).ToArray();
            if (illustrated.Length == 0)
                return;

            const int maxColumns = 3;
            int columns = Mathf.Min(maxColumns, illustrated.Length);
            int rows = (illustrated.Length + columns - 1) / columns;
            for (int index = 0; index < illustrated.Length; index++)
            {
                int row = index / columns;
                int rowCount = Mathf.Min(columns, illustrated.Length - row * columns);
                float column = index % columns + (columns - rowCount) * 0.5f;

                var picture = Instantiate(artworkTemplate, artworkTemplate.transform.parent, false);
                picture.name = illustrated[index].Title;
                picture.sprite = illustrated[index].Art;
                var rect = picture.rectTransform;
                rect.anchorMin = new Vector2(column / columns, 1f - (row + 1f) / rows);
                rect.anchorMax = new Vector2((column + 1f) / columns, 1f - (float)row / rows);
                rect.offsetMin = new Vector2(12f, 12f);
                rect.offsetMax = new Vector2(-12f, -12f);
                picture.gameObject.SetActive(true);
            }
        }
    }
}
