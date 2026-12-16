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
        [SerializeField] private TMP_Text countCaption;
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
        private const float Overscan = 93.6f;
        private const int SmallHistoryCacheLimit = 12;
        private VNBacklogService observedHistory;
        private readonly List<int> boundSlots = new();
        private readonly List<RowMetrics> metrics = new();
        private VNBacklogItem measurer;
        private uint measuredVersion;
        private float contentHeight;
        private int windowStart = -1;
        private int windowEnd = -1;
        private bool isOpen;

        private readonly struct RowMetrics
        {
            internal readonly float Top;
            internal readonly VNBacklogItem.Layout Layout;

            internal RowMetrics(float top, VNBacklogItem.Layout layout)
            {
                Top = top;
                Layout = layout;
            }
        }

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
            if (observedHistory != null)
            {
                observedHistory.Cleared -= DiscardPresentation;
                observedHistory = null;
            }
            if (readingArea != null) DiscardPresentation();
        }

        public bool TryOpen()
        {
            if (!HasRequiredReferences()) return false;
            if (!isOpen) previousSelection = EventSystem.current?.currentSelectedGameObject;
            if (readingArea == null)
                BindLegacy(sessionState.Backlog.Entries);
            else
            {
                if (observedHistory == null)
                {
                    observedHistory = sessionState.Backlog;
                    observedHistory.Cleared += DiscardPresentation;
                }
                if (scrollRect.viewport.rect.width <= 0f) Canvas.ForceUpdateCanvases();
                UpdateSnapshot(sessionState.Backlog.Count);
            }
            SetVisible(true);
            isOpen = true;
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
            // Keep a single short viewport warm while its entries still belong to the session.
            if (readingArea != null && boundCount > SmallHistoryCacheLimit) ReleaseVisibleRows();
            var selection = previousSelection == null ? null : previousSelection.GetComponent<Selectable>();
            EventSystem.current?.SetSelectedGameObject(selection != null && selection.IsActive() &&
                selection.IsInteractable() ? previousSelection : null);
            previousSelection = null;
            return true;
        }

        private void BindLegacy(IReadOnlyList<VNBacklogEntry> entries)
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

            UpdateCountDisplay(count);
        }

        private void UpdateCountDisplay(int count)
        {
            if (emptyState != null) emptyState.SetActive(count == 0);
            if (emptyStateText != null)
            {
                emptyStateText.gameObject.SetActive(count == 0);
            }

            if (countText == null) return;
            countText.text = $"{count}개";
            if (countCaption == null) return;

            // Both header labels share a top-left anchor. Keep the caption beside the displayed number.
            const float gap = 12f;
            var countRect = countText.rectTransform;
            var captionRect = countCaption.rectTransform;
            var position = captionRect.anchoredPosition;
            position.x = countRect.anchoredPosition.x + countRect.rect.xMax -
                Mathf.Ceil(countText.GetPreferredValues(countText.text).x) - gap - captionRect.rect.xMax;
            captionRect.anchoredPosition = position;
        }

        private void EnsurePool(int required)
        {
            while (itemPool.Count < required)
            {
                var item = Instantiate(itemPrefab, content);
                item.gameObject.SetActive(false);
                if (readingArea != null) item.Release();
                itemPool.Add(item);
                boundSlots.Add(-1);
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

        private void UpdateSnapshot(int count)
        {
            var history = sessionState.Backlog;
            var width = scrollRect.viewport.rect.width;
            var invalidated = measuredVersion != history.ClearVersion ||
                !Mathf.Approximately(measuredWidth, width);
            if (invalidated)
            {
                measuredVersion = history.ClearVersion;
                measuredWidth = width;
                metrics.Clear();
                contentHeight = 0f;
            }

            if (metrics.Count != count)
            {
                // The previous last row changes height when the latest marker moves.
                var firstChanged = Mathf.Max(0, Mathf.Min(metrics.Count, count) - 1);
                var top = firstChanged == metrics.Count ? contentHeight : metrics[firstChanged].Top;
                if (firstChanged < metrics.Count)
                    metrics.RemoveRange(firstChanged, metrics.Count - firstChanged);
                if (count > firstChanged && measurer == null)
                {
                    measurer = Instantiate(itemPrefab, transform);
                    measurer.gameObject.SetActive(false);
                }
                for (var index = firstChanged; index < count; index++)
                {
                    var layout = measurer.Measure(history.Entries[index], index == count - 1, width);
                    metrics.Add(new RowMetrics(top, layout));
                    top += layout.Height;
                }
                contentHeight = top;
                invalidated = true;
            }

            if (invalidated) ReleaseVisibleRows();
            boundCount = count;
            if (!Mathf.Approximately(scrollRect.content.rect.height, contentHeight))
                scrollRect.content.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, contentHeight);
            UpdateCountDisplay(count);

            var capacity = Mathf.CeilToInt((scrollRect.viewport.rect.height + 2 * Overscan) / 93.6f) + 2;
            var needed = Mathf.Min(count, capacity);
            if (needed > itemPool.Count)
            {
                ReleaseVisibleRows();
                EnsurePool(needed);
            }
        }

        private int FindRow(float offset)
        {
            var low = 0;
            var high = boundCount;
            while (low < high)
            {
                var middle = low + (high - low) / 2;
                var row = metrics[middle];
                if (row.Top + row.Layout.Height <= offset) low = middle + 1;
                else high = middle;
            }
            return low;
        }

        private void RefreshVisibleRows()
        {
            if (readingArea == null || boundCount == 0 ||
                measuredVersion != sessionState.Backlog.ClearVersion) return;

            var viewportHeight = scrollRect.viewport.rect.height;
            var top = Mathf.Clamp(scrollRect.content.anchoredPosition.y, 0f,
                Mathf.Max(0f, contentHeight - viewportHeight));
            var first = FindRow(Mathf.Max(0f, top - Overscan));
            var last = Mathf.Min(boundCount, FindRow(top + viewportHeight + Overscan) + 1);
            if (first == windowStart && last == windowEnd) return;
            windowStart = first;
            windowEnd = last;

            for (var slot = 0; slot < itemPool.Count; slot++)
            {
                var index = boundSlots[slot];
                if (index >= 0 && (index < first || index >= last)) ReleaseSlot(slot);
            }
            for (var index = first; index < last; index++)
            {
                var slot = index % itemPool.Count;
                if (boundSlots[slot] == index) continue;
                var row = itemPool[slot];
                var entry = sessionState.Backlog.Entries[index];
                var latest = index == boundCount - 1;
                row.Bind(entry, latest);
                var layout = metrics[index];
                row.Place(entry, latest, layout.Top, measuredWidth, layout.Layout);
                row.gameObject.SetActive(true);
                boundSlots[slot] = index;
            }
        }

        private void ReleaseSlot(int slot)
        {
            var row = itemPool[slot];
            row.gameObject.SetActive(false);
            row.Release();
            boundSlots[slot] = -1;
        }

        private void DiscardPresentation()
        {
            ReleaseVisibleRows();
            metrics.Clear();
            contentHeight = 0f;
            measuredWidth = -1f;
        }

        private void ReleaseVisibleRows()
        {
            for (var slot = 0; slot < boundSlots.Count; slot++)
                if (boundSlots[slot] >= 0) ReleaseSlot(slot);
            windowStart = windowEnd = -1;
        }

        private void Update()
        {
            if (!isOpen || scrollRect == null || scrollRect.viewport == null) return;
            if (readingArea != null && (measuredVersion != sessionState.Backlog.ClearVersion ||
                !Mathf.Approximately(measuredWidth, scrollRect.viewport.rect.width)))
            {
                var cleared = measuredVersion != sessionState.Backlog.ClearVersion;
                var position = cleared ? 0f : scrollRect.verticalNormalizedPosition;
                UpdateSnapshot(cleared ? sessionState.Backlog.Count : boundCount);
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
            if (button.interactable != available) button.interactable = available;
            var alpha = available ? 1f : .47f;
            if (button.TryGetComponent<CanvasGroup>(out var group) && group.alpha != alpha)
                group.alpha = alpha;
        }

        private void RepairFocus(Selectable target)
        {
            if (target != null && EventSystem.current?.currentSelectedGameObject == target.gameObject)
                readingArea?.Select();
        }

        private void UpdateScrollState()
        {
            if (scrollRect == null || scrollRect.content == null || scrollRect.viewport == null) return;
            RefreshVisibleRows();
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
