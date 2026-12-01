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
            Append("long", new string('나', 50), longText);
            for (var i = 0; i < 200; i++) Append("repeat", "준호", $"Line {i}.");
            Assert.That(modal.TryOpen(), Is.True);
            var longRow = ActiveRows()[0];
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
            Assert.That(ActiveRows()[0], Is.SameAs(longRow));
            Assert.That(row.rect.height, Is.LessThan(scroll.viewport.rect.height));
            Assert.That(HasLatestTag(longRow), Is.True);
            Assert.That(Field<VNBacklogRail>("rail").gameObject.activeSelf, Is.False);
            Assert.That(scroll.viewport.rect.width, Is.EqualTo(width));
            Assert.That(modal.Close(), Is.True);
            history.ClearSession();

            Assert.That(modal.TryOpen(), Is.True);
            Assert.That(ActiveRows(), Is.Empty);
            Assert.That(Field<GameObject>("emptyState").activeSelf, Is.True);
            Assert.That(Field<Button>("firstButton").interactable, Is.False);
            Assert.That(Field<Button>("latestButton").interactable, Is.False);
            Assert.That(modal.PooledItemCount, Is.EqualTo(201));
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
