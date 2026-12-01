using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

namespace ProjectAllTime.VN.Dialogue
{
    /// <summary>Read-only, pooled CanvasGroup view of the session Backlog.</summary>
    [DisallowMultipleComponent]
    public sealed class VNBacklogModal : MonoBehaviour
    {
        [SerializeField] private CanvasGroup modalCanvasGroup;
        [SerializeField] private Button closeButton;
        [SerializeField] private ScrollRect scrollRect;
        [SerializeField] private Transform content;
        [SerializeField] private VNBacklogItem itemPrefab;
        [SerializeField] private TMP_Text emptyStateText;
        [SerializeField] private VNDialogueSessionState sessionState;

        [SerializeField] private TMP_Text countText;
        [SerializeField] private TMP_Text positionText;
        [SerializeField] private Button firstButton;
        [SerializeField] private Button latestButton;
        [SerializeField] private Button returnButton;

        [SerializeField] private Selectable readingArea;
        [SerializeField] private VNBacklogRail rail;
        [SerializeField] private GameObject emptyState;

        private Selectable[] focusOrder;
        private GameObject previousSelection;
        private int boundCount;
        private float measuredWidth = -1;
        private readonly List<VNBacklogItem> itemPool = new();
        private bool isOpen;

        public bool IsOpen => isOpen;
        public int PooledItemCount => itemPool.Count;
        public event System.Action CloseRequested;

        private void Awake()
        {
            if (modalCanvasGroup != null) SetVisible(false);
            focusOrder = new Selectable[] { readingArea, rail, firstButton, latestButton, returnButton, closeButton };
        }

        private void OnEnable()
        {
            if (closeButton != null) closeButton.onClick.AddListener(HandleCloseClicked);
            if (returnButton != null) returnButton.onClick.AddListener(HandleCloseClicked);
            if (firstButton != null) firstButton.onClick.AddListener(ScrollToFirst);
            if (latestButton != null) latestButton.onClick.AddListener(ScrollToLatest);
            if (scrollRect != null) scrollRect.onValueChanged.AddListener(HandleScroll);
        }

        private void OnDisable()
        {
            if (closeButton != null) closeButton.onClick.RemoveListener(HandleCloseClicked);
            if (returnButton != null) returnButton.onClick.RemoveListener(HandleCloseClicked);
            if (firstButton != null) firstButton.onClick.RemoveListener(ScrollToFirst);
            if (latestButton != null) latestButton.onClick.RemoveListener(ScrollToLatest);
            if (scrollRect != null) scrollRect.onValueChanged.RemoveListener(HandleScroll);
        }

        public bool TryOpen()
        {
            if (!HasRequiredReferences()) return false;
            if (!isOpen) previousSelection = EventSystem.current?.currentSelectedGameObject;
            Bind(sessionState.Backlog.Entries);
            SetVisible(true);
            isOpen = true;
            Canvas.ForceUpdateCanvases();
            MeasureRows();
            ScrollToLatest();
            readingArea?.Select();
            return true;
        }

        public bool Close()
        {
            if (!isOpen) return true;
            if (modalCanvasGroup == null) return false;
            SetVisible(false);
            isOpen = false;
            scrollRect?.StopMovement();
            var selection = previousSelection == null ? null : previousSelection.GetComponent<Selectable>();
            EventSystem.current?.SetSelectedGameObject(selection != null && selection.IsActive() &&
                selection.IsInteractable() ? previousSelection : null);
            previousSelection = null;
            return true;
        }

        private void Bind(IReadOnlyList<VNBacklogEntry> entries)
        {
            var count = entries?.Count ?? 0;
            boundCount = count;
            EnsurePool(count);
            for (var index = 0; index < itemPool.Count; index++)
            {
                var active = index < count;
                itemPool[index].gameObject.SetActive(active);
                if (active) itemPool[index].Bind(entries[index], index == count - 1);
            }

            if (countText != null) countText.text = $"{count}개";
            if (emptyState != null) emptyState.SetActive(count == 0);
            if (emptyStateText != null)
            {
                emptyStateText.gameObject.SetActive(count == 0);
            }
        }

        private void EnsurePool(int required)
        {
            while (itemPool.Count < required)
            {
                var item = Instantiate(itemPrefab, content);
                item.gameObject.SetActive(false);
                itemPool.Add(item);
            }
        }

        private void ScrollToLatest()
        {
            if (scrollRect == null) return;
            scrollRect.StopMovement();
            scrollRect.verticalNormalizedPosition = 0f;
            UpdateScrollState();
        }

        private void ScrollToFirst()
        {
            if (scrollRect == null) return;
            scrollRect.StopMovement();
            scrollRect.verticalNormalizedPosition = 1f;
            UpdateScrollState();
        }

        private void HandleScroll(Vector2 position)
        {
            if (isOpen) UpdateScrollState();
        }

