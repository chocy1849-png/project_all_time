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
var poolField=modal.GetType().GetField("itemPool",System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic);
void ResetPool() {
    if(modal.IsOpen) owner.CloseActiveModal();
    var pool=(System.Collections.IList)poolField.GetValue(modal);
    foreach(ProjectAllTime.VN.Dialogue.VNBacklogItem row in pool)
        if(row!=null) UnityEngine.Object.DestroyImmediate(row.gameObject);
    pool.Clear();
    var flags=System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic;
    if(modal.GetType().GetField("boundSlots",flags)?.GetValue(modal) is System.Collections.IList slots)
        slots.Clear();
    var measurement=modal.GetType().GetField("measurer",flags);
    if(measurement?.GetValue(modal) is ProjectAllTime.VN.Dialogue.VNBacklogItem spare) {
        UnityEngine.Object.DestroyImmediate(spare.gameObject);
        measurement.SetValue(modal,null);
    }
}
void Add(int start,int end) {
    for(int i=start;i<end;i++) append.Invoke(history,new object[]{held[i]});
}
void Open() {
    if(!owner.TryOpenBacklog()) throw new InvalidOperationException("Quick-control owner could not open Backlog");
    Canvas.ForceUpdateCanvases();
}
void Record(string phase,int count,Action act) {
    var heap=UnityEngine.Profiling.Profiler.GetMonoUsedSizeLong();
    var allocated=GC.GetAllocatedBytesForCurrentThread();
    UnityEngine.Profiling.Profiler.BeginSample("M1306 Hardening "+phase);
    watch.Restart(); act(); watch.Stop();
    UnityEngine.Profiling.Profiler.EndSample();
    cases.Add(new {phase,count,milliseconds=watch.Elapsed.TotalMilliseconds,
      managedHeapDelta=UnityEngine.Profiling.Profiler.GetMonoUsedSizeLong()-heap,
      threadAllocated=GC.GetAllocatedBytesForCurrentThread()-allocated,
      retainedRows=modal.PooledItemCount,activeRows=scroll.content.GetComponentsInChildren<ProjectAllTime.VN.Dialogue.VNBacklogItem>().Length});
}
var file=System.IO.Path.Combine(System.IO.Path.GetDirectoryName(output),"benchmark-"+System.IO.Path.GetFileName(output)+".json");
IEnumerable<Action> Work()
{
    foreach (var n in new[]{12,100,400,1000}) {
        for(int trial=0;trial<5;trial++) {
            yield return () => {
                ResetPool(); history.ClearSession(); Add(0,n); Record("cold",n,Open); owner.CloseActiveModal();
            };
            yield return () => {
                ResetPool(); history.ClearSession(); Add(0,12); Open(); owner.CloseActiveModal();
                Add(12,n); Record("expansion",n,Open); owner.CloseActiveModal();
            };
        }
        for(int trial=0;trial<10;trial++)
            yield return () => {Record("warm",n,Open); owner.CloseActiveModal();};
        yield return () => {
            Add(n,n+1); Record("append",n,Open);
            Record("wheel50",n,()=>{for(int i=0;i<50;i++){UnityEngine.EventSystems.ExecuteEvents.Execute(scroll.gameObject,pointer,UnityEngine.EventSystems.ExecuteEvents.scrollHandler);Canvas.ForceUpdateCanvases();}});
            Record("close",n,()=>owner.CloseActiveModal());
            Record("closedFlush",n,Canvas.ForceUpdateCanvases);
        };
    }
    yield return () => {
        history.ClearSession();Add(0,3); Record("clearToThree",3,Open);owner.CloseActiveModal();
        history.ClearSession();Record("empty",0,Open);owner.CloseActiveModal();
    };
}
var work=Work().GetEnumerator();
UnityEditor.EditorApplication.CallbackFunction update=null;
int frame=Time.frameCount;
update=()=>{
    try {
        if(!UnityEditor.EditorApplication.isPlaying) throw new InvalidOperationException("Play Mode stopped");
        if(Time.frameCount<frame) return;
        frame=Time.frameCount+2;
        if(work.MoveNext()) {work.Current();return;}
        System.IO.File.WriteAllText(file,Newtonsoft.Json.JsonConvert.SerializeObject(new {scene=scene.path,width=Screen.width,height=Screen.height,cases},Newtonsoft.Json.Formatting.Indented));
        UnityEditor.EditorApplication.update-=update;
    } catch(Exception error) {
        System.IO.File.WriteAllText(file,error.ToString());
        UnityEditor.EditorApplication.update-=update;
    }
};
UnityEditor.EditorApplication.update+=update;
return file;
