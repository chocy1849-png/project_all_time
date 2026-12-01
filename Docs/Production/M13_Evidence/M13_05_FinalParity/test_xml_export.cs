using System;
using System.IO;
using UnityEditor;
using UnityEditor.TestTools.TestRunner.Api;
using UnityEngine;

[InitializeOnLoad]
public sealed class RecordsParityTestExport : ICallbacks
{
    private const string SessionPathKey = "RecordsParity.Run.OutputPath";
    private readonly string path;
    private readonly TestRunnerApi api;

    static RecordsParityTestExport()
    {
        var path = SessionState.GetString(SessionPathKey, "");
        if (!string.IsNullOrEmpty(path)) Register(path);
    }

    private RecordsParityTestExport(string path, TestRunnerApi api)
    {
        this.path = path;
        this.api = api;
    }

    private static TestRunnerApi Register(string path)
    {
        var api = ScriptableObject.CreateInstance<TestRunnerApi>();
        api.RegisterCallbacks(new RecordsParityTestExport(path, api));
        return api;
    }

    public static string Start(string group)
    {
        if (!Application.dataPath.Contains("m1305_final_parity_validation"))
            throw new InvalidOperationException("This export requires the isolated checkout.");
        if (!string.IsNullOrEmpty(SessionState.GetString(SessionPathKey, "")))
            throw new InvalidOperationException("A result export is already registered");
        var path = Path.GetFullPath(Path.Combine(Application.dataPath, "../Temp",
            string.IsNullOrEmpty(group) ? "full_editmode.xml" : "focused_editmode.xml"));
        SessionState.SetString(SessionPathKey, path);
        var api = Register(path);
        var filter = new Filter { testMode = TestMode.EditMode };
        if (!string.IsNullOrEmpty(group)) filter.groupNames = new[] { group };
        api.Execute(new ExecutionSettings(filter));
        return path;
    }

    public void RunStarted(ITestAdaptor testsToRun) { }
    public void TestStarted(ITestAdaptor test) { }
    public void TestFinished(ITestResultAdaptor test) { }
    public void RunFinished(ITestResultAdaptor result)
    {
        TestRunnerApi.SaveResultToFile(result, path);
        SessionState.EraseString(SessionPathKey);
        api.UnregisterCallbacks(this);
    }
}
