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
    }
}
