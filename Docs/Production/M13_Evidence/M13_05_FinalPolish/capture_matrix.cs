if (!Application.dataPath.Contains("m1305_final_parity_validation") || !UnityEditor.EditorApplication.isPlaying)
    throw new InvalidOperationException("An isolated running project is required.");
var modal=UnityEngine.Object.FindFirstObjectByType<ProjectAllTime.VN.Records.UI.VNRecordsModal>(FindObjectsInactive.Include);
var progress=UnityEngine.Object.FindFirstObjectByType<ProjectAllTime.VN.MetaProgress.VNMetaProgressRuntimeBootstrap>().MetaProgressService;
var repo=UnityEngine.Object.FindFirstObjectByType<ProjectAllTime.VN.SaveLoad.VNSaveLoadController>().Repository;
if (repo==null || !repo.StorageRoot.Contains("isolated-progress")) throw new InvalidOperationException("Repository isolation missing");
Application.runInBackground=true;
void Seed() {
progress.TryUnlockChapter("prologue_part_01");
foreach (var id in new[]{"line:prologue_s001_001","line:prologue_s001_042","line:prologue_s002_001","line:prologue_s002_042","line:prologue_s003_001"}) progress.TryRecordReadLine(id);
foreach (var id in new[]{"cg_worn_child_shoe","cg_beach_photo_sea","cg_present_table_glimpse"}) progress.TryUnlockCG(id);
foreach (var id in new[]{"rope","awakening_exhaustion","era_immersion"}) progress.TryUnlockArchiveEntry(id);
foreach (var id in new[]{"first_steps","first_memory"}) progress.TryUnlockAchievement(id);
}
var outDir=System.IO.Path.Combine(Application.dataPath,"../Temp/parity-matrix-polish-release");
System.IO.Directory.CreateDirectory(outDir);
var log=System.IO.Path.Combine(outDir,"run.txt");
System.IO.File.WriteAllText(log,"Records matrix started\n");
var tabs=modal.transform.Find("Panel/Content");
var archive=tabs.Find("ArchiveRoot");
var gallery=tabs.Find("GalleryRoot");
var ach=tabs.Find("AchievementsRoot");
void Open(ProjectAllTime.VN.Records.UI.VNRecordsTab tab) {
    if (!modal.TryOpen() || !modal.TrySelectTab(tab)) throw new InvalidOperationException(tab.ToString());
}
void Click(Transform root, string name, int index) {
    var buttons=root.GetComponentsInChildren<UnityEngine.UI.Button>().Where(b=>b.name==name+"(Clone)" && b.isActiveAndEnabled).ToArray();
    if (!buttons[index].IsInteractable()) throw new InvalidOperationException(buttons[index].name);
    UnityEngine.EventSystems.EventSystem.current.SetSelectedGameObject(buttons[index].gameObject);
    buttons[index].onClick.Invoke();
}
var t=ProjectAllTime.VN.Records.UI.VNRecordsTab.Timeline;
var g=ProjectAllTime.VN.Records.UI.VNRecordsTab.Gallery;
var a=ProjectAllTime.VN.Records.UI.VNRecordsTab.Archive;
var h=ProjectAllTime.VN.Records.UI.VNRecordsTab.Achievements;
var cases=new List<(string name,int width,int height,Action setup)>();
void Add(string name,int width,int height,Action setup)=>cases.Add((name,width,height,setup));
Add("Achievements_ZeroProgress",1600,900,()=>{Open(h);});
foreach (var height in new[]{720,900,1080}) {
    var width=height*16/9;
    Add("Timeline",width,height,()=>{if (height==720) Seed(); Open(t);});
    Add("Gallery",width,height,()=>{Open(g);gallery.Find("M13_FilterAll").GetComponent<UnityEngine.UI.Button>().onClick.Invoke();});
    Add("Gallery_Viewer",width,height,()=>{Click(gallery,"GalleryItemTemplate",0);});
    Add("Archive",width,height,()=>{
        if (!modal.TryDismissNested()) throw new InvalidOperationException("Nested viewer did not close");
        var selected=UnityEngine.EventSystems.EventSystem.current.currentSelectedGameObject;
        if (selected==null || !selected.name.StartsWith("GalleryItemTemplate")) throw new InvalidOperationException("Source focus not restored");
        Open(a);
        Click(archive,"ArchiveCategoryItemTemplate",1);
        Click(archive,"ArchiveEntryItemTemplate",0);
    });
    Add("Achievements",width,height,()=>{ Open(h); Click(ach,"AchievementItemTemplate",0); });
}
Add("Timeline_Discovered",1600,900,()=>{Open(t);Click(tabs.Find("TimelineRoot"),"TimelineEntryItemTemplate",2);});
Add("Archive_People",1600,900,()=>{Open(a);Click(archive,"ArchiveCategoryItemTemplate",0);Click(archive,"ArchiveEntryItemTemplate",0);});
Add("Archive_Locked",1600,900,()=>{Open(a);Click(archive,"ArchiveCategoryItemTemplate",1);Click(archive,"ArchiveEntryItemTemplate",2); var rows=archive.GetComponentsInChildren<UnityEngine.UI.Button>().Where(b=>b.name=="ArchiveEntryItemTemplate(Clone)").ToArray(); UnityEngine.EventSystems.EventSystem.current.SetSelectedGameObject(rows[2].gameObject);});
Add("Achievement_Secret",1600,900,()=>{Open(h);Click(ach,"AchievementItemTemplate",3);});
Add("Gallery_Unlocked",1600,900,()=>{Open(g);gallery.Find("M13_FilterUnlocked").GetComponent<UnityEngine.UI.Button>().onClick.Invoke();});
Add("Gallery_Locked",1600,900,()=>{gallery.Find("M13_FilterLocked").GetComponent<UnityEngine.UI.Button>().onClick.Invoke();});
Add("Gallery_Zero",1600,900,()=>{
    foreach (var id in new[]{"cg_beach_photo_child","cg_returned_bag_contents","cg_unused_new_shoe"}) progress.TryUnlockCG(id);
    gallery.GetComponent<ProjectAllTime.VN.Records.Gallery.UI.VNCGGalleryView>().Refresh();
});
IEnumerable<UnityEngine.UI.Button> timelineRows()=>tabs.Find("TimelineRoot").GetComponentsInChildren<UnityEngine.UI.Button>().Where(b=>b.name=="TimelineChapterItemTemplate(Clone)");
foreach(var height in new[]{720,900,1080}){
    var width=height*16/9;
    Add("Archive_CategoryFocus",width,height,()=>{Open(a);Click(archive,"ArchiveCategoryItemTemplate",1);});
    Add("Archive_Locked_Focus",width,height,()=>{Click(archive,"ArchiveEntryItemTemplate",2); var rows=archive.GetComponentsInChildren<UnityEngine.UI.Button>().Where(b=>b.name=="ArchiveEntryItemTemplate(Clone)").ToArray(); UnityEngine.EventSystems.EventSystem.current.SetSelectedGameObject(rows[2].gameObject);});
    Add("Timeline_ChapterFocus",width,height,()=>{Open(t);var row=timelineRows().First(); UnityEngine.EventSystems.EventSystem.current.SetSelectedGameObject(row.gameObject);});
}
var detail=archive.GetComponentInChildren<ProjectAllTime.VN.Records.Archive.UI.VNArchiveDetailView>(true);
var privateFields=System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic;
var scroll=detail.transform.Find("DetailRoot/UnlockedContent/M13_BodyScroll").GetComponent<UnityEngine.UI.ScrollRect>();
void LongDoc() {
    Open(a);
    Click(archive,"ArchiveCategoryItemTemplate",1);
    var body="문서 시작 — First line\n\n"+string.Join("\n\n",Enumerable.Range(1,47).Select(i=>i+". 한글과 Latin 글자가 함께 있을 때 줄바꿈과 스크롤 위치를 확인하는 문장입니다."))+"\n\n마지막 줄 — End of document";
    var summary="요약 첫 줄 — First summary line\n요약 다음 줄 — Second summary line";
    var projection=(ProjectAllTime.VN.Records.Archive.VNArchiveEntryProjection)Activator.CreateInstance(
        typeof(ProjectAllTime.VN.Records.Archive.VNArchiveEntryProjection),privateFields,null,
        new object[]{"fixture_long","care","두 줄로 표시되는 긴 제목 확인 Mixed Korean and Latin",summary,body,null,0,true},null);
    if (!detail.Bind(projection,out var diagnostic)) throw new InvalidOperationException(diagnostic);
}
Add("Fixture_ArchiveLong_Top",1600,900,LongDoc);
Add("Fixture_ArchiveLong_Wheel",1600,900,()=>{
    if (scroll.content.rect.height<scroll.viewport.rect.height+500) throw new InvalidOperationException("Long document did not overflow");
    var ev=new UnityEngine.EventSystems.PointerEventData(UnityEngine.EventSystems.EventSystem.current){scrollDelta=new Vector2(0,-4)};
    UnityEngine.EventSystems.ExecuteEvents.Execute(scroll.gameObject,ev,UnityEngine.EventSystems.ExecuteEvents.scrollHandler);
});
Add("Fixture_ArchiveLong_Middle",1600,900,()=>{
    if (scroll.verticalNormalizedPosition>=.99f) throw new InvalidOperationException("Wheel handler did not move document");
    scroll.verticalNormalizedPosition=.5f;
});
Add("Fixture_ArchiveLong_Bottom",1600,900,()=>{scroll.verticalNormalizedPosition=0;});
Add("Archive_DocumentSwitch",1600,900,()=>{
    Click(archive,"ArchiveEntryItemTemplate",1);
    if (Mathf.Abs(scroll.content.anchoredPosition.y)>1) throw new InvalidOperationException("Document switch did not reset scroll to its top anchor");
});
Add("Fixture_ArchiveLong_Top",1280,720,LongDoc);
Add("Fixture_ArchiveLong_Bottom",1280,720,()=>{scroll.verticalNormalizedPosition=0;});
var timeline=tabs.Find("TimelineRoot").GetComponent<ProjectAllTime.VN.Records.Timeline.UI.VNTimelineView>();
var runtimeField=timeline.GetType().GetField("runtime",privateFields);
var realRuntime=runtimeField.GetValue(timeline);
var fixtureCatalog=ScriptableObject.CreateInstance<ProjectAllTime.VN.Records.Timeline.VNTimelineCatalog>();
var definitions=new List<ProjectAllTime.VN.Records.Timeline.VNTimelineChapterDefinition>{
    new ProjectAllTime.VN.Records.Timeline.VNTimelineChapterDefinition("fixture_locked","잠긴 장",0,true),
    new ProjectAllTime.VN.Records.Timeline.VNTimelineChapterDefinition("fixture_empty","아직 발견한 장면이 없는 긴 제목의 장 Empty chapter sample",1)};
