using UnityEngine;
using UnityEngine.UI;

namespace ProjectAllTime.VN.Records.UI
{
    /// <summary>Fits two Records grid rows in the viewport and scrolls subsequent rows.</summary>
    public sealed class RecordsGridLayout : GridLayoutGroup
    {
        [SerializeField] private RectTransform viewport;

        public void Configure(RectTransform scrollViewport, int columns, float gap, int bottom)
        {
            viewport = scrollViewport;
            constraint = Constraint.FixedColumnCount;
            constraintCount = columns;
            spacing = new Vector2(gap, gap);
            padding = new RectOffset(0, 0, 0, bottom);
            childAlignment = TextAnchor.UpperLeft;
        }

        public override void CalculateLayoutInputHorizontal()
        {
            var bounds = viewport == null ? rectTransform.rect : viewport.rect;
            var width = (bounds.width - padding.horizontal - spacing.x * (constraintCount - 1)) / constraintCount;
            var height = (bounds.height - padding.vertical - spacing.y) / 2;
            m_CellSize = new Vector2(Mathf.Max(1, width), Mathf.Max(1, height));
            base.CalculateLayoutInputHorizontal();
        }
    }
}
