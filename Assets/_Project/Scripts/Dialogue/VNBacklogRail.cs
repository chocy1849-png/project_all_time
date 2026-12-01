using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace ProjectAllTime.VN.Dialogue
{
    [DisallowMultipleComponent]
    public sealed class VNBacklogRail : VNBacklogReadingArea, IBeginDragHandler, IDragHandler, IScrollHandler, IInitializePotentialDragHandler
    {
        [SerializeField] private RectTransform thumb;
        [SerializeField] private Image thumbFace;
        private static readonly Color ThumbColor = new Color32(131, 183, 173, 255);
        private static readonly Color HoverColor = new Color32(169, 207, 196, 255);
        private ScrollRect scroll;
        private float grabOffset;

        internal void Sync(ScrollRect owner, bool visible)
        {
            scroll = owner;
            gameObject.SetActive(visible);
            if (!visible) return;
            var height = ((RectTransform)transform).rect.height;
            var size = Mathf.Min(height, Mathf.Max(57.6f, height * owner.viewport.rect.height / owner.content.rect.height));
            thumb.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, size);
            thumb.anchoredPosition = new Vector2(0f, -(height - size) * (1f - owner.verticalNormalizedPosition));
        }

        public override void OnPointerEnter(PointerEventData eventData)
        {
            base.OnPointerEnter(eventData);
            if (thumbFace != null) thumbFace.color = HoverColor;
        }

        public override void OnPointerExit(PointerEventData eventData)
        {
            base.OnPointerExit(eventData);
            if (thumbFace != null) thumbFace.color = ThumbColor;
        }

        protected override void OnDisable()
        {
            base.OnDisable();
            if (thumbFace != null) thumbFace.color = ThumbColor;
        }

        public override void OnPointerDown(PointerEventData eventData)
        {
            base.OnPointerDown(eventData);
            if (eventData.button != PointerEventData.InputButton.Left || scroll == null) return;
            if (!TryGetDepth(eventData, out var depth)) return;
            var top = -thumb.anchoredPosition.y;
            var height = thumb.rect.height;
            grabOffset = depth >= top && depth <= top + height ? depth - top : height * .5f;
            MoveThumb(depth);
        }

        public void OnInitializePotentialDrag(PointerEventData eventData) => eventData.useDragThreshold = false;

        public void OnBeginDrag(PointerEventData eventData) { }

        public void OnDrag(PointerEventData eventData)
        {
            if (eventData.button == PointerEventData.InputButton.Left && scroll != null &&
                TryGetDepth(eventData, out var depth)) MoveThumb(depth);
        }

        public void OnScroll(PointerEventData eventData) => scroll?.OnScroll(eventData);

        private bool TryGetDepth(PointerEventData data, out float depth)
        {
            var rect = (RectTransform)transform;
            var found = RectTransformUtility.ScreenPointToLocalPointInRectangle(
                rect, data.position, data.pressEventCamera, out var point);
            depth = rect.rect.yMax - point.y;
            return found;
        }

        private void MoveThumb(float depth)
        {
            var travel = ((RectTransform)transform).rect.height - thumb.rect.height;
            if (travel <= 0) return;
            scroll.StopMovement();
            scroll.verticalNormalizedPosition = 1f - Mathf.Clamp01((depth - grabOffset) / travel);
            Sync(scroll, true);
        }
    }
}
