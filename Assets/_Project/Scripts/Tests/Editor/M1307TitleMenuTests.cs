using System.Linq;
using NUnit.Framework;
using ProjectAllTime.VN.Title;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace ProjectAllTime.Tests.Editor
{
    public sealed class M1307TitleMenuTests
    {
        [Test]
        public void ProductionMenu_WhenOpened_HasDistinctWiredActionsAndInsetFocus()
        {
            const string path = "Assets/_Project/Scenes/VN_Main.unity";
            var scene = SceneManager.GetSceneByPath(path);
            bool opened = !scene.isLoaded;
            if (opened) scene = EditorSceneManager.OpenScene(path, OpenSceneMode.Additive);
            try
            {
                var flow = scene.GetRootGameObjects()
                    .SelectMany(root => root.GetComponentsInChildren<VNTitleFlowController>(true)).Single();
                var bindings = new SerializedObject(flow);
                var names = new[] { "newGame", "continueGame", "loadGame", "recordsButton",
                    "settingsButton", "quitButton", "resumeButton", "titleButton", "gameQuitButton",
                    "cancelButton", "confirmButton" };
                var buttons = names.Select(name => bindings.FindProperty(name).objectReferenceValue as Button).ToArray();
                Assert.That(buttons.All(button => button != null), Is.True);
                Assert.That(buttons.Distinct().Count(), Is.EqualTo(names.Length));
                foreach (var button in buttons)
                {
                    var outline = button.transform.Find("M1307_Focus").GetComponent<Image>();
                    Assert.That(outline.sprite, Is.Not.Null, button.name);
                    Assert.That(outline.raycastTarget, Is.False, button.name);
                    Assert.That(outline.rectTransform.anchorMin.x, Is.GreaterThan(0), button.name);
                    Assert.That(outline.rectTransform.anchorMax.x, Is.LessThan(1), button.name);
                    var pressed = button.colors.pressedColor.linear;
                    var focus = ((Color)new Color32(229, 202, 162, 255)).linear;
                    float Luminance(Color c) => .2126f * c.r + .7152f * c.g + .0722f * c.b;
                    Assert.That((Luminance(focus) + .05f) / (Luminance(pressed) + .05f),
                        Is.GreaterThanOrEqualTo(3f), button.name);
                    var selected = button.colors.selectedColor.linear;
                    var label = ((Color)new Color32(237, 234, 227, 255)).linear;
                    Assert.That((Luminance(label) + .05f) / (Luminance(selected) + .05f),
                        Is.GreaterThanOrEqualTo(5f), button.name);
                }
                var records = (RectTransform)buttons[3].transform;
                var settings = (RectTransform)buttons[4].transform;
                Assert.That(records.anchorMax.x, Is.LessThan(settings.anchorMin.x));
                Assert.That(records.anchorMin.y, Is.EqualTo(settings.anchorMin.y));
                Assert.That(bindings.FindProperty("confirmationHeading").objectReferenceValue, Is.InstanceOf<TMP_Text>());
                Assert.That(bindings.FindProperty("confirmationActionLabel").objectReferenceValue,
                    Is.SameAs(buttons[10].GetComponentInChildren<TMP_Text>(true)));
            }
            finally
            {
                if (opened) EditorSceneManager.CloseScene(scene, true);
            }
        }
    }
}
