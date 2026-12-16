using System.Linq;
using System.Reflection;
using NUnit.Framework;
using ProjectAllTime.VN.Records.UI;
using ProjectAllTime.VN.Records.Gallery.UI;
using ProjectAllTime.VN.Records.Timeline.UI;
using ProjectAllTime.VN.Records.Archive.UI;
using ProjectAllTime.VN.Records.Archive;
using ProjectAllTime.VN.Records.Achievements.UI;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace ProjectAllTime.Tests.Editor
{
    public sealed class M1305RecordsRedesignTests
    {
        private const string ScenePath = "Assets/_Project/Scenes/VN_Main.unity";
        private Scene scene;
        private bool opened;
        private T Find<T>() where T : Component => scene.GetRootGameObjects().SelectMany(x => x.GetComponentsInChildren<T>(true)).Single();
        private static object Field(object value, string name) => value.GetType().GetField(name, BindingFlags.NonPublic | BindingFlags.Instance).GetValue(value);
        [SetUp] public void SetUp()
        {
            scene = SceneManager.GetSceneByPath(ScenePath);
            if (!scene.isLoaded) { scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Additive); opened = true; }
        }
        [TearDown] public void TearDown() { if (opened) EditorSceneManager.CloseScene(scene, true); }
        [Test] public void ProductionRecordsShellAndFourViews_AreWired()
        {
            Assert.That(Find<VNRecordsModal>().TryValidateWiring(out var shell), Is.True, shell);
            Assert.That(Find<VNTimelineView>().TryValidateWiring(out var timeline), Is.True, timeline);
            Assert.That(Find<VNCGGalleryView>().TryValidateWiring(out var gallery), Is.True, gallery);
            Assert.That(Find<VNArchiveView>().TryValidateWiring(out var archive), Is.True, archive);
            Assert.That(Find<VNAchievementsView>().TryValidateWiring(out var achievements), Is.True, achievements);
        }
        [Test] public void GalleryFilters_AreThreeDistinctButtons()
        {
            var view = Find<VNCGGalleryView>();
            var buttons = new[] { Field(view,"allFilterButton"), Field(view,"unlockedFilterButton"), Field(view,"lockedFilterButton") };
            Assert.That(buttons.All(x => x is Button), Is.True);
            Assert.That(buttons.Distinct().Count(), Is.EqualTo(3));
            var viewer = Find<VNCGGalleryViewer>();
            Assert.That(Field(viewer,"underlyingContentGroup"), Is.Not.Null);
            Assert.That(((Button[])Field(viewer,"underlyingButtons")).Length, Is.EqualTo(8));
        }
        [Test] public void ArchiveBodyScroll_OwnsTheProjectedBodyAndViewport()
        {
            var detail = Find<VNArchiveDetailView>();
            var rect = (RectTransform)Field(detail,"bodyScrollRect");
            Assert.That(rect, Is.Not.Null);
            var scroll = rect.GetComponent<ScrollRect>();
            Assert.That(scroll, Is.Not.Null);
            Assert.That(scroll.content, Is.Not.Null);
            Assert.That(scroll.viewport.GetComponent<RectMask2D>(), Is.Not.Null);
            Assert.That(((Component)Field(detail,"bodyText")).transform.IsChildOf(scroll.content), Is.True);
        }
        [Test] public void TimelineDetailAndAchievementProgress_UseProductionReferences()
        {
            var timeline=Find<VNTimelineView>();
            Assert.That(Field(timeline,"selectedEntryTitleText"), Is.Not.Null);
            Assert.That(Field(timeline,"selectedReplayButton"), Is.Not.Null);
            Assert.That(Field(Find<VNAchievementsView>(),"progressText"), Is.Not.Null);
        }
        [Test] public void ArchiveDetail_LockedProjectionClearsPreviouslyDisplayedContent()
        {
            var detail = Object.Instantiate(Find<VNArchiveDetailView>());
            try
            {
                var ctor = typeof(VNArchiveEntryProjection).GetConstructors(BindingFlags.Instance | BindingFlags.NonPublic).Single();
                var unlocked = (VNArchiveEntryProjection)ctor.Invoke(new object[] { "test", "people", "제목", "요약", "긴 문서 본문", null, 0, true });
                var locked = (VNArchiveEntryProjection)ctor.Invoke(new object[] { "hidden", "people", null, null, null, null, 1, false });
                Assert.That(detail.Bind(unlocked, out var diagnostic), Is.True, diagnostic);
                Assert.That(((TMPro.TMP_Text)Field(detail, "bodyText")).text, Is.EqualTo("긴 문서 본문"));
                Assert.That(detail.Bind(locked, out diagnostic), Is.True, diagnostic);
                Assert.That(((TMPro.TMP_Text)Field(detail, "titleText")).text, Is.Empty);
                Assert.That(((TMPro.TMP_Text)Field(detail, "summaryText")).text, Is.Empty);
                Assert.That(((TMPro.TMP_Text)Field(detail, "bodyText")).text, Is.Empty);
                Assert.That(((Image)Field(detail, "optionalImage")).sprite, Is.Null);
            }
            finally { Object.DestroyImmediate(detail.gameObject); }
        }
        [Test] public void TimelineFailure_ClearsSelectedDetailAndDisablesReplay()
        {
            var view = Object.Instantiate(Find<VNTimelineView>());
            try
            {
                var title = (TMPro.TMP_Text)Field(view, "selectedEntryTitleText");
                var action = (Button)Field(view, "selectedReplayButton");
                title.text = "이전 장면";
                action.interactable = true;
                view.GetType().GetMethod("FailAndClear", BindingFlags.Instance | BindingFlags.NonPublic).Invoke(view, new object[] { "test" });
                Assert.That(title.text, Is.EqualTo("선택된 장면 없음"));
                Assert.That(action.interactable, Is.False);
            }
            finally { Object.DestroyImmediate(view.gameObject); }
        }
        [Test] public void ProductionTimelineMarkers_TerminateAtVisibleSequenceEnds()
        {
            var view = Find<VNTimelineView>();
            var template = (VNTimelineEntryItem)Field(view, "entryItemPrefab");
            var item = Object.Instantiate(template);
            try
            {
                var above = (GameObject)Field(item, "connectorAbove");
                var below = (GameObject)Field(item, "connectorBelow");
                Assert.That(Field(item, "selectionOnly"), Is.EqualTo(true));
                item.SetSequencePosition(0, 1);
                Assert.That(above.activeSelf || below.activeSelf, Is.False);
                item.SetSequencePosition(1, 3);
                Assert.That(above.activeSelf && below.activeSelf, Is.True);
                item.SetSequencePosition(2, 3);
                Assert.That(above.activeSelf && !below.activeSelf, Is.True);
            }
            finally { Object.DestroyImmediate(item.gameObject); }
        }
        [Test] public void AchievementProgress_UsesClampedProjectedFraction()
        {
            var view = Object.Instantiate(Find<VNAchievementsView>());
            try
            {
                var fill = (Image)Field(view, "progressFill");
                var set = view.GetType().GetMethod("SetProgress", BindingFlags.Instance | BindingFlags.NonPublic);
                set.Invoke(view, new object[] { .5f });
                Assert.That(fill.rectTransform.anchorMax.x, Is.EqualTo(.5f).Within(.001f));
                set.Invoke(view, new object[] { 0f });
                Assert.That(fill.rectTransform.anchorMax.x, Is.Zero);
                set.Invoke(view, new object[] { 2f });
                Assert.That(fill.rectTransform.anchorMax.x, Is.EqualTo(1f));
            }
            finally { Object.DestroyImmediate(view.gameObject); }
        }
        [TestCase(1280, 720)]
        [TestCase(1600, 900)]
        [TestCase(1920, 1080)]
        public void ProductionRecords_WhenLaidOut_ShouldMatchNormalizedPaneAndCardBounds(int width, int height)
        {
            var original = Find<VNRecordsModal>();
            var scaler = original.GetComponentInParent<CanvasScaler>(true);
            var stageObject = new GameObject("Records geometry stage", typeof(RectTransform));
            try
            {
                var stage = stageObject.GetComponent<RectTransform>();
                stage.sizeDelta = scaler.referenceResolution;
                stage.localScale = new Vector3(width / scaler.referenceResolution.x,
                    height / scaler.referenceResolution.y, 1);
                var modal = Object.Instantiate(original, stage, false);
                var panel = (RectTransform)modal.transform.Find("Panel");
                var content = panel.Find("Content");
                AssertBounds(panel, stage, 78, 38, 1444, 823);

                var timeline = content.Find("TimelineRoot");
                AssertBounds(timeline.Find("ChaptersPane"), stage, 110, 304, 265, 491);
                AssertBounds(timeline.Find("TimelinePane"), stage, 389, 304, 600, 491);
                AssertBounds(timeline.Find("M13_SelectedEntry"), stage, 1003, 304, 487, 491);

                var archive = content.Find("ArchiveRoot");
                AssertBounds(archive.Find("CategoryPane"), stage, 110, 304, 250, 491);
                AssertBounds(archive.Find("ContentState/EntryPane"), stage, 374, 304, 340, 491);
                AssertBounds(archive.Find("ContentState/DetailPane"), stage, 728, 304, 762, 491);

                var achievements = content.Find("AchievementsRoot");
                AssertBounds(achievements.Find("ContentState/RecordsCollection"), stage, 110, 304, 1035, 491);
                AssertBounds(achievements.Find("ContentState/DetailPane"), stage, 1160, 304, 330, 491);

                var overlay = modal.transform.Find("FullscreenViewer");
                AssertBounds(overlay, stage, 0, 0, 1600, 900);
                AssertBounds(overlay.Find("Dimmer"), stage, 0, 0, 1600, 900);

                var gallery = content.Find("GalleryRoot");
                gallery.gameObject.SetActive(true);
                var galleryState = gallery.Find("ContentState");
                galleryState.gameObject.SetActive(true);
                var grid = (RectTransform)galleryState.Find("GalleryScroll/Viewport/Content");
                var template = gallery.Find("Templates/GalleryItemTemplate");
                var cards = Enumerable.Range(0, 6).Select(_ => Object.Instantiate(template, grid)).ToArray();
                foreach (var card in cards) card.gameObject.SetActive(true);
                LayoutRebuilder.ForceRebuildLayoutImmediate(grid);
                AssertBounds(cards[0], stage, 110, 359, 450, 210.5f);
                AssertBounds(cards[2], stage, 1040, 359, 450, 210.5f);
                AssertBounds(cards[5], stage, 1040, 584.5f, 450, 210.5f);
            }
            finally
            {
                Object.DestroyImmediate(stageObject);
            }
        }

        [TestCase("TimelineRoot/Templates/TimelineChapterItemTemplate")]
        [TestCase("TimelineRoot/Templates/TimelineEntryItemTemplate")]
        [TestCase("ArchiveRoot/Templates/ArchiveCategoryItemTemplate")]
        [TestCase("ArchiveRoot/Templates/ArchiveEntryItemTemplate")]
        public void ProductionRailRow_WhenFocused_ShouldContainItsFocusIndicator(string path)
        {
            var template = Find<VNRecordsModal>().transform.Find("Panel/Content/" + path);
            Assert.That(template, Is.Not.Null);
            var row = Object.Instantiate(template);
            try
            {
                var focus = (RectTransform)row.Find("M13_Focus");
                Assert.That(row.GetComponent<RecordsRailFocus>(), Is.Not.Null);
                Assert.That(focus.anchorMin, Is.EqualTo(Vector2.zero));
                Assert.That(focus.anchorMax, Is.EqualTo(Vector2.one));
                Assert.That(focus.offsetMin.x, Is.GreaterThan(0));
                Assert.That(focus.offsetMin.y, Is.GreaterThan(0));
                Assert.That(focus.offsetMax.x, Is.LessThan(0));
                Assert.That(focus.offsetMax.y, Is.LessThan(0));
            }
            finally
            {
                Object.DestroyImmediate(row.gameObject);
            }
        }

        [Test]
        public void RailFocus_WhenRowIsBelowViewport_ShouldRevealRow()
        {
            var scrollObject = new GameObject("Rail", typeof(RectTransform), typeof(ScrollRect));
            try
            {
                var scroll = scrollObject.GetComponent<ScrollRect>();
                scroll.viewport = (RectTransform)scrollObject.transform;
                scroll.viewport.sizeDelta = new Vector2(220, 150);
                var content = new GameObject("Content", typeof(RectTransform));
                content.transform.SetParent(scroll.transform, false);
                scroll.content = (RectTransform)content.transform;
                scroll.content.sizeDelta = new Vector2(220, 500);
                var item = new GameObject("Row", typeof(RectTransform), typeof(RecordsRailFocus));
                item.transform.SetParent(content.transform, false);
                var rect = (RectTransform)item.transform;
                rect.sizeDelta = new Vector2(220, 55);
                rect.anchoredPosition = new Vector2(0, -170);

                item.GetComponent<RecordsRailFocus>().OnSelect(null);

                var bottom = scroll.viewport.InverseTransformPoint(rect.TransformPoint(0, rect.rect.yMin, 0)).y;
                Assert.That(bottom, Is.EqualTo(scroll.viewport.rect.yMin).Within(.01f));
            }
            finally
            {
                Object.DestroyImmediate(scrollObject);
            }
        }

        private static void AssertBounds(Transform target, RectTransform stage,
            float x, float y, float width, float height)
        {
            Assert.That(target, Is.Not.Null);
            var stageCorners = new Vector3[4];
            stage.GetWorldCorners(stageCorners);
            var corners = new Vector3[4];
            ((RectTransform)target).GetWorldCorners(corners);
            var pixelsToDesignX = 1600f / (stageCorners[2].x - stageCorners[0].x);
            var pixelsToDesignY = 900f / (stageCorners[2].y - stageCorners[0].y);
            Assert.That((corners[0].x - stageCorners[0].x) * pixelsToDesignX, Is.EqualTo(x).Within(1), target.name + " x");
            Assert.That((stageCorners[2].y - corners[2].y) * pixelsToDesignY, Is.EqualTo(y).Within(1), target.name + " y");
            Assert.That((corners[2].x - corners[0].x) * pixelsToDesignX, Is.EqualTo(width).Within(1), target.name + " width");
            Assert.That((corners[2].y - corners[0].y) * pixelsToDesignY, Is.EqualTo(height).Within(1), target.name + " height");
        }
    }
}
