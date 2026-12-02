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
var drag = modal.GetComponentInChildren<UnityEngine.UI.ScrollRect>(true);
var fields = new UnityEditor.SerializedObject(modal);
var reading = (UnityEngine.UI.Selectable)fields.FindProperty("readingArea").objectReferenceValue;
var first = (UnityEngine.UI.Button)fields.FindProperty("firstButton").objectReferenceValue;
var close = (UnityEngine.UI.Button)fields.FindProperty("closeButton").objectReferenceValue;
var returns = (UnityEngine.UI.Button)fields.FindProperty("returnButton").objectReferenceValue;
var state = session.CurrentPresentationOccurrence;
var line = session.CurrentLineId;
var choice = session.OptionsActive;
var input = UnityEngine.InputSystem.InputSystem.AddDevice<UnityEngine.InputSystem.Keyboard>();
var report = new List<string>();
var log = System.IO.Path.Combine(System.IO.Path.GetDirectoryName(root),"input-candidate.txt");
System.IO.File.WriteAllText(log, "Input System keyboard injection and EventSystem pointer dispatch.\n");
void Require(bool condition, string detail) {
    if (!condition) throw new InvalidOperationException(detail);
    report.Add(detail);
    System.IO.File.AppendAllText(log, "PASS " + detail + "\n");
}
void Click(UnityEngine.UI.Button button) {
    UnityEngine.EventSystems.ExecuteEvents.Execute(button.gameObject,
        new UnityEngine.EventSystems.PointerEventData(eventSystem), UnityEngine.EventSystems.ExecuteEvents.pointerClickHandler);
}
void IsSameLine() => Require(line == session.CurrentLineId && state == session.CurrentPresentationOccurrence &&
    choice == session.OptionsActive, "Underlying dialogue occurrence, line and choice flag preserved");
void Open() {
    eventSystem.SetSelectedGameObject(quick.gameObject);
    Click(quick);
    Require(modal.IsOpen && owner.ActiveModal == ProjectAllTime.VN.Dialogue.VNConvenienceModalKind.Backlog &&
        Mathf.Abs(drag.verticalNormalizedPosition)<.002f && eventSystem.currentSelectedGameObject == reading.gameObject,
        "Quick Control acquired Backlog, focused viewport, and opened at latest");
}
void Queue(params UnityEngine.InputSystem.Key[] keys) =>
    UnityEngine.InputSystem.InputSystem.QueueStateEvent(input, new UnityEngine.InputSystem.LowLevel.KeyboardState(keys));
if (modal.IsOpen) owner.CloseActiveModal();
Open();
var gate = UnityEngine.Object.FindFirstObjectByType<ProjectAllTime.VN.Dialogue.VNInteractionGate>();
Require(gate.IsBlockingModalActive && !owner.TryOpenSettings() && !owner.TryOpenRecords(),
    "Modal shield owned input and rejected Settings and Records");
var next = (UnityEngine.UI.Button)new UnityEditor.SerializedObject(bar).FindProperty("nextButton").objectReferenceValue;
Click(next);
IsSameLine();
var quickFields=new UnityEditor.SerializedObject(bar);
var convenience=UnityEngine.Object.FindFirstObjectByType<ProjectAllTime.VN.Dialogue.VNConvenienceController>();
var autoFlag=convenience.IsAutoEnabled;
var skipFlag=convenience.IsSkipEnabled;
foreach(var fieldName in new[]{"saveButton","loadButton","autoButton","skipButton"})
    Click((UnityEngine.UI.Button)quickFields.FindProperty(fieldName).objectReferenceValue);
Require(!saves.IsModalOpen && autoFlag==convenience.IsAutoEnabled && skipFlag==convenience.IsSkipEnabled,
    "Underlying quick Save, Load, Auto and Skip were blocked");
