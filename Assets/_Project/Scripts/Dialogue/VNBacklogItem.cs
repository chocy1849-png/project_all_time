using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ProjectAllTime.VN.Dialogue
{
    /// <summary>Reusable visual binding for one session Backlog entry.</summary>
    public sealed class VNBacklogItem : MonoBehaviour
    {
        [SerializeField] private TMP_Text speakerNameText;
        [SerializeField] private TMP_Text dialogueText;
        [SerializeField] private GameObject speakerContainer;

        [SerializeField] private GameObject latestSurface;
        [SerializeField] private GameObject latestTag;
        [SerializeField] private Image speakerRule;
        [SerializeField] private GameObject divider;

        private DialogueLayout dialogueLayout;

        internal readonly struct Layout
        {
            internal readonly float SpeakerHeight;
            internal readonly float BodyHeight;
            internal readonly float Height;
            internal readonly int[] Breaks;

            internal Layout(float speakerHeight, float bodyHeight, float height, int[] breaks)
            {
                SpeakerHeight = speakerHeight;
                BodyHeight = bodyHeight;
                Height = height;
                Breaks = breaks;
            }
        }

        public void Bind(VNBacklogEntry entry) => Bind(entry, false);

        public void Bind(VNBacklogEntry entry, bool latest)
        {
            var narration = entry == null || entry.IsNarration;
            ClearPreparedText();
            if (speakerNameText != null) speakerNameText.text = narration ? "내레이션" : entry.SpeakerName;
            if (dialogueText != null) dialogueText.text = entry?.Text ?? string.Empty;
            if (speakerContainer != null) speakerContainer.SetActive(true);
            if (latestSurface != null) latestSurface.SetActive(latest);
            if (latestTag != null) latestTag.SetActive(latest);
            if (divider != null) divider.SetActive(!latest);
            if (speakerRule != null)
            {
                speakerRule.gameObject.SetActive(!latest);
                speakerRule.color = narration ? new Color32(84, 101, 97, 255) : new Color32(140, 136, 115, 255);
            }
            if (speakerNameText != null && latestSurface != null)
            {
                speakerNameText.fontSize = narration ? 18f : 24f;
                speakerNameText.color = narration ? new Color32(163, 178, 173, 255) : new Color32(215, 184, 138, 255);
            }
            if (dialogueText != null && latestSurface != null)
                dialogueText.color = latest ? new Color32(240, 239, 234, 255) :
                    narration ? new Color32(196, 207, 202, 255) : new Color32(237, 234, 227, 255);
        }
        internal void Release()
        {
            if (speakerNameText != null) speakerNameText.text = string.Empty;
            if (dialogueText != null) dialogueText.text = string.Empty;
            ClearPreparedText();
        }

        internal Layout Measure(VNBacklogEntry entry, bool latest, float width)
        {
            var source = entry.Text;
            var bodyWidth = BodyWidth(width);
            const float unbounded = float.PositiveInfinity;
            var oldSpeakerSize = speakerNameText.fontSize;
            speakerNameText.fontSize = entry.IsNarration ? 18f : 24f;
            var speakerHeight = Mathf.Ceil(speakerNameText.GetPreferredValues(
                entry.IsNarration ? "내레이션" : entry.SpeakerName, 189.6f, unbounded).y);
            speakerNameText.fontSize = oldSpeakerSize;
            var bodyHeight = dialogueText.GetPreferredValues(source, bodyWidth, unbounded).y;
            int[] breaks = null;
            if (bodyHeight > dialogueText.fontSize * 1.5f && HasHangul(source))
            {
                breaks = FindWordBreaks(source, bodyWidth);
                if (breaks != null)
                    bodyHeight = dialogueText.GetPreferredValues(Prepare(source, breaks), bodyWidth, unbounded).y;
            }

            bodyHeight = Mathf.Ceil(bodyHeight);
            var padding = latest ? 21.6f : 22.8f;
            var speakerOffset = entry.IsNarration ? 4.8f : 0f;
            var height = Mathf.Max(93.6f, 2f * padding +
                Mathf.Max(speakerHeight + speakerOffset, bodyHeight + (latest ? 42.6f : 12f)));
            return new Layout(speakerHeight, bodyHeight, height + (latest ? 8.4f : 0f), breaks);
        }

        internal void Place(VNBacklogEntry entry, bool latest, float top, float width, Layout layout)
        {
            var gap = latest ? 8.4f : 0f;
            var padding = latest ? 21.6f : 22.8f;
            var speakerOffset = entry.IsNarration ? 4.8f : 0f;
            if (layout.Breaks != null)
            {
                dialogueLayout ??= new DialogueLayout();
                dialogueLayout.Source = entry.Text;
                dialogueLayout.Display = Prepare(entry.Text, layout.Breaks);
                dialogueText.textPreprocessor = dialogueLayout;
            }

            var row = (RectTransform)transform;
            row.anchoredPosition = new Vector2(0, -top - gap);
            row.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, layout.Height - gap);
            PlaceText(speakerNameText.rectTransform, 28.8f, padding + speakerOffset, 189.6f, layout.SpeakerHeight);
            PlaceText(dialogueText.rectTransform, 247.2f, padding + 2.4f, BodyWidth(width), layout.BodyHeight);
            if (speakerRule != null)
                PlaceText(speakerRule.rectTransform, 9.6f, padding, 2.4f, layout.SpeakerHeight + speakerOffset);
            if (latest)
                PlaceText((RectTransform)latestTag.transform, 247.2f, padding + layout.BodyHeight + 18f, 180f, 20.4f);
            dialogueText.SetVerticesDirty();
        }

        private void ClearPreparedText()
        {
            if (dialogueLayout == null) return;
            dialogueLayout.Source = null;
            dialogueLayout.Display = null;
            dialogueText.textPreprocessor = null;
            dialogueText.SetVerticesDirty();
        }

        private static float BodyWidth(float width) => Mathf.Max(1f, width - 284.4f);

        private int[] FindWordBreaks(string source, float width)
        {
            List<int> breaks = null;
            var lineStart = 0;
            while (lineStart < source.Length)
            {
                var paragraphEnd = source.IndexOfAny(ParagraphBreaks, lineStart);
                if (paragraphEnd < 0) paragraphEnd = source.Length;

                // Most authored paragraphs already fit and need no individual word probes.
                if (paragraphEnd > lineStart && PreferredWidth(source, lineStart, paragraphEnd) > width)
                {
                    var separator = -1;
                    for (var index = lineStart; index <= paragraphEnd; index++)
                    {
                        if (index != paragraphEnd && source[index] != ' ') continue;
                        if (separator >= lineStart && index > separator + 1 &&
                            PreferredWidth(source, lineStart, index) > width)
                        {
                            (breaks ??= new List<int>()).Add(separator);
                            lineStart = separator + 1;
                        }
                        separator = index;
                    }
                }
                lineStart = paragraphEnd + 1;
            }
            return breaks?.ToArray();
        }

        private static readonly char[] ParagraphBreaks = { '\n', '\r' };

        private float PreferredWidth(string source, int start, int end) =>
            dialogueText.GetPreferredValues(start == 0 && end == source.Length ? source : source.Substring(start, end - start),
                float.PositiveInfinity, float.PositiveInfinity).x;

        private static string Prepare(string source, int[] breaks)
        {
            var display = source.ToCharArray();
            foreach (var index in breaks) display[index] = '\n';
            return new string(display);
        }

        private static bool HasHangul(string source)
        {
            foreach (var character in source)
                if (character is >= '가' and <= '힣') return true;
            return false;
        }

        private sealed class DialogueLayout : ITextPreprocessor
        {
            public string Source { get; set; }
            public string Display { get; set; }
            public string PreprocessText(string text) => ReferenceEquals(Source, text) ? Display : text;
        }

        private static void PlaceText(RectTransform rect, float left, float top, float width, float height)
        {
            rect.anchoredPosition = new Vector2(left, -top);
            rect.sizeDelta = new Vector2(width, height);
        }
    }
}
