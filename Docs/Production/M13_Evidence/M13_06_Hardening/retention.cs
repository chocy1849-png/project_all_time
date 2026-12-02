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
var sequence = new List<object>();
void Add(int n) {for(int i=0;i<n;i++) append.Invoke(history,new object[]{held[i]});}
void Capture(string phase,int expected,int expectedActive,bool allClean=false) {
    var rows=scroll.content.GetComponentsInChildren<ProjectAllTime.VN.Dialogue.VNBacklogItem>(true);
    var active=rows.Count(row=>row.gameObject.activeInHierarchy);
    var stale=rows.Count(row=>!row.gameObject.activeInHierarchy &&
       row.transform.Find("DialogueText").GetComponent<TMPro.TMP_Text>().text.Length>0);
    if(history.Count!=expected || active!=expectedActive && expectedActive>=0 || stale!=0 ||
        allClean && rows.Any(row=>row.transform.Find("DialogueText").GetComponent<TMPro.TMP_Text>().text.Length>0))
        throw new InvalidOperationException(phase+" had stale text or unexpected rows");
    sequence.Add(new {phase,history=history.Count,active,stale,retained=rows.Length});
}
if(modal.IsOpen) owner.CloseActiveModal();
history.ClearSession(); Add(400); owner.TryOpenBacklog(); Capture("largeOpen",400,-1);
owner.CloseActiveModal(); Capture("largeClosed",400,0,true);
history.ClearSession(); Add(3); owner.TryOpenBacklog(); Capture("shortOpen",3,3);
owner.CloseActiveModal(); Capture("shortClosedCache",3,3);
history.ClearSession(); Capture("closedSessionCleared",0,0,true);
owner.TryOpenBacklog(); Capture("emptyOpen",0,0,true); owner.CloseActiveModal();
append.Invoke(history,new object[]{new ProjectAllTime.VN.Dialogue.VNBacklogEntry("fresh","나래","New session")});
owner.TryOpenBacklog(); Capture("newSessionOpen",1,1); owner.CloseActiveModal();
var file=System.IO.Path.Combine(System.IO.Path.GetDirectoryName(output),"retention.json");
System.IO.File.WriteAllText(file,Newtonsoft.Json.JsonConvert.SerializeObject(sequence,Newtonsoft.Json.Formatting.Indented));
return file;
