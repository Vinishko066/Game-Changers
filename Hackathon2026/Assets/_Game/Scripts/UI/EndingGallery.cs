using System;
using System.Collections.Generic;
using System.Linq;
using GameChangers.Endings;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace GameChangers.UI
{
    // The menu's ending gallery. Found endings show their art and fastest submit time; the rest stay
    // darkened behind a "?" with a riddle. It is rebuilt on every Show, so a new find or a reset shows at once.
    public sealed class EndingGallery : MonoBehaviour
    {
        [SerializeField] private Image artworkTemplate;
        [SerializeField] private Button backButton;
        [Tooltip("Optional. Shows the found counter next to the gallery name.")]
        [SerializeField] private TMP_Text heading;
        [SerializeField] private string headingText = "Endings";
        [Tooltip("Multiplies a hidden ending's art: dark enough that its title cannot be read. The project renders " +
            "in linear space, so small values still look brighter than they read here.")]
        [SerializeField] private Color hiddenTint = new Color(0.024f, 0.02f, 0.036f, 1f);
        [SerializeField] private Color questionColor = new Color(0.82f, 0.74f, 0.95f, 1f);
        [SerializeField] private Color captionColor = new Color(0.05f, 0.04f, 0.08f, 0.78f);

        private readonly List<GameObject> cards = new List<GameObject>();
        private readonly List<GameObject> cells = new List<GameObject>();

        public bool IsOpen => gameObject.activeSelf;
        public event Action BackRequested;
        public IReadOnlyList<GameObject> Cards => cards;

        private void OnEnable() => backButton.onClick.AddListener(RequestBack);
        private void OnDisable() => backButton.onClick.RemoveListener(RequestBack);

        public void Show(IReadOnlyList<EndingDefinition> endings)
        {
            Populate(endings);
            gameObject.SetActive(true);
        }

        public void Hide() => gameObject.SetActive(false);

        private void RequestBack() => BackRequested?.Invoke();

        private void Populate(IReadOnlyList<EndingDefinition> endings)
        {
            foreach (var cell in cells)
                if (cell) Destroy(cell);
            cells.Clear();
            cards.Clear();

            var illustrated = endings.Where(ending => ending && ending.Art).OrderBy(ending => ending.GalleryOrder).ToArray();
            if (heading)
                heading.text = $"{headingText}  <size=55%>{EndingProgress.FoundCount(endings)} / {endings.Count} found</size>";
            if (illustrated.Length == 0)
                return;

            const int maxColumns = 3;
            int columns = Mathf.Min(maxColumns, illustrated.Length);
            int rows = (illustrated.Length + columns - 1) / columns;
            TMP_FontAsset font = heading ? heading.font : TMP_Settings.defaultFontAsset;
            for (int index = 0; index < illustrated.Length; index++)
            {
                int row = index / columns;
                int rowCount = Mathf.Min(columns, illustrated.Length - row * columns);
                float column = index % columns + (columns - rowCount) * 0.5f;
                var ending = illustrated[index];
                bool found = EndingProgress.IsFound(ending);

                // The grid cell; the art inside keeps its aspect, so the caption sits on the picture itself.
                var cell = new GameObject($"Cell {ending.GalleryOrder}", typeof(RectTransform));
                cell.transform.SetParent(artworkTemplate.transform.parent, false);
                var rect = (RectTransform)cell.transform;
                rect.anchorMin = new Vector2(column / columns, 1f - (row + 1f) / rows);
                rect.anchorMax = new Vector2((column + 1f) / columns, 1f - (float)row / rows);
                rect.offsetMin = new Vector2(12f, 12f);
                rect.offsetMax = new Vector2(-12f, -12f);
                cells.Add(cell);

                var picture = Instantiate(artworkTemplate, cell.transform, false);
                picture.name = found ? ending.Title : $"Hidden {ending.GalleryOrder}";
                picture.sprite = ending.Art;
                picture.color = found ? Color.white : hiddenTint;
                picture.preserveAspect = false;
                Stretch(picture.rectTransform, Vector2.zero, Vector2.one);
                var fitter = picture.gameObject.AddComponent<AspectRatioFitter>();
                fitter.aspectMode = AspectRatioFitter.AspectMode.FitInParent;
                fitter.aspectRatio = ending.Art.rect.width / Mathf.Max(1f, ending.Art.rect.height);

                if (!found)
                    Label(picture.transform, "Question", "?", 150f, FontStyles.Bold, questionColor, font,
                        new Vector2(0f, 0.3f), Vector2.one);

                var caption = new GameObject("Caption", typeof(RectTransform), typeof(Image));
                caption.transform.SetParent(picture.transform, false);
                caption.GetComponent<Image>().color = captionColor;
                caption.GetComponent<Image>().raycastTarget = false;
                Stretch((RectTransform)caption.transform, Vector2.zero, new Vector2(1f, 0.28f));
                string text = found ? FoundCaption(ending) : ending.GalleryHint;
                Label(caption.transform, "Text", text, 24f, found ? FontStyles.Normal : FontStyles.Italic,
                    Color.white, font, Vector2.zero, Vector2.one);

                picture.gameObject.SetActive(true);
                cards.Add(picture.gameObject);
            }
        }

        private static string FoundCaption(EndingDefinition ending)
        {
            string time = RunTime.GalleryLine(EndingProgress.BestSeconds(ending));
            return ending.ArtIncludesTitle ? time : $"<b>{ending.Title}</b>\n{time}";
        }

        private static void Label(Transform parent, string name, string text, float size, FontStyles style,
            Color color, TMP_FontAsset font, Vector2 anchorMin, Vector2 anchorMax)
        {
            var label = new GameObject(name, typeof(RectTransform), typeof(TextMeshProUGUI)).GetComponent<TextMeshProUGUI>();
            label.transform.SetParent(parent, false);
            Stretch(label.rectTransform, anchorMin, anchorMax);
            label.rectTransform.offsetMin = new Vector2(10f, 4f);
            label.rectTransform.offsetMax = new Vector2(-10f, -4f);
            if (font)
                label.font = font;
            label.text = text;
            label.fontSize = size;
            label.enableAutoSizing = true;
            label.fontSizeMin = size * 0.5f;
            label.fontSizeMax = size;
            label.fontStyle = style;
            label.color = color;
            label.alignment = TextAlignmentOptions.Center;
            label.raycastTarget = false;
        }

        private static void Stretch(RectTransform rect, Vector2 anchorMin, Vector2 anchorMax)
        {
            rect.anchorMin = anchorMin;
            rect.anchorMax = anchorMax;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
        }
    }
}
