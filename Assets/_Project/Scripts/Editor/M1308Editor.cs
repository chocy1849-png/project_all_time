using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEditor.TestTools.TestRunner.Api;
using UnityEngine;

namespace ProjectAllTime.QA
{
    internal static class M1308Editor
    {
        private const string Scene = "Assets/_Project/Scenes/VN_Main.unity";
        private const string Company = "ProjectAllTime_M13_08A_QA";

        public static void Build()
        {
            var output = Environment.GetEnvironmentVariable("M1308_BUILD");
            var product = Environment.GetEnvironmentVariable("M1308_PRODUCT");
            if (output == null || !ValidProduct(product) || Directory.Exists(output))
                throw new InvalidOperationException("A new QA build path and unique product are required.");
            if (!EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => s.path).SequenceEqual(new[] { Scene }))
                throw new InvalidOperationException("Enabled scenes differ from VN_Main.");

            var originalCompany = PlayerSettings.companyName;
            var originalProduct = PlayerSettings.productName;
            try
            {
                PlayerSettings.companyName = Company;
                PlayerSettings.productName = product;
                Directory.CreateDirectory(output);
                var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
                {
                    scenes = new[] { Scene },
                    locationPathName = Path.Combine(output, "M13_08A_QA.exe"),
                    target = BuildTarget.StandaloneWindows64,
                    options = BuildOptions.Development,
                    extraScriptingDefines = new[] { "M13_08A_QA" }
                });
                var summary = report.summary;
                Debug.Log($"[M13-08A] BuildReport {summary.result}; errors={summary.totalErrors}; warnings={summary.totalWarnings}; started={summary.buildStartedAt:o}; ended={summary.buildEndedAt:o}; target={summary.platform}; options={summary.options}; backend={PlayerSettings.GetScriptingBackend(UnityEditor.Build.NamedBuildTarget.Standalone)}; guid={summary.guid}; company={Company}; product={product}; bytes={summary.totalSize}");
                foreach (var message in report.steps.SelectMany(s => s.messages).Where(m => m.type == LogType.Warning || m.type == LogType.Error || m.type == LogType.Exception))
                    Debug.Log("[M13-08A] BuildMessage " + message.type + " " + message.content);
                if (summary.result != BuildResult.Succeeded || summary.totalErrors != 0)
                    throw new InvalidOperationException("QA build failed. See BuildReport in Editor log.");
            }
            finally
            {
                PlayerSettings.companyName = originalCompany;
                PlayerSettings.productName = originalProduct;
                AssetDatabase.SaveAssets();
            }
        }

        public static void Play()
        {
            var product = Environment.GetEnvironmentVariable("M1308_PRODUCT");
            var persistent = Environment.GetEnvironmentVariable("M1308_PERSISTENT");
            var root = Environment.GetEnvironmentVariable("M1308_ROOT");
            var output = Environment.GetEnvironmentVariable("M1308_OUTPUT");
            var mode = Environment.GetEnvironmentVariable("M1308_MODE");
            if (!ValidProduct(product) || PlayerSettings.companyName != Company || PlayerSettings.productName != product ||
                persistent == null || !string.Equals(Path.GetFullPath(Application.persistentDataPath), Path.GetFullPath(persistent), StringComparison.OrdinalIgnoreCase) ||
                root == null || output == null || (mode != "write" && mode != "read") ||
                File.ReadAllText(Path.Combine(output, ".m1308")) != product ||
                Environment.GetEnvironmentVariable("PROJECT_ALL_TIME_TEST_ROOT") != root)
                throw new InvalidOperationException("Editor QA identity, fixture or storage does not match the launcher.");
            EditorSceneManager.OpenScene(Scene);
            EditorApplication.EnterPlaymode();
        }

        public static void DiscoverPlayMode()
        {
            var api = ScriptableObject.CreateInstance<TestRunnerApi>();
            api.RetrieveTestList(TestMode.PlayMode, root =>
            {
                Debug.Log("[M13-08A] Discovered PlayMode cases: " + CountCases(root));
                EditorApplication.Exit(0);
            });
        }

        private static int CountCases(ITestAdaptor test) =>
            test.IsSuite ? test.Children.Sum(CountCases) : 1;

        private static bool ValidProduct(string product) =>
            product != null && product.StartsWith("QA_", StringComparison.Ordinal) &&
            Guid.TryParseExact(product.Substring(3), "N", out _);
    }
}
