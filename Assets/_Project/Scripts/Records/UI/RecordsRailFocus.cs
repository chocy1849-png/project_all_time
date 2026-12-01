using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace ProjectAllTime.VN.Records.UI
{
    /// <summary>Keeps keyboard-focused Records rows visible inside their scroll mask.</summary>
    [DisallowMultipleComponent]
    public sealed class RecordsRailFocus : MonoBehaviour, ISelectHandler
    {
        public void OnSelect(BaseEventData eventData)
        {
            var scroll = GetComponentInParent<ScrollRect>();
            if (scroll == null || !scroll.vertical || scroll.viewport == null || scroll.content == null)
                return;

            var row = (RectTransform)transform;
            var viewport = scroll.viewport;
            var top = viewport.InverseTransformPoint(row.TransformPoint(0, row.rect.yMax, 0)).y;
            var bottom = viewport.InverseTransformPoint(row.TransformPoint(0, row.rect.yMin, 0)).y;
            float offset = top > viewport.rect.yMax
                ? viewport.rect.yMax - top
                : Mathf.Max(0, viewport.rect.yMin - bottom);
            if (Mathf.Approximately(offset, 0)) return;

            scroll.StopMovement();
            var displacement = viewport.TransformVector(0, offset, 0);
            scroll.content.position += displacement;
        }
    }
}
