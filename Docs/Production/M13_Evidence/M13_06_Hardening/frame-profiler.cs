var scene = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
var bar = UnityEngine.Object.FindFirstObjectByType<ProjectAllTime.VN.Dialogue.VNQuickControlBar>(FindObjectsInactive.Include);
var saves = UnityEngine.Object.FindFirstObjectByType<ProjectAllTime.VN.SaveLoad.VNSaveLoadController>(FindObjectsInactive.Include);
var root = Environment.GetEnvironmentVariable("PROJECT_ALL_TIME_TEST_ROOT"); if (!string.IsNullOrEmpty(root)) root = System.IO.Path.GetFullPath(root);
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

var output = Environment.GetEnvironmentVariable("PROJECT_ALL_TIME_TEST_ROOT");
var scroll = modal.GetComponentInChildren<UnityEngine.UI.ScrollRect>(true);
var cases = new List<object>();
var watch = new System.Diagnostics.Stopwatch();
var pointer = new UnityEngine.EventSystems.PointerEventData(eventSystem){scrollDelta=new Vector2(0,1)};
var held = new List<ProjectAllTime.VN.Dialogue.VNBacklogEntry>();
for (int i=0;i<1001;i++)
{
    var text=i%10==4 ? "시작 START " + string.Join("\n",Enumerable.Repeat("한글 Mixed English (p, y) 2026. A long line with mixed glyphs and wrapping. ", i%97==4?18:3)) + " 끝 END" : $"한글 English (p, y) occurrence {i}.";
    held.Add(new ProjectAllTime.VN.Dialogue.VNBacklogEntry("repeated", i%4==0?"":"진희",text));
}
var rootDir=System.IO.Path.GetDirectoryName(output);
var file=System.IO.Path.Combine(rootDir,"frames-"+System.IO.Path.GetFileName(output)+".json");
var handles = new List<Unity.Profiling.LowLevel.Unsafe.ProfilerRecorderHandle>();
Unity.Profiling.LowLevel.Unsafe.ProfilerRecorderHandle.GetAvailable(handles);
var selected = handles.Select(handle => (handle, descriptor:Unity.Profiling.LowLevel.Unsafe.ProfilerRecorderHandle.GetDescription(handle)))
    .Where(item => item.descriptor.Name == "GC Allocated In Frame" || item.descriptor.Name == "Main Thread" ||
    item.descriptor.Name == "PlayerLoop" || item.descriptor.Name.StartsWith("Canvas.") ||
    item.descriptor.Name.StartsWith("TMP.") || item.descriptor.Name == "UI.Layout").ToArray();
var counters = selected.Select(item => new {name=item.descriptor.Name,unit=item.descriptor.UnitType.ToString(),
    recorder=Unity.Profiling.ProfilerRecorder.StartNew(item.descriptor.Category,item.descriptor.Name,1)}).ToArray();
if (modal.IsOpen) owner.CloseActiveModal();
history.ClearSession();
foreach(var entry in held.Take(400)) append.Invoke(history,new object[]{entry});
var rail=modal.GetComponentInChildren<ProjectAllTime.VN.Dialogue.VNBacklogRail>(true);
var lane=(RectTransform)rail.transform;
var samples=new List<object>();
var start=Time.frameCount+4;
var lastFrame=-1;
var before = Time.realtimeSinceStartupAsDouble;
var nextPhase = "idleClosed";
var mouse=new UnityEngine.EventSystems.PointerEventData(eventSystem){button=UnityEngine.EventSystems.PointerEventData.InputButton.Left,scrollDelta=new Vector2(0,1)};
UnityEditor.EditorApplication.CallbackFunction update=null;
update=()=>{
    try {
        var frame=Time.frameCount;
        if(frame<start || frame==lastFrame)return;
        lastFrame=frame;
        var elapsed=Time.realtimeSinceStartupAsDouble;
        var index=frame-start;
        samples.Add(new {phase=nextPhase,index,frameMilliseconds=1000*(elapsed-before),
            counters=counters.Select(c=>c.recorder.LastValue).ToArray(),rows=modal.PooledItemCount,
            heap=UnityEngine.Profiling.Profiler.GetMonoUsedSizeLong()});
        before=elapsed;
        switch(index){
            case 14: nextPhase="coldOpen"; owner.TryOpenBacklog(); break;
            case 15: nextPhase="settleOpen"; break;
            case 29: nextPhase="wheel"; break;
            case 60:
                nextPhase="drag";
                mouse.position=RectTransformUtility.WorldToScreenPoint(null,lane.TransformPoint(new Vector3(0,lane.rect.yMin+10,0)));
                rail.OnPointerDown(mouse); break;
            case 91: rail.OnPointerUp(mouse); nextPhase="close"; owner.CloseActiveModal(); break;
            case 92: nextPhase="closed"; break;
            case 108: nextPhase="warmOpen"; owner.TryOpenBacklog(); break;
            case 109: owner.CloseActiveModal(); nextPhase="closedAgain"; break;
            case 123:
                System.IO.File.WriteAllText(file,Newtonsoft.Json.JsonConvert.SerializeObject(new {
                    scene=scene.path,width=Screen.width,height=Screen.height,
                    sampledCounters=counters.Select(c=>new {c.name,c.unit,c.recorder.Valid}).ToArray(),samples
                },Newtonsoft.Json.Formatting.Indented));
                UnityEditor.EditorApplication.update-=update;
                foreach(var handle in counters){var recorder=handle.recorder;recorder.Dispose();}
                break;
        }
        if(index>=29 && index<59)
            UnityEngine.EventSystems.ExecuteEvents.Execute(scroll.gameObject,mouse,UnityEngine.EventSystems.ExecuteEvents.scrollHandler);
        if(index>60 && index<91) {
            mouse.position=RectTransformUtility.WorldToScreenPoint(null,lane.TransformPoint(new Vector3(0,
                Mathf.Lerp(lane.rect.yMin+10,lane.rect.yMax-10,(index-60)/30f),0)));
            rail.OnDrag(mouse);
        }
    } catch(Exception error) {
        System.IO.File.WriteAllText(file,error.ToString());
        UnityEditor.EditorApplication.update-=update;
        foreach(var handle in counters){var recorder=handle.recorder;recorder.Dispose();}
    }
};
UnityEditor.EditorApplication.update+=update;
return file;
