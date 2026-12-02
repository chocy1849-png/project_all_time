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
var cases = new (string speaker, string text)[]
{
    ("", "창문 너머로 아침 햇살이 들어왔다."),
    ("진희", "자, 이제 식탁에 앉아."),
    ("준호", "오늘은 뭐 먹어?"),
    ("나래", "저기 있는 거 내 거야."),
    ("", "부엌에서는 고소한 냄새가 났다."),
    ("진희", "먼저 준비한 사람부터 먹자."),
    ("준호", "잠깐만. 나도 같이 먹을래."),
    ("", "식탁 위로 작은 그릇이 놓였다."),
    ("나래", "여기 앉으면 되지?"),
    ("준호", "엄마. 누나가 내 거 뺏어."),
    ("나래", "네 거 아니거든. 아직 아무도 안 먹었거든."),
    ("진희", "싸우는 사람부터 작은 거 준다.")
};
var asm=typeof(UnityEditor.EditorWindow).Assembly;
var view=UnityEditor.EditorWindow.GetWindow(asm.GetType("UnityEditor.GameView"));
var flags=System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.Public|System.Reflection.BindingFlags.NonPublic;
var singleton=typeof(UnityEditor.ScriptableSingleton<>).MakeGenericType(asm.GetType("UnityEditor.GameViewSizes"));
var sizes=singleton.GetProperty("instance").GetValue(null);
var group=sizes.GetType().GetMethod("GetGroup").Invoke(sizes,new[]{System.Enum.Parse(asm.GetType("UnityEditor.GameViewSizeGroupType"),"Standalone")});
void Size(int w,int h) {
    var size=System.Activator.CreateInstance(asm.GetType("UnityEditor.GameViewSize"),new[]{System.Enum.Parse(asm.GetType("UnityEditor.GameViewSizeType"),"FixedResolution"),(object)w,h,"Backlog matrix "+h});
    group.GetType().GetMethod("AddCustomSize").Invoke(group,new[]{size});
    var count=(int)group.GetType().GetMethod("GetTotalCount").Invoke(group,null);
    view.GetType().GetProperty("selectedSizeIndex",flags).SetValue(view,count-1);
    view.Repaint();
}
var scroll = modal.GetComponentInChildren<UnityEngine.UI.ScrollRect>(true);
var modalFields = new UnityEditor.SerializedObject(modal);
var first = (UnityEngine.UI.Button)modalFields.FindProperty("firstButton").objectReferenceValue;
var last = (UnityEngine.UI.Button)modalFields.FindProperty("latestButton").objectReferenceValue;
var back = (UnityEngine.UI.Button)modalFields.FindProperty("returnButton").objectReferenceValue;
var rail = (ProjectAllTime.VN.Dialogue.VNBacklogRail)modalFields.FindProperty("rail").objectReferenceValue;
var storageRoots = new[] { saves.Repository.StorageRoot, new ProjectAllTime.VN.Settings.VNSettingsRepository().StorageRoot,
    new ProjectAllTime.VN.MetaProgress.VNMetaProgressRepository().StorageRoot };
var initialId = session.CurrentLineId;
var initialOccurrence = session.CurrentPresentationOccurrence;
var initialChoice = session.OptionsActive;
var mixed = "길이 검사용 예시 문장입니다. 한글과 English text, 숫자 2026 / 1080, 괄호 및 문장 부호를 함께 사용해도 줄이 어색하게 잘리지 않아야 합니다.\n\n새 문단이 이어지는 경우에도 화자 영역과 스크롤바를 침범하지 않고, 실제 문장 전체가 아래로 자연스럽게 확장되어야 합니다.";
var tall = ("공백 없이 계속 이어지는 긴 화자 이름 LongUnbrokenSpeakerNameLongUnbrokenSpeakerName",
    "시작 — First line p y 2026\n\n" + string.Join("\n\n", Enumerable.Range(1, 25).Select(i =>
    i + ". 한글 English (p, y) / 2026: " + new string('p', 190))) + "\n\n마지막 — End of row");
