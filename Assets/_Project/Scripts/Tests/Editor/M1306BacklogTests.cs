using System;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using ProjectAllTime.VN.Dialogue;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace ProjectAllTime.Tests.Editor
{
    public sealed class M1306BacklogTests
    {
        private const string ScenePath = "Assets/_Project/Scenes/VN_Main.unity";
        private Scene scene;
        private VNBacklogModal modal;
        private VNBacklogService history;
        private ScrollRect scroll;
        private SerializedObject fields;

        [SetUp]
        public void OpenProductionScene()
        {
            scene = EditorSceneManager.OpenPreviewScene(ScenePath);
            modal = scene.GetRootGameObjects().SelectMany(r => r.GetComponentsInChildren<VNBacklogModal>(true)).Single();
            fields = new SerializedObject(modal);
            history = Field<VNDialogueSessionState>("sessionState").Backlog;
            scroll = Field<ScrollRect>("scrollRect");
        }

        [TearDown]
        public void CloseProductionScene()
        {
            if (scene.IsValid()) EditorSceneManager.ClosePreviewScene(scene);
        }

        [Test]
        public void TryOpen_WhenOccurrencesRepeat_ShouldPreserveOrderAndMarkOnlyTheLastRow()
        {
            var first = Append("repeated", "진희", "첫 대화");
            var narration = Append("repeated", "", "Second line");
            var last = Append("repeated", "나래", "마지막 대화");

            Assert.That(modal.TryOpen(), Is.True);
            var rows = ActiveRows();
            Assert.That(rows.Select(Body), Is.EqualTo(new[] { first.Text, narration.Text, last.Text }));
            Assert.That(rows[1].transform.Find("SpeakerContainer/SpeakerNameText").GetComponent<TMP_Text>().text, Is.EqualTo("내레이션"));
            Assert.That(rows.Select(HasLatestTag), Is.EqualTo(new[] { false, false, true }));
            Assert.That(modal.Close(), Is.True);
            Assert.That(history.Entries, Is.EqualTo(new[] { first, narration, last }));
        }

        [Test]
        public void TryOpen_WhenPoolRebinds_ShouldMeasureLongRowsAndExcludeUnusedRows()
        {
            var token = new string('p', 240);
            var longText = string.Join("\n\n", Enumerable.Repeat("한글 English punctuation / 2026 (p, y). " + token, 16));
            modal.transform.SetParent(null, false);
            Append("long", new string('나', 50), longText);
            for (var i = 0; i < 200; i++) Append("repeat", "준호", $"Line {i}.");
            Assert.That(modal.TryOpen(), Is.True);
            typeof(VNBacklogModal).GetMethod("ScrollToFirst", BindingFlags.Instance | BindingFlags.NonPublic).Invoke(modal, null);
            var longRow = ActiveRows().Single(item => Body(item) == longText);
            var row = (RectTransform)longRow.transform;
            var body = (RectTransform)longRow.transform.Find("DialogueText");
            Assert.That(row.rect.height, Is.GreaterThan(scroll.viewport.rect.height));
            Assert.That(body.anchoredPosition.x + body.rect.width, Is.LessThan(row.rect.width));
            Assert.That(Body(longRow), Is.EqualTo(longText));
            var width = scroll.viewport.rect.width;
            Assert.That(Field<VNBacklogRail>("rail").gameObject.activeSelf, Is.True);
            Assert.That(modal.Close(), Is.True);
            history.ClearSession();
            Append("short", "", "Short");

            Assert.That(modal.TryOpen(), Is.True);
            Assert.That(ActiveRows(), Has.Length.EqualTo(1));
            var shortRow = ActiveRows()[0];
            Assert.That(shortRow, Is.SameAs(longRow));
            Assert.That(Body(shortRow), Is.EqualTo("Short"));
            Assert.That(row.rect.height, Is.LessThan(scroll.viewport.rect.height));
            Assert.That(HasLatestTag(shortRow), Is.True);
            Assert.That(Field<VNBacklogRail>("rail").gameObject.activeSelf, Is.False);
            Assert.That(scroll.viewport.rect.width, Is.EqualTo(width));
            Assert.That(modal.Close(), Is.True);
            history.ClearSession();
            Assert.That(ActiveRows(), Is.Empty);
            Assert.That(scroll.content.GetComponentsInChildren<VNBacklogItem>(true).All(item => Body(item) == ""), Is.True);

            Assert.That(modal.TryOpen(), Is.True);
            Assert.That(ActiveRows(), Is.Empty);
            Assert.That(Field<GameObject>("emptyState").activeSelf, Is.True);
            Assert.That(Field<Button>("firstButton").interactable, Is.False);
            Assert.That(Field<Button>("latestButton").interactable, Is.False);
            Assert.That(modal.PooledItemCount, Is.LessThan(20));
            Assert.That(scroll.content.GetComponentsInChildren<VNBacklogItem>(true).All(item => Body(item) == ""), Is.True);
            Assert.That(modal.Close(), Is.True);
            Append("new-session", "나래", "Fresh");
            Assert.That(modal.TryOpen(), Is.True);
            Assert.That(ActiveRows().Select(Body), Is.EqualTo(new[] { "Fresh" }));
        }

        [Test]
        public void TryOpen_WhenHistoryOverflows_ShouldOpenAtLatestWithReachableScrollEndpoints()
        {
            // Preview scenes do not render their overlay canvas, so Unity zeros its world scale.
            // Retain the production reader hierarchy and let ScrollRect calculate in local units.
            modal.transform.SetParent(null, false);
            for (var i = 0; i < 400; i++) Append("repeat", "진희", $"Dialogue {i}");
            Assert.That(modal.TryOpen(), Is.True);
            Assert.That(scroll.verticalNormalizedPosition, Is.EqualTo(0).Within(.001f));
            Assert.That(ActiveRows().Any(item => Body(item) == "Dialogue 399"), Is.True);
            Assert.That(ActiveRows().Any(item => Body(item) == "Dialogue 0"), Is.False);
            Assert.That(Field<Button>("firstButton").interactable, Is.True);
            Assert.That(Field<Button>("latestButton").interactable, Is.False);
            var rail = Field<VNBacklogRail>("rail");
            var thumb = (RectTransform)rail.transform.Find("Thumb");
            Assert.That(thumb.rect.height, Is.EqualTo(57.6f).Within(.1f));

            var move = typeof(VNBacklogRail).GetMethod("MoveThumb", BindingFlags.Instance | BindingFlags.NonPublic);
            move.Invoke(rail, new object[] { 0f });
            Assert.That(scroll.verticalNormalizedPosition, Is.EqualTo(1).Within(.001f));
            Assert.That(thumb.anchoredPosition.y, Is.EqualTo(0).Within(.001f));
            move.Invoke(rail, new object[] { ((RectTransform)rail.transform).rect.height });
            Assert.That(scroll.verticalNormalizedPosition, Is.EqualTo(0).Within(.001f));
            Assert.That(thumb.anchoredPosition.y, Is.LessThan(-57.6f));
        }

        [Test]
        public void ProductionReferences_WhenDeserialized_ShouldUseOneViewportAndPretendardForRows()
        {
            Assert.That(scroll.horizontal, Is.False);
            Assert.That(scroll.movementType, Is.EqualTo(ScrollRect.MovementType.Clamped));
            Assert.That(scroll.viewport.GetComponent<RectMask2D>(), Is.Not.Null);
            Assert.That(scroll.viewport.GetComponent<Mask>(), Is.Null);
            Assert.That(scroll.content.GetComponents<LayoutGroup>(), Is.Empty);
            Assert.That(scroll.content.GetComponents<ContentSizeFitter>(), Is.Empty);
            Assert.That(Field<VNBacklogRail>("rail").transform.parent, Is.EqualTo(scroll.viewport.parent));
            var prefab = Field<VNBacklogItem>("itemPrefab");
            Assert.That(prefab.GetComponentsInChildren<Selectable>(true), Is.Empty);
            foreach (var label in prefab.GetComponentsInChildren<TMP_Text>(true))
            {
                Assert.That(label.font.name, Does.StartWith("Pretendard-"));
                Assert.That(label.fontSharedMaterial, Is.EqualTo(label.font.material));
                Assert.That(label.enableAutoSizing, Is.False);
                Assert.That(label.raycastTarget, Is.False);
            }
        }

        [Test]
        public void Bind_WhenWrappedRowIsReused_ShouldRenderOnlyTheCurrentOccurrenceAtEachWidth()
        {
            var row = UnityEngine.Object.Instantiate(Field<VNBacklogItem>("itemPrefab"), scroll.content);
            var body = row.transform.Find("DialogueText").GetComponent<TMP_Text>();
            var speaker = row.transform.Find("SpeakerContainer/SpeakerNameText").GetComponent<TMP_Text>();
            var place = typeof(VNBacklogItem).GetMethod("Place", BindingFlags.Instance | BindingFlags.NonPublic);
            var measure = typeof(VNBacklogItem).GetMethod("Measure", BindingFlags.Instance | BindingFlags.NonPublic);
            var first = "FIRST 시작 " + string.Concat(Enumerable.Repeat("한글 English (p, y) 2026 ", 18)) + "\n첫 끝 ONE";
            var other = "SECOND 시작 " + new string('p', 140) + "\n다른 끝 TWO";
            var fixtures = new[]
            {
                (new VNBacklogEntry("repeat", new string('나', 42), first), true, 1543.2f),
                (new VNBacklogEntry("repeat", "", "Short 교체"), false, 1100f),
                (new VNBacklogEntry("other", "준호", other), true, 980f),
                (new VNBacklogEntry("identical-copy", "준호", other), false, 1543.2f)
            };

            foreach (var (entry, latest, width) in fixtures)
            {
                row.Bind(entry, latest);
                var layout = measure.Invoke(row, new object[] { entry, latest, width });
                place.Invoke(row, new[] { (object)entry, latest, 0f, width, layout });
                body.ForceMeshUpdate(true, true);
                speaker.ForceMeshUpdate(true, true);

                Assert.That(body.text, Is.EqualTo(entry.Text));
                Assert.That(Rendered(body), Is.EqualTo(WithoutWhitespace(entry.Text)));
                Assert.That(Rendered(speaker), Is.EqualTo(WithoutWhitespace(entry.IsNarration ? "내레이션" : entry.SpeakerName)));
                Assert.That(HasLatestTag(row), Is.EqualTo(latest));
                foreach (var glyph in body.textInfo.characterInfo.Take(body.textInfo.characterCount).Where(g => g.isVisible))
                {
                    Assert.That(glyph.bottomLeft.y, Is.GreaterThanOrEqualTo(body.rectTransform.rect.yMin - 2f));
                    Assert.That(glyph.topRight.x, Is.LessThanOrEqualTo(body.rectTransform.rect.xMax + 2f));
                }
            }
        }

        [TestCase(400)]
        [TestCase(int.MaxValue)]
        public void SessionCount_RemainsWithinItsBoxAndClearOfCaption(int total)
        {
            var count = Field<TMP_Text>("countText");
            var caption = Field<TMP_Text>("countCaption");
            var update = typeof(VNBacklogModal).GetMethod("UpdateCountDisplay", BindingFlags.Instance | BindingFlags.NonPublic);
            update.Invoke(modal, new object[] { total });
            count.ForceMeshUpdate(true, true);
            caption.ForceMeshUpdate(true, true);
            var countLeft = count.rectTransform.anchoredPosition.x +
                count.textInfo.characterInfo.Take(count.textInfo.characterCount).Where(glyph => glyph.isVisible)
                    .Min(glyph => glyph.bottomLeft.x);
            var captionRight = caption.rectTransform.anchoredPosition.x +
                caption.textInfo.characterInfo.Take(caption.textInfo.characterCount).Where(glyph => glyph.isVisible)
                    .Max(glyph => glyph.topRight.x);
            Assert.That(countLeft - captionRight, Is.GreaterThan(4f));
            Assert.That(count.preferredWidth, Is.LessThan(count.rectTransform.rect.width));
        }

        [Test]
        public void TryOpen_WhenLargeHistoryGrows_ShouldReuseWindowAndMoveTheLatestMarker()
        {
            modal.transform.SetParent(null, false);
            for (var index = 0; index < 1000; index++)
                Append("repeated", index % 3 == 0 ? "" : "준호", $"Occurrence {index}");
            var count = Field<TMP_Text>("countText");
            var scrollChanged = typeof(VNBacklogModal).GetMethod("HandleScroll", BindingFlags.Instance | BindingFlags.NonPublic);

            Assert.That(modal.TryOpen(), Is.True);
            var initialPool = modal.PooledItemCount;
            Assert.That(initialPool, Is.LessThan(20));
            Assert.That(count.text, Is.EqualTo("1000개"));
            Assert.That(ActiveRows().Where(HasLatestTag).Select(Body), Is.EqualTo(new[] { "Occurrence 999" }));

            scroll.verticalNormalizedPosition = .5f;
            scrollChanged.Invoke(modal, new object[] { Vector2.zero });
            var rows = ActiveRows().OrderByDescending(item => ((RectTransform)item.transform).anchoredPosition.y).ToArray();
            var occurrenceNumbers = rows.Select(item => int.Parse(Body(item).Substring("Occurrence ".Length))).ToArray();
            CollectionAssert.IsOrdered(occurrenceNumbers);
            Assert.That(occurrenceNumbers.Distinct().Count(), Is.EqualTo(rows.Length));
            Assert.That(rows.Any(HasLatestTag), Is.False);
            Assert.That(modal.PooledItemCount, Is.EqualTo(initialPool));

            Assert.That(modal.Close(), Is.True);
            Assert.That(ActiveRows(), Is.Empty);
            Append("repeated", "", "Occurrence 1000");
            Assert.That(modal.TryOpen(), Is.True);
            Assert.That(count.text, Is.EqualTo("1001개"));
            Assert.That(ActiveRows().Where(HasLatestTag).Select(Body), Is.EqualTo(new[] { "Occurrence 1000" }));
            Assert.That(ActiveRows().Single(item => Body(item) == "Occurrence 999"), Is.Not.Null);
            Assert.That(modal.PooledItemCount, Is.EqualTo(initialPool));
            Assert.That(history.Count, Is.EqualTo(1001));
        }

        private static string Rendered(TMP_Text label) => WithoutWhitespace(new string(label.textInfo.characterInfo
            .Take(label.textInfo.characterCount).Where(glyph => glyph.isVisible).Select(glyph => glyph.character).ToArray()));

        private static string WithoutWhitespace(string value) => new string(value.Where(c => !char.IsWhiteSpace(c)).ToArray());

        private VNBacklogEntry Append(string id, string speaker, string text)
        {
            var entry = new VNBacklogEntry(id, speaker, text);
            typeof(VNBacklogService).GetMethod("Append", BindingFlags.Instance | BindingFlags.NonPublic)
                .Invoke(history, new object[] { entry });
            return entry;
        }

        private VNBacklogItem[] ActiveRows() => scroll.content.GetComponentsInChildren<VNBacklogItem>();
        private static string Body(VNBacklogItem row) => row.transform.Find("DialogueText").GetComponent<TMP_Text>().text;
        private static bool HasLatestTag(VNBacklogItem row) => row.transform.Find("LatestTag").gameObject.activeSelf;
        private T Field<T>(string name) where T : UnityEngine.Object => (T)fields.FindProperty(name).objectReferenceValue;
    }
}
