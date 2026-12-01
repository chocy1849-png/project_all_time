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

        private VNBacklogEntry boundEntry;
        private bool hasBinding;
        private float placedWidth = -1;
        private float placedTop;
        private float placedHeight;
        private bool isLatest;
        private bool isNarration;
        private DialogueLayout dialogueLayout;
        private string measuredDialogue;
        private float measuredBodyWidth;
        private float measuredBodyHeight;

        public void Bind(VNBacklogEntry entry) => Bind(entry, false);

        public void Bind(VNBacklogEntry entry, bool latest)
        {
            if (hasBinding && ReferenceEquals(boundEntry, entry) && isLatest == latest) return;
            hasBinding = true;
            boundEntry = entry;
            placedWidth = -1;
            var narration = entry == null || entry.IsNarration;
            isNarration = narration;
            isLatest = latest;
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
        internal float Place(float top, float width)
        {
            if (latestSurface == null) return 0f;
            if (Mathf.Approximately(width, placedWidth) && Mathf.Approximately(top, placedTop))
                return placedHeight;
            placedWidth = width;
            placedTop = top;
            const float speakerWidth = 158f * 1.2f;
            var bodyWidth = Mathf.Max(1f, width - 237f * 1.2f);
            var speakerHeight = Mathf.Ceil(speakerNameText.GetPreferredValues(speakerNameText.text,
                speakerWidth, float.PositiveInfinity).y);
            var bodyHeight = MeasureDialogue(bodyWidth);
            var gap = isLatest ? 8.4f : 0f;
            var padding = isLatest ? 21.6f : 22.8f;
            var bodyLeading = isLatest ? 0f : 12f;
            var tagSpace = isLatest ? 42.6f : 0f;
            var speakerOffset = isNarration ? 4.8f : 0f;
            var height = Mathf.Max(93.6f, 2f * padding + Mathf.Max(speakerHeight + speakerOffset, bodyHeight + bodyLeading + tagSpace));
            var row = (RectTransform)transform;
            row.anchoredPosition = new Vector2(0, -top - gap);
            row.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, height);
            PlaceText(speakerNameText.rectTransform, 28.8f, padding + speakerOffset, speakerWidth, speakerHeight);
            PlaceText(dialogueText.rectTransform, 247.2f, padding + 2.4f, bodyWidth, bodyHeight);
            if (speakerRule != null)
                PlaceText(speakerRule.rectTransform, 9.6f, padding, 2.4f, speakerHeight + speakerOffset);
            if (isLatest)
                PlaceText((RectTransform)latestTag.transform, 247.2f, padding + bodyHeight + 18f, 180f, 20.4f);
            placedHeight = height + gap;
            return placedHeight;
        }

        private float MeasureDialogue(float width)
        {
            var source = dialogueText.text;
            if (source == measuredDialogue && Mathf.Approximately(width, measuredBodyWidth))
                return measuredBodyHeight;

            var height = dialogueText.GetPreferredValues(source, width, float.PositiveInfinity).y;
            var display = height > dialogueText.fontSize * 1.5f ? WrapKoreanWords(source, width) : source;
            if (display != source)
                height = dialogueText.GetPreferredValues(display, width, float.PositiveInfinity).y;

            dialogueLayout ??= new DialogueLayout();
            dialogueText.textPreprocessor = dialogueLayout;
            dialogueLayout.Display = display;
            dialogueText.SetAllDirty();
            measuredDialogue = source;
            measuredBodyWidth = width;
            measuredBodyHeight = Mathf.Ceil(height);
            return measuredBodyHeight;
        }

        private string WrapKoreanWords(string source, float width)
        {
            // Keep Korean words together at ordinary spaces. TMP still wraps a token
            // wider than the whole column. The stored entry and TMP's source stay intact.
            if (source.IndexOf(' ') < 0 || !HasHangul(source))
                return source;

            char[] display = null;
            var lineStart = 0;
            var separator = -1;
            for (var index = 0; index <= source.Length; index++)
            {
                var newline = index == source.Length || source[index] is '\n' or '\r';
                if (!newline && source[index] != ' ') continue;
                if (separator >= lineStart && index > separator + 1)
                {
                    var candidate = source.Substring(lineStart, index - lineStart);
                    if (dialogueText.GetPreferredValues(candidate, float.PositiveInfinity, float.PositiveInfinity).x > width)
                    {
                        display ??= source.ToCharArray();
                        display[separator] = '\n';
                        lineStart = separator + 1;
                    }
                }
                if (newline) lineStart = index + 1;
                separator = newline ? -1 : index;
            }
            return display == null ? source : new string(display);
        }

        private static bool HasHangul(string source)
        {
            foreach (var character in source)
                if (character is >= '가' and <= '힣') return true;
            return false;
        }

        private sealed class DialogueLayout : ITextPreprocessor
        {
            public string Display { get; set; }
            public string PreprocessText(string text) => Display ?? text;
        }

        private static void PlaceText(RectTransform rect, float left, float top, float width, float height)
        {
            rect.anchoredPosition = new Vector2(left, -top);
            rect.sizeDelta = new Vector2(width, height);
        }
    }
}