for (int i=2;i<8;i++) definitions.Add(new ProjectAllTime.VN.Records.Timeline.VNTimelineChapterDefinition("fixture_chapter"+i,"기록 확인용 추가 장 "+i,i,true));
fixtureCatalog.GetType().GetField("chapters",privateFields).SetValue(fixtureCatalog,definitions);
var fixtureTimeline=new ProjectAllTime.VN.Records.Timeline.VNTimelineRuntime(fixtureCatalog,
    new ProjectAllTime.VN.Records.Timeline.VNTimelineService(fixtureCatalog,progress),progress);
Add("Fixture_Timeline_Locked",1600,900,()=>{
    Open(t);runtimeField.SetValue(timeline,fixtureTimeline);progress.TryUnlockChapter("fixture_empty");
    if (!timeline.Refresh()) throw new InvalidOperationException(timeline.LastDiagnostic);
    timeline.TrySelectChapter("fixture_locked");
});
Add("Fixture_Timeline_Empty",1600,900,()=>{timeline.TrySelectChapter("fixture_empty");});
Add("Fixture_Timeline_Empty",1280,720,()=>{timeline.TrySelectChapter("fixture_empty");});
Add("Fixture_Timeline_Locked",1280,720,()=>{timeline.TrySelectChapter("fixture_locked");});
foreach(var height in new[]{720,900}){
    var width=height*16/9;
    var rail=tabs.Find("TimelineRoot").Find("ChaptersPane/ChapterScroll").GetComponent<UnityEngine.UI.ScrollRect>();
    Add("Fixture_Timeline_RailTop",width,height,()=>{
        var es=UnityEngine.EventSystems.EventSystem.current;
        es.SetSelectedGameObject(null);
        rail.verticalNormalizedPosition=1;
        es.SetSelectedGameObject(timelineRows().First().gameObject);
    });
    Add("Fixture_Timeline_RailLastFocus",width,height,()=>{
        UnityEngine.EventSystems.EventSystem.current.SetSelectedGameObject(timelineRows().Last().gameObject);
    });
    Add("Fixture_Timeline_RailBottom",width,height,()=>{rail.verticalNormalizedPosition=0;});
}
Add("Timeline_Focus",1600,900,()=>{
    runtimeField.SetValue(timeline,realRuntime);
    timeline.Refresh();
    var chapter=timeline.GetComponentsInChildren<ProjectAllTime.VN.Records.Timeline.UI.VNTimelineChapterItem>().First(c=>c.name.EndsWith("(Clone)"));
    UnityEngine.EventSystems.EventSystem.current.SetSelectedGameObject(chapter.gameObject);
});
Add("Fixture_Achievement_NormalLocked",1600,900,()=>{
    Open(h);
    var item=ach.GetComponentInChildren<ProjectAllTime.VN.Records.Achievements.UI.VNAchievementDetailView>();
    var projection=(ProjectAllTime.VN.Records.Achievements.VNAchievementProjection)Activator.CreateInstance(
        typeof(ProjectAllTime.VN.Records.Achievements.VNAchievementProjection),privateFields,null,
        new object[]{"fixture_locked_achievement","수집 업적",null,null,0,false},null);
    if (!item.Bind(projection,out var diagnostic)) throw new InvalidOperationException(diagnostic);
});

