using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace ProjectAllTime.VN.Dialogue
{
    public sealed class VNBacklogFocus : MonoBehaviour, ISelectHandler, IDeselectHandler, IPointerEnterHandler, IPointerExitHandler
    {
        [SerializeField] private GameObject outline;
        [SerializeField] private Graphic hoverBorder;
        [SerializeField] private Color restingBorder;

        public void Configure(GameObject insetOutline, Graphic buttonBorder)
        {
            outline = insetOutline;
            hoverBorder = buttonBorder;
            if (hoverBorder != null) restingBorder = hoverBorder.color;
        }

        public void OnSelect(BaseEventData eventData) => SetOutline(true);
        public void OnDeselect(BaseEventData eventData) => SetOutline(false);

        public void OnPointerEnter(PointerEventData eventData)
        {
            if (hoverBorder != null && GetComponent<Selectable>().IsInteractable())
                hoverBorder.color = new Color32(215, 184, 138, 255);
        }

        public void OnPointerExit(PointerEventData eventData) => RestoreBorder();

        private void OnDisable()
        {
            SetOutline(false);
            RestoreBorder();
        }

        private void SetOutline(bool visible)
        {
            if (outline != null) outline.SetActive(visible);
        }

        private void RestoreBorder()
        {
            if (hoverBorder != null) hoverBorder.color = restingBorder;
        }
    }
}
