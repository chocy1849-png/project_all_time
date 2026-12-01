using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ProjectAllTime.VN.Records.Gallery.UI
{
    /// <summary>Displays unlocked Gallery content inside the Records Gallery root.</summary>
    [DisallowMultipleComponent]
    public sealed class VNCGGalleryViewer : MonoBehaviour
    {
        [SerializeField] private CanvasGroup viewerCanvasGroup;
        [SerializeField] private Image fullImage;
        [SerializeField] private Button closeButton;
        [SerializeField] private Button topCloseButton;
        [SerializeField] private RectTransform dialog;
        [SerializeField] private TMP_Text titleText;
        [SerializeField] private CanvasGroup underlyingContentGroup;
        [SerializeField] private Button[] underlyingButtons;
        private bool[] priorButtonStates;
        private bool priorContentInteractable;
        private GameObject priorFocus;
        private bool underlyingStateCaptured;
        public bool IsOpen => viewerCanvasGroup != null && viewerCanvasGroup.alpha > 0f;

        private void Awake()
        {
            Close();
            if (fullImage != null) fullImage.preserveAspect = true;
        }

        private void OnEnable()
        {
            closeButton?.onClick.AddListener(HandleCloseClicked);
            topCloseButton?.onClick.AddListener(HandleCloseClicked);
        }

        private void OnDisable()
        {
            closeButton?.onClick.RemoveListener(HandleCloseClicked);
            topCloseButton?.onClick.RemoveListener(HandleCloseClicked);
            Close();
        }

        public bool TryValidateWiring(out string diagnostic)
        {
            if (viewerCanvasGroup == null) return Fail("Viewer CanvasGroup is missing.", out diagnostic);
            if (fullImage == null) return Fail("Viewer full Image is missing.", out diagnostic);
            if (closeButton == null) return Fail("Viewer Close button is missing.", out diagnostic);
            if (titleText == null) return Fail("Viewer title TMP_Text is missing.", out diagnostic);

            diagnostic = null;
            return true;
        }

        public bool TryOpen(Sprite sprite, string displayTitle)
        {
            if (sprite == null || !TryValidateWiring(out _))
            {
                Close();
                return false;
            }

            if (!IsOpen)
            {
                underlyingStateCaptured = true;
                priorFocus = UnityEngine.EventSystems.EventSystem.current == null ? null : UnityEngine.EventSystems.EventSystem.current.currentSelectedGameObject;
                if (underlyingContentGroup != null) { priorContentInteractable = underlyingContentGroup.interactable; underlyingContentGroup.interactable = false; }
                if (underlyingButtons != null)
                {
                    priorButtonStates = new bool[underlyingButtons.Length];
                    for (var i = 0; i < underlyingButtons.Length; i++) if (underlyingButtons[i] != null) { priorButtonStates[i] = underlyingButtons[i].interactable; underlyingButtons[i].interactable = false; }
                }
            }
            fullImage.preserveAspect = true;
            fullImage.sprite = sprite;
            ResizeDialog();
            fullImage.enabled = true;
            titleText.text = displayTitle ?? string.Empty;
            viewerCanvasGroup.alpha = 1f;
            viewerCanvasGroup.interactable = true;
            viewerCanvasGroup.blocksRaycasts = true;
            if (UnityEngine.EventSystems.EventSystem.current != null) UnityEngine.EventSystems.EventSystem.current.SetSelectedGameObject(closeButton.gameObject);
            return true;
        }

        public void Close()
        {
            var wasOpen = IsOpen;
            if (viewerCanvasGroup != null)
            {
                viewerCanvasGroup.alpha = 0f;
                viewerCanvasGroup.interactable = false;
                viewerCanvasGroup.blocksRaycasts = false;
            }

            if (fullImage != null)
            {
                fullImage.sprite = null;
                fullImage.enabled = false;
                fullImage.preserveAspect = true;
            }

            if (titleText != null) titleText.text = string.Empty;
            if (wasOpen && underlyingStateCaptured)
            {
                if (underlyingContentGroup != null) underlyingContentGroup.interactable = priorContentInteractable;
                if (priorButtonStates != null && underlyingButtons != null)
                    for (var i = 0; i < underlyingButtons.Length && i < priorButtonStates.Length; i++)
                        if (underlyingButtons[i] != null) underlyingButtons[i].interactable = priorButtonStates[i];
                if (priorFocus != null && priorFocus.activeInHierarchy && UnityEngine.EventSystems.EventSystem.current != null)
                    UnityEngine.EventSystems.EventSystem.current.SetSelectedGameObject(priorFocus);
                priorFocus = null; priorButtonStates = null; underlyingStateCaptured = false;
            }
        }

        private void OnRectTransformDimensionsChange()
        {
            if (IsOpen) ResizeDialog();
        }

        private void ResizeDialog()
        {
            if (dialog == null || fullImage == null || fullImage.sprite == null) return;
            var stage = (RectTransform)transform;
            const float units = 1.2f;
            var width = Mathf.Min(880 * units, stage.rect.width - 48 * units);
            var imageAspect = fullImage.sprite.rect.width / fullImage.sprite.rect.height;
            var imageHeight = Mathf.Min((width - 44 * units) / imageAspect, 540 * units);
            var height = Mathf.Min(imageHeight + 130 * units, stage.rect.height - 48 * units);
            dialog.sizeDelta = new Vector2(width, height);
        }

        private void HandleCloseClicked() => Close();

        private static bool Fail(string message, out string diagnostic)
        {
            diagnostic = message;
            return false;
        }
    }
}
