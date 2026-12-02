var scene = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
var bar = UnityEngine.Object.FindFirstObjectByType<ProjectAllTime.VN.Dialogue.VNQuickControlBar>(FindObjectsInactive.Include);
var saves = UnityEngine.Object.FindFirstObjectByType<ProjectAllTime.VN.SaveLoad.VNSaveLoadController>(FindObjectsInactive.Include);
var root = Environment.GetEnvironmentVariable("PROJECT_ALL_TIME_TEST_ROOT");
if (scene.path != "Assets/_Project/Scenes/VN_Main.unity" || string.IsNullOrEmpty(root) ||
    saves.Repository == null || !saves.Repository.StorageRoot.StartsWith(root, StringComparison.OrdinalIgnoreCase) ||
    !new ProjectAllTime.VN.Settings.VNSettingsRepository().StorageRoot.StartsWith(root, StringComparison.OrdinalIgnoreCase) ||
    !new ProjectAllTime.VN.MetaProgress.VNMetaProgressRepository().StorageRoot.StartsWith(root, StringComparison.OrdinalIgnoreCase))
    throw new InvalidOperationException("Scene or storage isolation could not be verified.");
Application.runInBackground = true;
var buttons = UnityEngine.Object.FindObjectsByType<UnityEngine.UI.Button>(FindObjectsInactive.Include, FindObjectsSortMode.None);
var modal = UnityEngine.Object.FindFirstObjectByType<ProjectAllTime.VN.Dialogue.VNBacklogModal>();
var owner = UnityEngine.Object.FindFirstObjectByType<ProjectAllTime.VN.Dialogue.VNConvenienceModalController>();
var session = UnityEngine.Object.FindFirstObjectByType<ProjectAllTime.VN.Dialogue.VNDialogueSessionState>();
var presentation = UnityEngine.Object.FindFirstObjectByType<ProjectAllTime.VN.Presentation.VNPresentationController>();
var quick = (UnityEngine.UI.Button)new UnityEditor.SerializedObject(bar).FindProperty("backlogButton").objectReferenceValue;
var eventSystem = UnityEngine.EventSystems.EventSystem.current;
var history = session.Backlog;
var append = history.GetType().GetMethod("Append", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
var scroll=modal.GetComponentInChildren<UnityEngine.UI.ScrollRect>(true);
var result = new List<object>();
var editFields = new UnityEditor.SerializedObject(modal);
var latest = editFields.FindProperty("readingArea") != null;
var legacyName = latest ? "production" : "legacy";
if (modal.IsOpen) owner.CloseActiveModal();
history.ClearSession();
for(var i=0;i<400;i++)
    append.Invoke(history, new object[] { new ProjectAllTime.VN.Dialogue.VNBacklogEntry("perf-repeat",
        i%4==0 ? "" : "진희", $"한글 English / p y 2026. Reading history occurrence {i}.") });
var watch=new System.Diagnostics.Stopwatch();
void Measure(string label,Action action) {
    var bytes=UnityEngine.Profiling.Profiler.GetMonoUsedSizeLong();
    watch.Restart(); action(); watch.Stop();
    result.Add(new {operation=label, milliseconds=watch.Elapsed.TotalMilliseconds,
        managedHeapDeltaBytes=UnityEngine.Profiling.Profiler.GetMonoUsedSizeLong()-bytes});
}
void Open() {
    if (!owner.TryOpenBacklog() || modal.PooledItemCount!=400 || history.Count!=400)
        throw new InvalidOperationException("Open/pool count failed.");
    Canvas.ForceUpdateCanvases();
}
Measure("open or expand existing 12-row pool to 400",Open);
owner.CloseActiveModal();
for(var i=0;i<5;i++) {
    Measure("reopen #"+(i+1), Open);
    owner.CloseActiveModal();
}
Open();
var pointer=new UnityEngine.EventSystems.PointerEventData(eventSystem){scrollDelta=new Vector2(0,1)};
Measure("50 wheel event dispatches and canvas flushes",()=>{
    for(var i=0;i<50;i++) {
        UnityEngine.EventSystems.ExecuteEvents.Execute(scroll.gameObject,pointer,UnityEngine.EventSystems.ExecuteEvents.scrollHandler);
        Canvas.ForceUpdateCanvases();
    }
});
owner.CloseActiveModal();
var file="C:/Dev/project_all_time/Temp/M1306Verification/stress_"+legacyName+".json";
System.IO.File.WriteAllText(file,Newtonsoft.Json.JsonConvert.SerializeObject(
    new {scene=scene.path,source="Editor",rows=400,measurements=result},Newtonsoft.Json.Formatting.Indented));
return file;