        private void MeasureRows()
        {
            if (readingArea == null) return;
            if (scrollRect == null || scrollRect.content == null || scrollRect.viewport == null) return;
            var rect = scrollRect.content;
            measuredWidth = scrollRect.viewport.rect.width;
            var top = 0f;
            for (var index = 0; index < boundCount; index++)
                top += itemPool[index].Place(top, measuredWidth);
            rect.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, top);
        }

        private void Update()
        {
            if (!isOpen || scrollRect == null || scrollRect.viewport == null) return;
            if (readingArea != null && !Mathf.Approximately(measuredWidth, scrollRect.viewport.rect.width))
            {
                var position = scrollRect.verticalNormalizedPosition;
                MeasureRows();
                scrollRect.verticalNormalizedPosition = position;
                UpdateScrollState();
            }

            var keyboard = Keyboard.current;
            var eventSystem = EventSystem.current;
            if (keyboard == null || eventSystem == null || readingArea == null) return;
            var selected = eventSystem.currentSelectedGameObject;
            if (keyboard.tabKey.wasPressedThisFrame)
            {
                MoveFocus(selected, keyboard.shiftKey.isPressed ? -1 : 1);
                return;
            }
            if (selected != readingArea.gameObject && (rail == null || selected != rail.gameObject)) return;
            if (keyboard.homeKey.wasPressedThisFrame) { ScrollToFirst(); return; }
            if (keyboard.endKey.wasPressedThisFrame) { ScrollToLatest(); return; }
            var viewportHeight = scrollRect.viewport.rect.height;
            var delta = keyboard.pageUpKey.wasPressedThisFrame ? viewportHeight :
                keyboard.pageDownKey.wasPressedThisFrame ? -viewportHeight :
                keyboard.upArrowKey.wasPressedThisFrame ? 96f :
                keyboard.downArrowKey.wasPressedThisFrame ? -96f : 0f;
            var extent = scrollRect.content.rect.height - viewportHeight;
            if (delta == 0 || extent <= 0) return;
            scrollRect.StopMovement();
            scrollRect.verticalNormalizedPosition = Mathf.Clamp01(scrollRect.verticalNormalizedPosition + delta / extent);
            UpdateScrollState();
        }

        private void MoveFocus(GameObject selected, int direction)
        {
            var current = System.Array.FindIndex(focusOrder, item => item != null && item.gameObject == selected);
            if (current < 0 && direction < 0) current = 0;
            for (var step = 1; step <= focusOrder.Length; step++)
            {
                var index = (current + step * direction + focusOrder.Length) % focusOrder.Length;
                var next = focusOrder[index];
                if (next == null || !next.IsActive() || !next.IsInteractable()) continue;
                next.Select();
                return;
            }
        }

        private static void SetJumpAvailable(Button button, bool available)
        {
            if (button == null) return;
            button.interactable = available;
            if (button.TryGetComponent<CanvasGroup>(out var group))
                group.alpha = available ? 1f : .47f;
        }

        private void RepairFocus(Selectable target)
        {
            if (target != null && EventSystem.current?.currentSelectedGameObject == target.gameObject)
                readingArea?.Select();
        }

        private void UpdateScrollState()
        {
            if (scrollRect == null || scrollRect.content == null || scrollRect.viewport == null) return;
            var count = boundCount;
            var extent = Mathf.Max(0, scrollRect.content.rect.height - scrollRect.viewport.rect.height);
            var offset = (1f - scrollRect.verticalNormalizedPosition) * extent;
            var atFirst = extent <= 0 || offset <= 2.4f;
            var atLatest = extent <= 0 || extent - offset <= 2.4f;
            if (atFirst) RepairFocus(firstButton);
            if (atLatest) RepairFocus(latestButton);
            SetJumpAvailable(firstButton, count > 0 && !atFirst);
            SetJumpAvailable(latestButton, count > 0 && !atLatest);
            if (rail != null)
            {
                if (extent <= 0) RepairFocus(rail);
                rail.Sync(scrollRect, extent > 0);
            }
            if (positionText != null)
                positionText.text = count == 0 ? "아직 대화 기록 없음" :
                    atLatest ? "최신 대화 표시 중" : atFirst ? "기록의 처음" : "이전 대화 탐색 중";
        }

        private bool HasRequiredReferences()
        {
            if (modalCanvasGroup != null && content != null && itemPrefab != null && sessionState != null) return true;
            Debug.LogError($"{nameof(VNBacklogModal)} requires CanvasGroup, Content, Item Prefab, and session state references.", this);
            return false;
        }

        private void SetVisible(bool visible)
        {
            modalCanvasGroup.alpha = visible ? 1f : 0f;
            modalCanvasGroup.interactable = visible;
            modalCanvasGroup.blocksRaycasts = visible;
        }

        private void HandleCloseClicked() => CloseRequested?.Invoke();
    }
}