var asm=typeof(UnityEditor.EditorWindow).Assembly;
var view=UnityEditor.EditorWindow.GetWindow(asm.GetType("UnityEditor.GameView"));
var flags=System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.Public|System.Reflection.BindingFlags.NonPublic;
var singleton=typeof(UnityEditor.ScriptableSingleton<>).MakeGenericType(asm.GetType("UnityEditor.GameViewSizes"));
var sizes=singleton.GetProperty("instance").GetValue(null);
var group=sizes.GetType().GetMethod("GetGroup").Invoke(sizes,new[]{System.Enum.Parse(asm.GetType("UnityEditor.GameViewSizeGroupType"),"Standalone")});
void Size(int w,int h) {
    var size=System.Activator.CreateInstance(asm.GetType("UnityEditor.GameViewSize"),new[]{System.Enum.Parse(asm.GetType("UnityEditor.GameViewSizeType"),"FixedResolution"),(object)w,h,"Records matrix "+h});
    group.GetType().GetMethod("AddCustomSize").Invoke(group,new[]{size});
    var count=(int)group.GetType().GetMethod("GetTotalCount").Invoke(group,null);
    view.GetType().GetProperty("selectedSizeIndex",flags).SetValue(view,count-1);
    view.Repaint();
}
var index=0;
var waitFrame=0;
var phase=0;
var started=UnityEditor.EditorApplication.timeSinceStartup;
var lastW=0;
var lastH=0;
UnityEditor.EditorApplication.CallbackFunction step=null;
step=()=>{
    try {
        if (!UnityEditor.EditorApplication.isPlaying || UnityEditor.EditorApplication.timeSinceStartup-started>105) throw new InvalidOperationException("Capture timed out at "+index);
        if (index>=cases.Count) {
            System.IO.File.AppendAllText(log,"DONE\n");
            UnityEditor.EditorApplication.update-=step;
            return;
        }
        var item=cases[index];
        if (phase==0) {
            if (lastW!=item.width || lastH!=item.height) {Size(item.width,item.height); lastW=item.width; lastH=item.height;}
            item.setup();
            waitFrame=Time.frameCount+5;
            phase=1;
            return;
        }
        if (Time.frameCount<waitFrame || Screen.width!=item.width || Screen.height!=item.height) { view.Repaint(); return;}
        var stem=item.name+"_"+item.height;
        if (phase==1) {
            var canvas=modal.GetComponentInParent<Canvas>(true);
var scaler=canvas.GetComponent<UnityEngine.UI.CanvasScaler>();
Canvas.ForceUpdateCanvases();
foreach(var label in modal.GetComponentsInChildren<TMPro.TMP_Text>()) { label.ForceMeshUpdate(); if (label.textInfo.characterInfo.Take(label.textInfo.characterCount).Any(ch=>ch.character==(char)0x25A1) && !label.text.Contains((char)0x25A1)) throw new InvalidOperationException("Replacement glyph in "+label.name); }
var geometry=modal.GetComponentsInChildren<RectTransform>(false).Where(r=>r.parent!=null && !r.name.Contains("Templates")).Select(rect => {
    var corners=new Vector3[4];
    rect.GetWorldCorners(corners);
    var min=RectTransformUtility.WorldToScreenPoint(null,corners[0]);
    var max=RectTransformUtility.WorldToScreenPoint(null,corners[2]);
    var image=rect.GetComponent<UnityEngine.UI.Image>();
    var text=rect.GetComponent<TMPro.TMP_Text>();
    var layout=rect.GetComponent<UnityEngine.UI.LayoutGroup>();
    var scroll=rect.GetComponent<UnityEngine.UI.ScrollRect>();
    var path=rect.name;
    for (var parent=rect.parent; parent!=null && parent!=modal.transform; parent=parent.parent) path=parent.name+"/"+path;
    return new { path, screenRect=new[] {min.x,Screen.height-max.y,max.x-min.x,max.y-min.y},
        anchorMin=new[]{rect.anchorMin.x,rect.anchorMin.y}, anchorMax=new[]{rect.anchorMax.x,rect.anchorMax.y},
        offsets=new[]{rect.offsetMin.x,rect.offsetMin.y,rect.offsetMax.x,rect.offsetMax.y}, pivot=new[]{rect.pivot.x,rect.pivot.y},
        layout=layout?.GetType().Name, padding=layout==null ? null : new[]{layout.padding.left,layout.padding.right,layout.padding.top,layout.padding.bottom},
        sprite=image != null && image.sprite != null ? image.sprite.name : null, fill=image==null ? null : ColorUtility.ToHtmlStringRGBA(image.color), scrollbar=scroll != null && scroll.verticalScrollbar != null ? scroll.verticalScrollbar.name : null,
        font=text != null && text.font != null ? text.font.name : null, fontSize=text?.fontSize };
}).ToArray();
var result=new { frame=Time.frameCount, screen=new[]{Screen.width,Screen.height}, referenceResolution=new[]{scaler.referenceResolution.x,scaler.referenceResolution.y}, scaler.matchWidthOrHeight, geometry };

            System.IO.File.WriteAllText(System.IO.Path.Combine(outDir,stem+".json"),Newtonsoft.Json.JsonConvert.SerializeObject(result,Newtonsoft.Json.Formatting.Indented));
            ScreenCapture.CaptureScreenshot(System.IO.Path.Combine(outDir,stem+".png"));
            waitFrame=Time.frameCount+4;
            phase=2;
            return;
        }
        if (!System.IO.File.Exists(System.IO.Path.Combine(outDir,stem+".png"))) return;
        System.IO.File.AppendAllText(log,stem+" "+Time.frameCount+"\n");
        index++;phase=0;
    } catch (Exception e) {
        System.IO.File.AppendAllText(log,"FAIL "+e+"\n");
        UnityEditor.EditorApplication.update-=step;
    }
};
UnityEditor.EditorApplication.update+=step;
return outDir;