var samples = cases.Take(9).Concat(new[] {("", mixed)}).Concat(cases.Skip(9)).ToArray();
var jobs = new List<(string state,int width,int height, Action action)>();
void Add(string state, int height, Action action) => jobs.Add((state, height*16/9, height, action));
void Click(UnityEngine.UI.Button button) {
    if (!button.IsInteractable()) throw new InvalidOperationException("Unavailable button: " + button.name);
    var data = new UnityEngine.EventSystems.PointerEventData(eventSystem);
    UnityEngine.EventSystems.ExecuteEvents.Execute(button.gameObject, data, UnityEngine.EventSystems.ExecuteEvents.pointerClickHandler);
}
void ClearFocus() => eventSystem.SetSelectedGameObject(null);
void Open() {
    eventSystem.SetSelectedGameObject(quick.gameObject);
    Click(quick);
    if (!modal.IsOpen || owner.ActiveModal != ProjectAllTime.VN.Dialogue.VNConvenienceModalKind.Backlog)
        throw new InvalidOperationException("Quick control failed to open the production modal.");
}
void Prepare(IEnumerable<(string speaker, string text)> entries, bool dark = false) {
    if (modal.IsOpen) owner.CloseActiveModal();
    var mouse = new UnityEngine.EventSystems.PointerEventData(eventSystem);
    UnityEngine.EventSystems.ExecuteEvents.Execute(first.gameObject, mouse, UnityEngine.EventSystems.ExecuteEvents.pointerExitHandler);
    rail.OnPointerExit(mouse);
    history.ClearSession();
    foreach (var entry in entries)
        append.Invoke(history, new object[] { new ProjectAllTime.VN.Dialogue.VNBacklogEntry("fixture-repeat", entry.speaker, entry.text) });
    if (!presentation.SetBackground(dark ? "bg_family_storage" : "bg_family_kitchen_morning"))
        throw new InvalidOperationException("Production background unavailable.");
    Open();
    ClearFocus();
}
void CloseThroughReturn() {
    Click(back);
    if (modal.IsOpen || eventSystem.currentSelectedGameObject != quick.gameObject ||
        initialId != session.CurrentLineId || initialOccurrence != session.CurrentPresentationOccurrence ||
        initialChoice != session.OptionsActive)
        throw new InvalidOperationException("Closing failed to preserve narrative state and restore quick-control focus.");
}
Add("Gameplay_Closed",900,()=>{ if (!modal.IsOpen) Open(); CloseThroughReturn(); });
Add("Gameplay_Reopened",900,()=>{ Open(); ClearFocus(); });
foreach (var h in new[]{720,900,1080}) {
    Add("Latest",h,()=>Prepare(cases));
    Add("Top",h,()=>{ Click(first); ClearFocus(); });
    Add("Short",h,()=>Prepare(cases.TakeLast(3)));
    Add("Empty",h,()=>Prepare(Array.Empty<(string,string)>()));
    Add("Long",h,()=>Prepare(samples));
    Add("Tall_Top",h,()=>{ Prepare(new[]{tall}); Click(first); ClearFocus(); });
    Add("Tall_Bottom",h,()=>{ Click(last); ClearFocus(); });
}
foreach (var h in new[]{720,900}) {
    Add("Dark",h,()=>Prepare(cases,true));
    Add("Focus",h,()=>{Prepare(cases); eventSystem.SetSelectedGameObject(first.gameObject);});
    Add("Hover",h,()=>{
        Prepare(cases);
        var pointer=new UnityEngine.EventSystems.PointerEventData(eventSystem);
        UnityEngine.EventSystems.ExecuteEvents.Execute(first.gameObject,pointer,UnityEngine.EventSystems.ExecuteEvents.pointerEnterHandler);
        rail.OnPointerEnter(pointer);
    });
    Add("Rail_Drag",h,()=>{
        var rect=(RectTransform)rail.transform;
        var corners=new Vector3[4]; rect.GetWorldCorners(corners);
        var bottom=RectTransformUtility.WorldToScreenPoint(null,corners[0]);
        var top=RectTransformUtility.WorldToScreenPoint(null,corners[2]);
        var x=(bottom.x+top.x)*.5f;
        var thumb=(RectTransform)rail.transform.Find("Thumb");
        var thumbCenter=RectTransformUtility.WorldToScreenPoint(null,thumb.TransformPoint(thumb.rect.center));
        var data=new UnityEngine.EventSystems.PointerEventData(eventSystem){position=new Vector2(x,thumbCenter.y),button=UnityEngine.EventSystems.PointerEventData.InputButton.Left};
        rail.OnPointerDown(data);
        data.position = new Vector2(x,(top.y+bottom.y)*.5f);
        rail.OnDrag(data);
        rail.OnPointerUp(data);
        if (scroll.verticalNormalizedPosition < .3f || scroll.verticalNormalizedPosition > .7f)
            throw new InvalidOperationException("Rail drag did not move to an intermediate point.");
    });
}
Add("Intermediate",900,()=>{
    Prepare(cases);
    var pointer=new UnityEngine.EventSystems.PointerEventData(eventSystem){scrollDelta=new Vector2(0,4)};
    UnityEngine.EventSystems.ExecuteEvents.Execute(scroll.gameObject,pointer,UnityEngine.EventSystems.ExecuteEvents.scrollHandler);
    if (scroll.verticalNormalizedPosition <= .05f || scroll.verticalNormalizedPosition >= .95f)
        throw new InvalidOperationException("Wheel event did not move to an intermediate point.");
});
var outDir = System.IO.Path.Combine(System.IO.Path.GetDirectoryName(root),"hardening-captures");
System.IO.Directory.CreateDirectory(outDir);
var log=System.IO.Path.Combine(outDir,"run.txt");
System.IO.File.WriteAllText(log,"VN_Main production Editor, synthetic EventSystem actions.\n");
float[] Normalize(Vector2 screen) => new[]{screen.x * 1600f / Screen.width, (Screen.height-screen.y)*900f/Screen.height};
Vector2 Pixel(Vector3 world) => RectTransformUtility.WorldToScreenPoint(null, world);
float[] RectGeometry(RectTransform rect) {
    var corners=new Vector3[4]; rect.GetWorldCorners(corners);
    var min=Normalize(Pixel(corners[1])); var max=Normalize(Pixel(corners[3]));
    return new[]{min[0],min[1],max[0]-min[0],max[1]-min[1]};
}
object TextGeometry(TMPro.TMP_Text label) {
    if (label==null || string.IsNullOrEmpty(label.text)) return null;
    label.ForceMeshUpdate();
    var glyphs=label.textInfo.characterInfo.Take(label.textInfo.characterCount).Where(c=>c.isVisible).ToArray();
    if (glyphs.Length==0) return null;
    var origins=glyphs.Select(c=>Normalize(Pixel(label.transform.TransformPoint(c.topLeft)))).ToArray();
    var ends=glyphs.Select(c=>Normalize(Pixel(label.transform.TransformPoint(c.bottomRight)))).ToArray();
    var glyphMismatch = glyphs.Any(ch => ch.index < label.text.Length && ch.character != label.text[ch.index]);
    if (glyphMismatch) throw new InvalidOperationException("Glyph substitution in " + label.name + ": " + label.text);
    return new { font=label.font.name, size=label.fontSize / 1.2f, glyphs=glyphs.Length,
        lines=label.textInfo.lineCount, original=label.text,
        baselines=label.textInfo.lineInfo.Take(label.textInfo.lineCount)
            .Select(l=>Normalize(Pixel(label.transform.TransformPoint(new Vector3(0,l.baseline,0))))[1]).ToArray(),
        bounds=new[]{origins.Min(x=>x[0]),origins.Min(x=>x[1]),ends.Max(x=>x[0]),ends.Max(x=>x[1])} };
}
var index=0;
var phase=0;
var waitFrame=0;
var currentSize=900;
var started=UnityEditor.EditorApplication.timeSinceStartup;
UnityEditor.EditorApplication.CallbackFunction step=null;
step=()=>{
    try {
        if (!UnityEditor.EditorApplication.isPlaying || UnityEditor.EditorApplication.timeSinceStartup-started>180)
            throw new InvalidOperationException("Timed out at capture " + index);
        if (index>=jobs.Count) {
            System.IO.File.AppendAllText(log,"DONE\n");
            UnityEditor.EditorApplication.update-=step;
            return;
        }
        var item=jobs[index];
        if (phase==0) {
            if (currentSize!=item.height) { Size(item.width,item.height); currentSize=item.height; }
            waitFrame=Time.frameCount+4;
            phase=1;
            return;
        }
        if (Time.frameCount<waitFrame || Screen.width!=item.width || Screen.height!=item.height) { view.Repaint(); return; }
        if (phase==1) {
            item.action();
            waitFrame=Time.frameCount+5;
            phase=2;
            return;
        }
        var stem=item.state+"_"+item.height;
        var png=System.IO.Path.Combine(outDir,stem+".png");
        if (phase==2) {
            Canvas.ForceUpdateCanvases();
            var geometry=modal.GetComponentsInChildren<RectTransform>(true).Where(r=>r.gameObject.activeInHierarchy ||
                r == rail.transform || r.parent == rail.transform).Select(rect=>{
                string Part(Transform node) => node.name + (node.parent==scroll.content ? "#"+node.GetSiblingIndex() : "");
                var path=Part(rect);
                for(var node=rect.parent;node!=null && node!=modal.transform;node=node.parent) path=Part(node)+"/"+path;

                var image=rect.GetComponent<UnityEngine.UI.Image>();
                var select=rect.GetComponent<UnityEngine.UI.Selectable>();
                return new {path, bounds=RectGeometry(rect), active=rect.gameObject.activeInHierarchy,
                    color=image==null ? null : ColorUtility.ToHtmlStringRGBA(image.color), raycast=image?.raycastTarget,
                    eligible=select?.IsInteractable(), text=TextGeometry(rect.GetComponent<TMPro.TMP_Text>())};
            }).ToArray();
            var result=new { scene=scene.path, source="Editor Game View", size=new[]{Screen.width,Screen.height},
                state=item.state, open=modal.IsOpen, history.Count, session.CurrentLineId, session.CurrentPresentationOccurrence,
                scroll=scroll.verticalNormalizedPosition, background=presentation.CurrentBackgroundId,
                focus=eventSystem.currentSelectedGameObject?.name, storageRoots, frame=Time.frameCount, geometry };
            System.IO.File.WriteAllText(System.IO.Path.Combine(outDir,stem+".json"),Newtonsoft.Json.JsonConvert.SerializeObject(result,Newtonsoft.Json.Formatting.Indented));
            ScreenCapture.CaptureScreenshot(png);
            waitFrame=Time.frameCount+4;
            phase=3;
            return;
        }
        if (!System.IO.File.Exists(png)) return;
        System.IO.File.AppendAllText(log,stem+" "+Time.frameCount+"\n");
        phase=0;
        index++;
    } catch (Exception exception) {
        System.IO.File.AppendAllText(log,"FAIL "+exception+"\n");
        UnityEditor.EditorApplication.update-=step;
    }
};
UnityEditor.EditorApplication.update+=step;
return outDir;