var actions = new (UnityEngine.InputSystem.Key key,Action action)[]
{
 (UnityEngine.InputSystem.Key.PageUp,()=>Require(drag.verticalNormalizedPosition>.2f,"PageUp scrolled focused viewport")),
 (UnityEngine.InputSystem.Key.PageDown,()=>Require(drag.verticalNormalizedPosition<.05f,"PageDown scrolled back toward latest")),
 (UnityEngine.InputSystem.Key.Home,()=>Require(drag.verticalNormalizedPosition>.99f,"Home reached first")),
 (UnityEngine.InputSystem.Key.End,()=>Require(drag.verticalNormalizedPosition<.01f,"End reached latest")),
 (UnityEngine.InputSystem.Key.Tab,()=>Require(eventSystem.currentSelectedGameObject.GetComponent<ProjectAllTime.VN.Dialogue.VNBacklogRail>()!=null,"Tab moved focus to scroll rail")),
 (UnityEngine.InputSystem.Key.LeftShift,()=>Require(eventSystem.currentSelectedGameObject == reading.gameObject,
    "Shift+Tab moved focus back to the reading viewport")),
 (UnityEngine.InputSystem.Key.Tab,()=>Require(eventSystem.currentSelectedGameObject.GetComponent<ProjectAllTime.VN.Dialogue.VNBacklogRail>()!=null,
    "Tab returned focus to the scroll rail")),
 (UnityEngine.InputSystem.Key.UpArrow,()=>{
    Require(drag.verticalNormalizedPosition>.05f,"Up on rail scrolled without leaving rail");
    first.Select();
 }),
 (UnityEngine.InputSystem.Key.Enter,()=>Require(drag.verticalNormalizedPosition>.99f && modal.IsOpen &&
    eventSystem.currentSelectedGameObject == reading.gameObject,"Enter submitted the focused First control and repaired focus")),
 (UnityEngine.InputSystem.Key.Escape,()=>{
    Require(!modal.IsOpen && eventSystem.currentSelectedGameObject==quick.gameObject,"Escape released ownership and restored Quick Control focus");
    IsSameLine();
    Open(); first.Select(); Click(first);
    Require(drag.verticalNormalizedPosition>.99f && eventSystem.currentSelectedGameObject == reading.gameObject,"First jumped and repaired in-modal focus");
    Click(close);
    Require(!modal.IsOpen && eventSystem.currentSelectedGameObject==quick.gameObject,"X released ownership and restored focus");
    Open(); Click(returns);
    Require(!modal.IsOpen && eventSystem.currentSelectedGameObject==quick.gameObject,"Return released ownership and restored focus");
    IsSameLine();
 })
};
var stepNo=0; var phase=0; var wait=Time.frameCount+3;
var begin=UnityEditor.EditorApplication.timeSinceStartup;
UnityEditor.EditorApplication.CallbackFunction update=null;
update=()=>{
  try {
    if (!UnityEditor.EditorApplication.isPlaying || UnityEditor.EditorApplication.timeSinceStartup-begin>50)
        throw new InvalidOperationException("Input test timed out");
    if (Time.frameCount<wait) return;
    if (stepNo==actions.Length) {
        UnityEngine.InputSystem.InputSystem.RemoveDevice(input);
        UnityEditor.EditorApplication.update-=update;
        System.IO.File.AppendAllText(log,"DONE\n");
        return;
    }
    var step=actions[stepNo];
    if(phase==0) { if (step.key==UnityEngine.InputSystem.Key.LeftShift) Queue(step.key,UnityEngine.InputSystem.Key.Tab); else Queue(step.key); phase=1; }
    else { step.action(); Queue(); stepNo++; phase=0; }
    wait=Time.frameCount+3;
  } catch(Exception e) {
    UnityEngine.InputSystem.InputSystem.RemoveDevice(input);
    UnityEditor.EditorApplication.update-=update;
    System.IO.File.AppendAllText(log,"FAIL "+e+"\n");
  }
};
UnityEditor.EditorApplication.update+=update;
return log;
