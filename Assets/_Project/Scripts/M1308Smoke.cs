#if UNITY_EDITOR || M13_08A_QA
using System;
using System.Collections;
using System.IO;
using System.Reflection;
using ProjectAllTime.VN.Dialogue;
using ProjectAllTime.VN.MetaProgress;
using ProjectAllTime.VN.SaveLoad;
using ProjectAllTime.VN.Settings;
using ProjectAllTime.VN.Title;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace ProjectAllTime.QA
{
    internal sealed class M1308Smoke : MonoBehaviour
    {
        private const string Marker = "m13_08a_synthetic";
        private const string ScenePath = "Assets/_Project/Scenes/VN_Main.unity";
        private const float Volume = 0.375f;
        private const string Company = "ProjectAllTime_M13_08A_QA";
        private const string Prefix = "QA_";
        private static readonly VNSaveSlotKey Quick = new(VNSaveSlotType.Quick, 0);
        private string output;
        private string mode;
        private bool oldBackground;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void StartProbe()
        {
            var mode = Environment.GetEnvironmentVariable("M1308_MODE");
#if UNITY_EDITOR
            if (string.IsNullOrEmpty(mode)) return;
#endif
            try
            {
                var product = Environment.GetEnvironmentVariable("M1308_PRODUCT");
                Require((mode == "write" || mode == "read" || mode == "visual") && Application.companyName == Company &&
                    product != null && product.StartsWith(Prefix, StringComparison.Ordinal) &&
                    Guid.TryParseExact(product.Substring(Prefix.Length), "N", out _) &&
                    Application.productName == product, "Unexpected QA identity or mode");
                var expected = Environment.GetEnvironmentVariable("M1308_PERSISTENT");
                Require(expected != null && EqualPath(expected, Application.persistentDataPath),
                    "Unexpected engine persistence namespace");
                var root = Environment.GetEnvironmentVariable("M1308_ROOT");
                var evidence = Environment.GetEnvironmentVariable("M1308_OUTPUT");
                Require(root != null && evidence != null && File.ReadAllText(Path.Combine(evidence, ".m1308")) == product,
                    "Missing run marker");
                CheckRoot(new VNSaveRepository().StorageRoot, root, "SaveData");
                CheckRoot(new VNSettingsRepository().StorageRoot, root, "Settings");
                CheckRoot(new VNMetaProgressRepository().StorageRoot, root, "MetaProgress");
                Debug.Log($"[M13-08A] preflight: {Company}/{product}; engine path and all three roots match; mode={mode}; build={Application.buildGUID}");
#if !UNITY_EDITOR
                if (mode == "visual") M1308Visual.PrepareDisplay(1280);
#endif
                var host = new GameObject("M13-08A smoke").AddComponent<M1308Smoke>();
                host.mode = mode;
                host.output = evidence;
                host.oldBackground = Application.runInBackground;
                Application.runInBackground = true;
                DontDestroyOnLoad(host.gameObject);
                host.StartCoroutine(host.Run());
            }
            catch (Exception ex)
            {
                Debug.LogError("[M13-08A] Guard refused smoke: " + ex.Message);
                Finish(2);
            }
        }

        private static void CheckRoot(string observed, string expected, string part)
        {
            Require(EqualPath(observed, Path.Combine(expected, part)), part + " root mismatch");
            for (var dir = new DirectoryInfo(Path.GetFullPath(observed)); dir != null; dir = dir.Parent)
                Require(!dir.Exists || (dir.Attributes & FileAttributes.ReparsePoint) == 0, "Reparse point in " + part);
        }

        private static bool EqualPath(string a, string b) =>
            string.Equals(Path.GetFullPath(a), Path.GetFullPath(b), StringComparison.OrdinalIgnoreCase);

        private IEnumerator Run()
        {
            var stack = new System.Collections.Generic.Stack<IEnumerator>();
            #if !UNITY_EDITOR
            stack.Push(mode == "visual" ? M1308Visual.Run(output) : Smoke());
#else
            stack.Push(Smoke());
#endif
            while (stack.Count > 0)
            {
                object current;
                try
                {
                    if (!stack.Peek().MoveNext())
                    {
                        (stack.Pop() as IDisposable)?.Dispose();
                        continue;
                    }
                    current = stack.Peek().Current;
                }
                catch (Exception ex)
                {
                    Debug.LogException(ex);
                    while (stack.Count != 0)
                    {
                        try { (stack.Pop() as IDisposable)?.Dispose(); }
                        catch (Exception cleanupError) { Debug.LogException(cleanupError); }
                    }
                    Application.runInBackground = oldBackground;
                    Finish(3);
                    yield break;
                }
                if (current is IEnumerator nested) stack.Push(nested);
                else yield return current;
            }
            yield return null;
            if (mode != "visual") Application.runInBackground = oldBackground;
            File.WriteAllText(Path.Combine(output, mode + ".pass"), "M13-08A");
            Finish(0);
        }

        private IEnumerator Smoke()
        {
            yield return null;
            Require(SceneManager.GetActiveScene().path == ScenePath, "Wrong scene");
            var title = FindFirstObjectByType<VNTitleFlowController>();
            var settings = FindFirstObjectByType<VNSettingsRuntimeBootstrap>();
            var meta = FindFirstObjectByType<VNMetaProgressRuntimeBootstrap>();
            var save = FindFirstObjectByType<VNSaveLoadController>();
            var session = FindFirstObjectByType<VNDialogueSessionState>();
            var newGame = Field<Button>(title, "newGame");
            var settingsButton = Field<Button>(title, "settingsButton");
            var titleLayer = Field<GameObject>(title, "titleLayer");
            yield return Until(() => titleLayer.activeInHierarchy && newGame.interactable && settingsButton.interactable &&
                settings.IsInitialized && meta.IsInitialized, "Title ready");
            var panel = FindFirstObjectByType<VNSettingsModal>(FindObjectsInactive.Include);
            var product = Application.productName;
            var pref = Marker + "_" + product;
            if (mode == "write")
            {
                Require(!PlayerPrefs.HasKey(pref) && !meta.MetaProgressService.IsLineRead(Marker), "QA fixture already exists");
                Require(save.Repository.Read(Quick).State == VNSaveSlotState.Empty, "QA quick slot already exists");
#if !UNITY_EDITOR
                foreach (var width in new[] { 1280, 1600, 1920 })
                {
                    var height = width * 9 / 16;
                    Screen.SetResolution(width, height, FullScreenMode.Windowed);
                    yield return Until(() => Screen.width == width && Screen.height == height, $"resolution {width}x{height}");
                    yield return Capture("title", width, titleLayer.activeInHierarchy && !panel.IsOpen);
                    settingsButton.onClick.Invoke();
                    yield return Until(() => panel.IsOpen, "Settings open");
                    yield return Capture("settings", width, panel.IsOpen);
                    Require(FindFirstObjectByType<VNConvenienceModalController>().CloseActiveModal(), "Settings close rejected");
                    yield return Until(() => titleLayer.activeInHierarchy && !panel.IsOpen, "Settings closed");
                }
#endif
                var change = settings.SettingsService.Current;
                change.masterVolumeNormalized = Volume;
                Require(settings.SettingsService.TrySave(change, out var diagnostic), "Settings write failed: " + diagnostic);
                Require(meta.MetaProgressService.TryRecordReadLine(Marker), "MetaProgress write failed");
                newGame.onClick.Invoke();
                yield return Until(() => session.IsLineActive && session.CurrentLineId == "line:prologue_s001_001", "First production line");
                yield return Until(() => save.QuickSave().Succeeded, "Production QuickSave");
                PlayerPrefs.SetInt(pref, 1308);
                PlayerPrefs.Save();
            }
            Require(Mathf.Approximately(settings.SettingsService.Current.masterVolumeNormalized, Volume), "Settings value mismatch");
            Require(meta.MetaProgressService.IsLineRead(Marker), "MetaProgress marker missing");
            Require(save.Repository.Read(Quick).State == VNSaveSlotState.Valid, "QuickSave artifact is invalid");
            Require(PlayerPrefs.GetInt(pref, -1) == 1308, "Preference marker missing");
            if (mode == "read") Require(save.TryFindLatestCompatibleSlot(out _), "Title cannot resolve compatible save");
            Debug.Log($"[M13-08A] {mode}: settings=0.375, meta marker present, QuickSave valid, preference=1308; scene=VN_Main; frame={Time.frameCount}; focused={Application.isFocused}; background={Application.runInBackground}");
        }

#if !UNITY_EDITOR
        private IEnumerator Capture(string state, int width, bool expectedState)
        {
            Require(expectedState, "Unexpected modal state for " + state);
            var before = Time.frameCount;
            yield return null;
            yield return null;
            yield return new WaitForEndOfFrame();
            Require(Time.frameCount > before && Screen.width == width && Screen.height == width * 9 / 16,
                "Capture is stale or dimensions changed");
            var texture = ScreenCapture.CaptureScreenshotAsTexture();
            try
            {
                Require(texture.width == width && texture.height == width * 9 / 16, "Screenshot dimensions mismatch");
                File.WriteAllBytes(Path.Combine(output, $"{state}_{width}.png"), texture.EncodeToPNG());
                Debug.Log($"[M13-08A] capture {state} {texture.width}x{texture.height}; scene=VN_Main; frames={before}->{Time.frameCount}; focused={Application.isFocused}; background={Application.runInBackground}");
            }
            finally { Destroy(texture); }
        }
#endif

        private static T Field<T>(VNTitleFlowController flow, string name) =>
            (T)typeof(VNTitleFlowController).GetField(name, BindingFlags.Instance | BindingFlags.NonPublic).GetValue(flow);

        private static IEnumerator Until(Func<bool> condition, string description)
        {
            var deadline = Time.realtimeSinceStartup + 25;
            while (!condition())
            {
                Require(Time.realtimeSinceStartup < deadline, "Timed out waiting for " + description);
                yield return null;
            }
        }

        private static void Require(bool condition, string message)
        {
            if (!condition) throw new InvalidOperationException(message);
        }

        private static void Finish(int status)
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.Exit(status);
#else
            Application.Quit(status);
#endif
        }
    }
}
#endif
