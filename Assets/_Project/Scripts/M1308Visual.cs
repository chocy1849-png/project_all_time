#if M13_08A_QA && !UNITY_EDITOR
using System;
using System.Collections;
using System.IO;
using System.Linq;
using System.Reflection;
using TMPro;
using ProjectAllTime.VN.Dialogue;
using ProjectAllTime.VN.Records.UI;
using ProjectAllTime.VN.Records.Gallery.UI;
using ProjectAllTime.VN.Records.Archive.UI;
using ProjectAllTime.VN.MetaProgress;
using ProjectAllTime.VN.Presentation;
using ProjectAllTime.VN.SaveLoad;
using ProjectAllTime.VN.Settings;
using ProjectAllTime.VN.Title;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace ProjectAllTime.QA
{
    internal static class M1308Visual
    {
        private const string ScenePath = "Assets/_Project/Scenes/VN_Main.unity";

        internal static IEnumerator Run(string output)
        {
            var audit = new Audit(output);
            foreach (var width in new[] { 1280, 1600, 1920 })
            {
                if (width != 1280)
                {
                    PrepareDisplay(width);
                    yield return SceneManager.LoadSceneAsync(ScenePath);
                }
                yield return CaptureRoutes(audit, width);
            }
        }

        private static IEnumerator CaptureRoutes(Audit audit, int width)
        {
            var flow = Find<VNTitleFlowController>();
            var newGame = Field<Button>(flow, "newGame");
            var continueGame = Field<Button>(flow, "continueGame");
            var save = Find<VNSaveLoadController>();
            var modals = Find<VNConvenienceModalController>();
            var settings = Find<VNSettingsPanel>();
            var settingsModal = Find<VNSettingsModal>();
            var records = Find<VNRecordsModal>();
            var session = Find<VNDialogueSessionState>();
            yield return WaitFor(() => newGame.interactable && settings.IsInitialized, "Title and Settings ready");

            yield return SetResolution(width);
            yield return audit.Capture("title", width, () => !continueGame.interactable);
            var settingsButton = Field<Button>(flow, "settingsButton");
            ExecuteEvents.Execute(settingsButton.gameObject, new PointerEventData(EventSystem.current), ExecuteEvents.pointerEnterHandler);
            yield return audit.Capture("title-hover", width);
            ExecuteEvents.Execute(settingsButton.gameObject, new PointerEventData(EventSystem.current), ExecuteEvents.pointerExitHandler);
            Field<Button>(flow, "quitButton").onClick.Invoke();
            yield return audit.Capture("title-quit", width, () => Field<Button>(flow, "cancelButton").gameObject.activeInHierarchy);
            Field<Button>(flow, "cancelButton").onClick.Invoke();

            settingsButton.onClick.Invoke();
            foreach (VNSettingsCategory category in Enum.GetValues(typeof(VNSettingsCategory)))
            {
                settings.ShowCategory(category);
                var key = "settings-" + category.ToString().ToLowerInvariant();
                yield return audit.Capture(key, width, () => settingsModal.IsOpen && settings.SelectedCategory == category);
                if (category == VNSettingsCategory.Controls)
                {
                    var guide = Find<VNControlsGuide>();
                    guide.ShowGuide();
                    yield return audit.Capture("settings-guide", width);
                    guide.ShowBindings();
                    var binding = settings.GetComponentsInChildren<VNRebindItem>().FirstOrDefault();
                    if (binding != null)
                    {
                        Field<Button>(binding, "rebindButton").onClick.Invoke();
                        yield return audit.Capture("settings-listening", width);
                        settings.PrepareForClose();
                    }
                }
                var control = settings.GetComponentsInChildren<Slider>().FirstOrDefault(s => s.IsInteractable());
                if (control != null && (category == VNSettingsCategory.Text || category == VNSettingsCategory.Audio))
                {
                    var original = control.value;
                    control.value = control.minValue;
                    yield return audit.Capture(key + "-min", width);
                    control.value = control.maxValue;
                    yield return audit.Capture(key + "-max", width);
                    control.value = original;
                }
                if (category == VNSettingsCategory.Display)
                {
                    var dropdown = settings.GetComponentsInChildren<TMP_Dropdown>().FirstOrDefault(s => s.IsInteractable());
                    if (dropdown != null)
                    {
                        dropdown.Show();
                        yield return audit.Capture("settings-dropdown", width, () => dropdown.IsExpanded);
                        dropdown.Hide();
                    }
                }
            }
            Check(modals.CloseActiveModal(), "Close Settings");

            Field<Button>(flow, "loadGame").onClick.Invoke();
            yield return audit.Capture("load-manual-first", width, () => save.IsModalOpen && save.CurrentMode == VNSaveLoadMode.Load);
            for (var page = 0; page < 50; page++)
            {
                var old = save.CurrentPage;
                save.ChangePage(1);
                if (save.CurrentPage == old) break;
            }
            yield return audit.Capture("load-manual-last", width);
            save.SetCategory(VNSaveLoadCategory.Auto);
            yield return audit.Capture("load-auto", width);
            save.SetCategory(VNSaveLoadCategory.Quick);
            yield return audit.Capture("load-quick", width);
            save.Close();

            Field<Button>(flow, "recordsButton").onClick.Invoke();
            foreach (VNRecordsTab tab in Enum.GetValues(typeof(VNRecordsTab)))
            {
                Check(records.TrySelectTab(tab), "Select Records " + tab);
                yield return audit.Capture("records-" + tab.ToString().ToLowerInvariant(), width,
                    () => records.IsOpen && records.ActiveTab == tab);
            }
            Check(records.TrySelectTab(VNRecordsTab.Gallery), "Return to Gallery filter bar");
            var gallery = Find<VNCGGalleryView>();
            Field<Button>(gallery, "lockedFilterButton").onClick.Invoke();
            yield return audit.Capture("records-gallery-locked", width);
            Field<Button>(gallery, "allFilterButton").onClick.Invoke();
            var progress = Find<VNMetaProgressRuntimeBootstrap>().MetaProgressService;
            var originalProgress = progress.Current;
            Check(progress.TryUnlockCG("cg_worn_child_shoe"), "Fixture CG unlock");
            Check(progress.TryUnlockArchiveEntry("session_conditions") && progress.TryUnlockArchiveEntry("companions"),
                "Fixture Archive unlock");
            Check(progress.TryUnlockChapter("prologue_part_01"), "Fixture chapter unlock");

            gallery.Refresh();
            Field<Button>(gallery, "unlockedFilterButton").onClick.Invoke();
            yield return audit.Capture("records-gallery-unlocked", width);
            var openCard = gallery.GetComponentsInChildren<VNCGGalleryItem>()
                .Select(item => Field<Button>(item, "button")).FirstOrDefault(button => button.IsInteractable());
            if (openCard != null)
            {
                openCard.Select();
                openCard.onClick.Invoke();
                var viewer = Find<VNCGGalleryViewer>();
                yield return audit.Capture("records-gallery-viewer", width, () => viewer.IsOpen);
                Check(records.TryDismissNested(), "Dismiss Gallery viewer");
            }

            Check(records.TrySelectTab(VNRecordsTab.Archive), "Switch to Archive");
            var archive = Find<VNArchiveView>();
            Check(archive.TrySelectCategory("care") && archive.TrySelectEntry("session_conditions"), "Select fixture Archive document");
            yield return audit.Capture("records-archive-detail", width);
            Check(archive.TrySelectEntry("companions"), "Switch Archive document");
            yield return audit.Capture("records-archive-switch", width);
            Check(records.TrySelectTab(VNRecordsTab.Achievements), "Switch to Achievements");
            yield return audit.Capture("records-achievements-earned", width);
            Check(modals.CloseActiveModal(), "Close Records");
            Check(new VNMetaProgressRepository().Write(originalProgress).Succeeded, "Restore only the QA Records fixture");
            progress.Load();

            newGame.onClick.Invoke();
            yield return WaitFor(() => session.IsLineActive && session.CurrentLineId == "line:prologue_s001_001", "opening production dialogue");
            yield return WaitFor(() => session.IsCurrentLineFullyDisplayed, "opening dialogue finished rendering");
            yield return audit.Capture("gameplay", width);
            yield return WaitFor(() => save.QuickSave().Succeeded, "isolated QuickSave");
            var advancer = Find<VNLineAdvancerInputBridge>();
            advancer.TryAdvance(VNAdvanceSource.Manual);
            yield return WaitFor(() => session.Backlog.Count > 0, "first consumed line in Backlog");
            Check(modals.TryOpenBacklog(), "Open Backlog from the production dialogue");
            yield return audit.Capture("backlog-short", width, () => Find<VNBacklogModal>().IsOpen);
            Check(modals.CloseActiveModal(), "Close Backlog");
            save.OpenSave();
            yield return audit.Capture("save-manual", width, () => save.IsModalOpen && save.CurrentMode == VNSaveLoadMode.Save);
            save.SetCategory(VNSaveLoadCategory.Auto);
            yield return audit.Capture("save-auto", width);
            save.SetCategory(VNSaveLoadCategory.Quick);
            yield return audit.Capture("save-quick", width);
            save.Close();

            var convenience = Find<VNConvenienceController>();
            var presentation = Find<VNPresentationController>();
            var originalBackground = presentation.CurrentBackgroundId;
            Check(presentation.SetBackground("bg_family_kitchen_morning"), "Project-owned bright scene fixture");
            yield return audit.Capture("gameplay-bright", width);
            if (convenience.TryHideUi())
            {
                yield return audit.Capture("gameplay-hidden", width);
                convenience.ToggleUiVisibility();
            }
            if (string.IsNullOrEmpty(originalBackground)) presentation.ClearBackground();
            else presentation.SetBackground(originalBackground);
            Call(flow, "HandleCancel");
            yield return audit.Capture("gameplay-menu", width, () => Field<Button>(flow, "resumeButton").gameObject.activeInHierarchy);
            Field<Button>(flow, "titleButton").onClick.Invoke();
            yield return audit.Capture("gameplay-return", width, () => Field<Button>(flow, "cancelButton").gameObject.activeInHierarchy);
            Field<Button>(flow, "cancelButton").onClick.Invoke();
            Field<Button>(flow, "resumeButton").onClick.Invoke();

            var backlog = Find<VNBacklogModal>();
            session.Backlog.ClearSession();
            Check(modals.TryOpenBacklog(), "Open empty Backlog");
            yield return audit.Capture("backlog-empty", width, () => backlog.IsOpen);
            Check(modals.CloseActiveModal(), "Close empty Backlog");
            for (var index = 1; index <= 400; index++)
            {
                var text = index % 3 == 0
                    ? $"QA {index:000} — 오래된 기록을 다시 읽는 긴 문장입니다. Ctrl / Right Control · 1920 × 1080\n두 번째 줄의 문장과 날짜 2026-12-16."
                    : $"QA {index:000} — 우리가 만났던 모든 시대.";
                session.Backlog.Append(new VNBacklogEntry($"qa:{index}", index % 2 == 0 ? "지우" : "", text));
            }
            Check(modals.TryOpenBacklog(), "Open 400-entry Backlog");
            Field<Button>(backlog, "firstButton").onClick.Invoke();
            yield return audit.Capture("backlog-first", width);
            Field<ScrollRect>(backlog, "scrollRect").verticalNormalizedPosition = .5f;
            yield return audit.Capture("backlog-middle", width);
            Field<Button>(backlog, "latestButton").onClick.Invoke();
            yield return audit.Capture("backlog-last", width);
            Check(modals.CloseActiveModal() && modals.TryOpenBacklog(), "Reopen Backlog");
            yield return audit.Capture("backlog-reopen", width);
            Check(modals.CloseActiveModal(), "Close Backlog fixture");

            PrepareDisplay(width);
            yield return SceneManager.LoadSceneAsync(ScenePath);
            flow = Find<VNTitleFlowController>();
            save = Find<VNSaveLoadController>();
            yield return WaitFor(() => Field<Button>(flow, "continueGame").interactable, "Title Continue after QuickSave");
            yield return SetResolution(width);
            yield return audit.Capture("title-continue", width);
            Field<Button>(flow, "loadGame").onClick.Invoke();
            save.SetCategory(VNSaveLoadCategory.Quick);
            yield return audit.Capture("load-quick-populated", width, () => save.IsModalOpen);
            save.Close();
            var quick = new VNSaveSlotKey(VNSaveSlotType.Quick, 0);
            Check(save.Repository.Delete(quick).Succeeded, "Clear synthetic QuickSave between resolutions");
        }

        internal static void PrepareDisplay(int width)
        {
            var service = new VNSettingsService(new VNSettingsRepository());
            var change = service.Load();
            change.displayMode = VNSettingsDefaults.WindowedDisplayMode;
            change.windowedWidth = width;
            change.windowedHeight = width * 9 / 16;
            Check(service.TrySave(change, out var diagnostic), "Isolated display fixture: " + diagnostic);
        }

        private static IEnumerator SetResolution(int width)
        {
            var height = width * 9 / 16;
            for (var attempt = 0; attempt < 4; attempt++)
            {
                if (Screen.width == width && Screen.height == height) yield break;
                Screen.SetResolution(width, height, FullScreenMode.Windowed);
                yield return new WaitForSecondsRealtime(.75f);
            }
            Check(Screen.width == width && Screen.height == height,
                $"Requested {width}x{height}, actual {Screen.width}x{Screen.height} ({Screen.fullScreenMode})");
        }

        private static object Call(object owner, string name) =>
            owner.GetType().GetMethod(name, BindingFlags.Instance | BindingFlags.NonPublic).Invoke(owner, null);

        private static T Find<T>() where T : Object => Object.FindFirstObjectByType<T>(FindObjectsInactive.Include);
        private static T Field<T>(object owner, string name) =>
            (T)owner.GetType().GetField(name, BindingFlags.Instance | BindingFlags.NonPublic).GetValue(owner);

        private static IEnumerator WaitFor(Func<bool> ready, string description)
        {
            var deadline = Time.realtimeSinceStartup + 25;
            while (!ready())
            {
                Check(Time.realtimeSinceStartup < deadline, "Timed out: " + description);
                yield return null;
            }
        }

        private static void Check(bool condition, string message)
        {
            if (!condition) throw new InvalidOperationException(message);
        }

        [Serializable]
        private sealed class Element
        {
            public string path, type, source, resolved, fonts, materials;
            public uint[] unicode;
            public int lines;
            public Rect bounds, mask, glyphBounds;
            public Vector2 preferred;
            public float scale;
        }

        [Serializable]
        private sealed class Frame
        {
            public string id, scene, build;
            public int width, height, before, after;
            public bool focused, background, stableGeometry;
            public Element[] elements;
        }

        private sealed class Audit
        {
            private readonly string output;
            internal Audit(string run) => output = run;

            internal IEnumerator Capture(string id, int width, Func<bool> expected = null)
            {
                Debug.Log("[M13-08B] begin " + id + " " + width);
                if (expected != null) yield return WaitFor(expected, id);
                var first = Time.frameCount;
                yield return null;
                Canvas.ForceUpdateCanvases();
                yield return new WaitForEndOfFrame();
                var previous = ReadElements();
                yield return null;
                yield return null;
                Canvas.ForceUpdateCanvases();
                yield return new WaitForEndOfFrame();
                var current = ReadElements();
                var frame = new Frame
                {
                    id = id, scene = SceneManager.GetActiveScene().path, build = Application.buildGUID,
                    width = Screen.width, height = Screen.height, before = first, after = Time.frameCount,
                    focused = Application.isFocused, background = Application.runInBackground, elements = current,
                    stableGeometry = previous.Select(e => (e.path, e.bounds)).SequenceEqual(current.Select(e => (e.path, e.bounds)))
                };
                Check(frame.scene == ScenePath && frame.width == width && frame.height == width * 9 / 16 &&
                    frame.after > first && (expected == null || expected()), $"Wrong render or state for {id}: {frame.width}x{frame.height}, {frame.scene}, frames {first}->{frame.after}");
                var prefix = Path.Combine(output, $"{id}_{width}");
                var screenshot = ScreenCapture.CaptureScreenshotAsTexture();
                try
                {
                    Check(screenshot.width == frame.width && screenshot.height == frame.height, "Wrong image size");
                    File.WriteAllBytes(prefix + ".png", screenshot.EncodeToPNG());
                    File.WriteAllText(prefix + ".json", JsonUtility.ToJson(frame));
                }
                finally { Object.Destroy(screenshot); }
            }

            private static Element[] ReadElements() => Object.FindObjectsByType<Graphic>(FindObjectsSortMode.None)
                .Where(g => g.isActiveAndEnabled && g.canvas != null && g.canvasRenderer.GetInheritedAlpha() > .001f)
                .Select(Measure).OrderBy(e => e.path, StringComparer.Ordinal).ToArray();

            private static Element Measure(Graphic graphic)
            {
                var canvas = graphic.canvas.rootCanvas;
                var camera = canvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : canvas.worldCamera;
                var rect = graphic.rectTransform;
                var mask = new Rect(0, 0, Screen.width, Screen.height);
                foreach (var ancestor in rect.GetComponentsInParent<RectMask2D>())
                    if (ancestor.isActiveAndEnabled) mask = Intersect(mask, ScreenRect(ancestor.rectTransform, camera));
                foreach (var ancestor in rect.GetComponentsInParent<Mask>())
                    if (ancestor.isActiveAndEnabled) mask = Intersect(mask, ScreenRect(ancestor.rectTransform, camera));
                var path = rect.name;
                for (var parent = rect.parent; parent != null; parent = parent.parent)
                    path = parent.name + "/" + path;
                var element = new Element { path = path, type = graphic.GetType().Name, bounds = ScreenRect(rect, camera),
                    mask = mask, scale = canvas.scaleFactor };
                if (graphic is TMP_Text text)
                {
                    element.source = text.text;
                    var characters = text.textInfo.characterInfo.Take(text.textInfo.characterCount).ToArray();
                    element.resolved = new string(characters.Select(c => c.character).ToArray());
                    element.fonts = string.Join("|", characters.Select(c => c.fontAsset == null ? "" : c.fontAsset.name).Distinct());
                    element.lines = text.textInfo.lineCount;
                    element.unicode = characters.Select(c => c.textElement == null ? 0u : c.textElement.unicode).ToArray();
                    element.materials = string.Join("|", characters.Select(c => c.material == null || c.material.mainTexture == null
                        ? "" : c.material.name + "/" + c.material.mainTexture.name).Distinct());
                    element.preferred = new Vector2(text.preferredWidth, text.preferredHeight);
                    var vertices = characters.Where(c => c.isVisible)
                        .SelectMany(c => new[] { c.bottomLeft, c.topRight })
                        .Select(v => RectTransformUtility.WorldToScreenPoint(camera, rect.TransformPoint(v))).ToArray();
                    if (vertices.Length != 0) element.glyphBounds = Enclose(vertices);
                }
                return element;
            }

            private static Rect Intersect(Rect a, Rect b) =>
                Rect.MinMaxRect(Mathf.Max(a.xMin, b.xMin), Mathf.Max(a.yMin, b.yMin),
                    Mathf.Min(a.xMax, b.xMax), Mathf.Min(a.yMax, b.yMax));

            private static Rect ScreenRect(RectTransform rect, Camera camera)
            {
                var corners = new Vector3[4];
                rect.GetWorldCorners(corners);
                return Enclose(corners.Select(v => RectTransformUtility.WorldToScreenPoint(camera, v)).ToArray());
            }

            private static Rect Enclose(Vector2[] points) => Rect.MinMaxRect(points.Min(v => v.x),
                points.Min(v => v.y), points.Max(v => v.x), points.Max(v => v.y));
        }
    }
}
#endif
