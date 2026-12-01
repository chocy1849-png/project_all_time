using System;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using ProjectAllTime.VN.Dialogue;
using ProjectAllTime.VN.Records.UI;
using ProjectAllTime.VN.Records.Gallery.UI;
using ProjectAllTime.VN.Records.Timeline.UI;
using ProjectAllTime.VN.Records.Achievements.UI;

/// <summary>Applies M13 Direction B styling to the existing production Records hierarchy.</summary>
public static class M1305RecordsSceneBuilder
{
    private const string ScenePath = "Assets/_Project/Scenes/VN_Main.unity";
    private static Sprite Sprite(string name) => AssetDatabase.LoadAssetAtPath<Sprite>("Assets/_Project/Art/UI/M13/B_" + name + ".png");
    private static TMP_FontAsset Font(string weight) => AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/_Project/Fonts/Pretendard/Pretendard-" + weight + " SDF.asset");
    private static void Stretch(RectTransform r, Vector2 min, Vector2 max, Vector2 lo, Vector2 hi)
    { r.anchorMin=min; r.anchorMax=max; r.offsetMin=lo; r.offsetMax=hi; }
    private static void Panel(Transform t, string sprite = "inset")
    {
        var image=t.GetComponent<UnityEngine.UI.Image>() ?? t.gameObject.AddComponent<UnityEngine.UI.Image>();
        image.sprite=Sprite(sprite); image.type=UnityEngine.UI.Image.Type.Sliced; image.color=Color.white; image.raycastTarget=t.GetComponent<UnityEngine.UI.Button>()!=null;
    }
    private static void TextStyle(TMP_Text text, float size, string weight = "Regular")
    {
        text.font=Font(weight); text.fontSize=size; text.enableAutoSizing=false;
        text.color=new Color32(237,234,227,255); text.raycastTarget=false;
    }
    private static TMP_Text CreateLabel(Transform parent,string name,string value,float size)
    {
        var found=parent.Find(name); if(found!=null)return found.GetComponent<TMP_Text>();
        var go=new GameObject(name,typeof(RectTransform),typeof(CanvasRenderer),typeof(TextMeshProUGUI));
        go.transform.SetParent(parent,false); var t=go.GetComponent<TMP_Text>(); TextStyle(t,size,"Medium");t.text=value;return t;
    }
    private static void PaneHeading(Transform pane,string label)
    {
        var title=CreateLabel(pane,"M13_PaneHeading",label,15);TextStyle(title,15,"SemiBold");title.text=label;title.color=new Color32(215,184,138,255);
        Stretch((RectTransform)title.transform,new Vector2(0,1),Vector2.one,new Vector2(20,-40),new Vector2(-20,-12));
    }
    private static void StyleButton(UnityEngine.UI.Button button)
    {
        var image=button.GetComponent<UnityEngine.UI.Image>();
        if(image!=null){image.sprite=Sprite("button");image.type=UnityEngine.UI.Image.Type.Sliced;image.color=Color.white;button.targetGraphic=image;}
        var shared=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/_Project/Prefabs/UI/M13/M13_SharedButton.prefab");
        var old=button.transform.Find("M13_Focus");
        if(old==null){var focus=UnityEngine.Object.Instantiate(shared.transform.Find("Focus").gameObject,button.transform,false);focus.name="M13_Focus";old=focus.transform;}
        if (button.GetComponent<LayoutGroup>() != null)
        {
            var ignore = old.GetComponent<LayoutElement>() ?? old.gameObject.AddComponent<LayoutElement>();
            ignore.ignoreLayout = true;
        }
        var state=button.GetComponent<M13SharedControlState>() ?? button.gameObject.AddComponent<M13SharedControlState>();
        var active=button.transform.Find("SelectedIndicator");
        state.Configure(old.gameObject,null);
    }
    private static UnityEngine.UI.Button FilterButton(Transform parent,string name,string label,float x)
    {
        var found=parent.Find(name);
        GameObject go;
        if(found==null){var prefab=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/_Project/Prefabs/UI/M13/M13_SharedButton.prefab");go=(GameObject)PrefabUtility.InstantiatePrefab(prefab,parent);go.name=name;}else go=found.gameObject;
        var r=(RectTransform)go.transform;r.anchorMin=r.anchorMax=new Vector2(0,1);r.pivot=new Vector2(0,1);r.sizeDelta=new Vector2(155,46);r.anchoredPosition=new Vector2(x,-4);
        var text=go.GetComponentInChildren<TMP_Text>(true);TextStyle(text,20,"Medium");text.text=label;
        var state=go.GetComponent<M13SharedControlState>();
        var selected=go.transform.Find("M13_FilterSelected");
        if(selected==null){var g=new GameObject("M13_FilterSelected",typeof(RectTransform),typeof(CanvasRenderer),typeof(UnityEngine.UI.Image));g.transform.SetParent(go.transform,false);g.transform.SetAsFirstSibling();Stretch((RectTransform)g.transform,Vector2.zero,Vector2.one,Vector2.zero,Vector2.zero);var image=g.GetComponent<UnityEngine.UI.Image>();image.sprite=Sprite("selected");image.type=UnityEngine.UI.Image.Type.Sliced;image.raycastTarget=false;selected=g.transform;}
        state.ConfigureSurface(selected.gameObject);return go.GetComponent<UnityEngine.UI.Button>();
    }
    private static UnityEngine.UI.Button SharedButton(Transform parent,string name,string label)
    {
        var found=parent.Find(name); GameObject go;
        if(found==null){var prefab=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/_Project/Prefabs/UI/M13/M13_SharedButton.prefab");go=(GameObject)PrefabUtility.InstantiatePrefab(prefab,parent);go.name=name;}else go=found.gameObject;
        var text=go.GetComponentInChildren<TMP_Text>(true);TextStyle(text,20,"Medium");text.text=label;return go.GetComponent<UnityEngine.UI.Button>();
    }
    private static void EnsureScrollbar(ScrollRect scroll)
    {
        if(scroll==null || !scroll.vertical || scroll.viewport==null)return;
        if(scroll.verticalScrollbar!=null){scroll.verticalScrollbarVisibility=ScrollRect.ScrollbarVisibility.AutoHide;return;}
        var go=new GameObject("M13_VerticalScrollbar",typeof(RectTransform),typeof(CanvasRenderer),typeof(UnityEngine.UI.Image),typeof(Scrollbar));go.transform.SetParent(scroll.transform,false);
        var rect=(RectTransform)go.transform;rect.anchorMin=new Vector2(1,0);rect.anchorMax=Vector2.one;rect.pivot=new Vector2(1,.5f);rect.offsetMin=new Vector2(-16,0);rect.offsetMax=Vector2.zero;
        var background=go.GetComponent<UnityEngine.UI.Image>();background.sprite=Sprite("track");background.type=UnityEngine.UI.Image.Type.Sliced;background.raycastTarget=true;
        var area=new GameObject("SlidingArea",typeof(RectTransform));area.transform.SetParent(go.transform,false);Stretch((RectTransform)area.transform,Vector2.zero,Vector2.one,new Vector2(2,8),new Vector2(-2,-8));
        var handle=new GameObject("Handle",typeof(RectTransform),typeof(CanvasRenderer),typeof(UnityEngine.UI.Image));handle.transform.SetParent(area.transform,false);Stretch((RectTransform)handle.transform,Vector2.zero,Vector2.one,Vector2.zero,Vector2.zero);
        var graphic=handle.GetComponent<UnityEngine.UI.Image>();graphic.sprite=Sprite("handle");graphic.type=UnityEngine.UI.Image.Type.Sliced;graphic.raycastTarget=true;
        var bar=go.GetComponent<Scrollbar>();bar.handleRect=(RectTransform)handle.transform;bar.targetGraphic=graphic;bar.direction=Scrollbar.Direction.BottomToTop;scroll.verticalScrollbar=bar;scroll.verticalScrollbarVisibility=ScrollRect.ScrollbarVisibility.AutoHide;
        var viewport=scroll.viewport;var max=viewport.offsetMax;max.x-=24;viewport.offsetMax=max;
    }
    private static void GenericBadge(Transform parent,float size)
    {
        var existing=parent.Find("M13_GenericBadge");
        var badge=existing!=null?existing.gameObject:new GameObject("M13_GenericBadge",typeof(RectTransform),typeof(CanvasRenderer),typeof(UnityEngine.UI.Image));badge.transform.SetParent(parent,false);badge.transform.SetAsFirstSibling();
        var rect=(RectTransform)badge.transform;rect.anchorMin=rect.anchorMax=new Vector2(0,.5f);rect.pivot=new Vector2(0,.5f);rect.sizeDelta=new Vector2(size,size);rect.anchoredPosition=new Vector2(14,0);
        const string badgePath="Assets/_Project/Art/UI/M13/Records_Shield.png";
        var importer=AssetImporter.GetAtPath(badgePath) as TextureImporter;
        if(importer!=null && importer.textureType!=TextureImporterType.Sprite){importer.textureType=TextureImporterType.Sprite;importer.spriteImportMode=SpriteImportMode.Single;importer.SaveAndReimport();}
        var image=badge.GetComponent<UnityEngine.UI.Image>();image.sprite=AssetDatabase.LoadAssetAtPath<Sprite>(badgePath);image.preserveAspect=true;image.color=new Color32(103,113,101,255);image.raycastTarget=false;
        var glyph=CreateLabel(badge.transform,"Glyph","◆",size*.45f);glyph.alignment=TextAlignmentOptions.Center;glyph.color=new Color32(235,211,169,255);Stretch((RectTransform)glyph.transform,Vector2.zero,Vector2.one,Vector2.zero,Vector2.zero);
    }
    private static void ArchiveBodyScroll(Transform detail)
    {
        var content=detail.Find("DetailRoot/UnlockedContent");var body=content.Find("Body");
        if(body==null)
        {
            var existing=content.Find("M13_BodyScroll");
            if(existing!=null){var so=new SerializedObject(detail.GetComponent<ProjectAllTime.VN.Records.Archive.UI.VNArchiveDetailView>());so.FindProperty("bodyScrollRect").objectReferenceValue=existing.GetComponent<RectTransform>();so.ApplyModifiedPropertiesWithoutUndo();var existingBody=existing.GetComponentInChildren<TMP_Text>(true);if(existingBody!=null)existingBody.alignment=TextAlignmentOptions.TopLeft;}
            return;
        }
        var scrollGo=new GameObject("M13_BodyScroll",typeof(RectTransform),typeof(UnityEngine.UI.Image),typeof(ScrollRect));scrollGo.transform.SetParent(content,false);
        Stretch((RectTransform)scrollGo.transform,Vector2.zero,Vector2.one,new Vector2(12,12),new Vector2(-20,-360));
        var bg=scrollGo.GetComponent<UnityEngine.UI.Image>();bg.color=new Color(0,0,0,0);bg.raycastTarget=true;
        var vp=new GameObject("Viewport",typeof(RectTransform),typeof(RectMask2D));vp.transform.SetParent(scrollGo.transform,false);Stretch((RectTransform)vp.transform,Vector2.zero,Vector2.one,Vector2.zero,Vector2.zero);
        var inner=new GameObject("Content",typeof(RectTransform),typeof(VerticalLayoutGroup),typeof(ContentSizeFitter));inner.transform.SetParent(vp.transform,false);
        var ir=(RectTransform)inner.transform;ir.anchorMin=new Vector2(0,1);ir.anchorMax=Vector2.one;ir.pivot=new Vector2(.5f,1);ir.offsetMin=Vector2.zero;ir.offsetMax=Vector2.zero;
        var layout=inner.GetComponent<VerticalLayoutGroup>();layout.childControlWidth=true;layout.childControlHeight=true;layout.childForceExpandWidth=true;layout.childForceExpandHeight=false;
        inner.GetComponent<ContentSizeFitter>().verticalFit=ContentSizeFitter.FitMode.PreferredSize;body.SetParent(inner.transform,false);
        var text=body.GetComponent<TMP_Text>();text.overflowMode=TextOverflowModes.Overflow;text.enableWordWrapping=true;text.alignment=TextAlignmentOptions.TopLeft;
        var detailSo=new SerializedObject(detail.GetComponent<ProjectAllTime.VN.Records.Archive.UI.VNArchiveDetailView>());detailSo.FindProperty("bodyScrollRect").objectReferenceValue=scrollGo.GetComponent<RectTransform>();detailSo.ApplyModifiedPropertiesWithoutUndo();
        var sr=scrollGo.GetComponent<ScrollRect>();sr.viewport=(RectTransform)vp.transform;sr.content=ir;sr.horizontal=false;sr.vertical=true;sr.scrollSensitivity=35;
    }
    [MenuItem("Tools/M13/Apply Records Direction B")]
    public static void Apply()
    {
        var scene=EditorSceneManager.GetActiveScene(); if(scene.path!=ScenePath)throw new InvalidOperationException("Open VN_Main first.");
        var modal=UnityEngine.Object.FindFirstObjectByType<VNRecordsModal>(FindObjectsInactive.Include);
        if(modal==null)throw new InvalidOperationException("Records modal missing.");
        var root=modal.transform;var panel=root.Find("Panel");if(panel==null)throw new InvalidOperationException("Panel missing.");
        Stretch((RectTransform)panel,new Vector2(.045f,.045f),new Vector2(.955f,.955f),Vector2.zero,Vector2.zero);Panel(panel,"panel");
        var dim=root.Find("Dimmer").GetComponent<UnityEngine.UI.Image>();dim.color=new Color(0.01f,0.025f,0.03f,.97f);dim.raycastTarget=true;
        var header=panel.Find("Header");Stretch((RectTransform)header,new Vector2(0,1),Vector2.one,new Vector2(42,-130),new Vector2(-42,-25));
        var title=header.Find("Title").GetComponent<TMP_Text>();TextStyle(title,38,"SemiBold");title.text="기록 보관함";
        Stretch((RectTransform)title.transform,new Vector2(0,1),Vector2.one,new Vector2(0,-67),new Vector2(-200,-20));
        var brand=CreateLabel(header,"M13_Brand","ALL TIME / MEMORY ARCHIVE",16);brand.color=new Color32(215,185,139,255);Stretch((RectTransform)brand.transform,new Vector2(0,1),Vector2.one,new Vector2(0,-22),new Vector2(-200,0));
        var desc=CreateLabel(header,"M13_Description","지나온 순간과 아직 열리지 않은 이야기를 살펴봅니다.",19);desc.color=new Color32(185,196,194,255);Stretch((RectTransform)desc.transform,new Vector2(0,1),Vector2.one,new Vector2(0,-95),new Vector2(-200,-70));
        var close=header.Find("CloseButton").GetComponent<UnityEngine.UI.Button>();StyleButton(close);TextStyle(close.GetComponentInChildren<TMP_Text>(true),25,"Medium");close.GetComponentInChildren<TMP_Text>(true).text="×";
        var cr=(RectTransform)close.transform;cr.anchorMin=cr.anchorMax=new Vector2(1,.5f);cr.pivot=new Vector2(.5f,.5f);cr.sizeDelta=new Vector2(70,55);cr.anchoredPosition=new Vector2(-35,0);
        var tabs=panel.Find("Tabs");Stretch((RectTransform)tabs,new Vector2(0,1),Vector2.one,new Vector2(42,-207),new Vector2(-42,-145));
        var layout=tabs.GetComponent<HorizontalLayoutGroup>();layout.childControlWidth=true;layout.childForceExpandWidth=true;layout.spacing=12;
        string[] labels={"타임라인","갤러리","아카이브","업적"};string[] icons={"○","▣","▤","◇"};string[] tags={"01 · STORY","02 · CG","03 · LORE","04 · AWARDS"};for(int i=0;i<4;i++){var button=tabs.GetChild(i).GetComponent<UnityEngine.UI.Button>();StyleButton(button);var t=button.GetComponentInChildren<TMP_Text>(true);TextStyle(t,20,"Medium");t.text=labels[i];t.alignment=TextAlignmentOptions.MidlineLeft;Stretch((RectTransform)t.transform,Vector2.zero,Vector2.one,new Vector2(65,0),new Vector2(-95,0));var icon=CreateLabel(button.transform,"M13_TabIcon",icons[i],25);icon.text=icons[i];icon.alignment=TextAlignmentOptions.Center;Stretch((RectTransform)icon.transform,new Vector2(0,0),new Vector2(0,1),new Vector2(15,0),new Vector2(52,0));var tag=CreateLabel(button.transform,"M13_TabTag",tags[i],13);tag.text=tags[i];tag.color=new Color32(151,168,162,255);tag.alignment=TextAlignmentOptions.MidlineRight;Stretch((RectTransform)tag.transform,new Vector2(1,0),Vector2.one,new Vector2(-110,0),new Vector2(-14,0));var indicator=button.transform.Find("SelectedIndicator").GetComponent<UnityEngine.UI.Image>();indicator.sprite=Sprite("selected");indicator.type=UnityEngine.UI.Image.Type.Sliced;indicator.color=Color.white;indicator.raycastTarget=false;Stretch((RectTransform)indicator.transform,Vector2.zero,Vector2.one,Vector2.zero,Vector2.zero);indicator.transform.SetAsFirstSibling();}
        var footer=CreateLabel(panel,"M13_Footer","기록은 진행 상황에 따라 열립니다.",16);footer.color=new Color32(185,196,194,255);Stretch((RectTransform)footer.transform,Vector2.zero,new Vector2(1,0),new Vector2(42,8),new Vector2(-42,36));
        var content=panel.Find("Content");Stretch((RectTransform)content,Vector2.zero,Vector2.one,new Vector2(42,55),new Vector2(-42,-245));
        foreach(var text in content.GetComponentsInChildren<TMP_Text>(true)){TextStyle(text,20);text.overflowMode=TextOverflowModes.Ellipsis;}
        foreach(var button in content.GetComponentsInChildren<UnityEngine.UI.Button>(true))StyleButton(button);
        foreach(var indicator in content.GetComponentsInChildren<UnityEngine.UI.Image>(true))
            if(indicator.name=="SelectedIndicator") indicator.color=new Color32(131,183,173,255);
        var timeline=content.Find("TimelineRoot");
        string[] roots={"TimelineRoot","GalleryRoot","ArchiveRoot","AchievementsRoot"};
        string[] headings={"이야기의 흔적","그림으로 남은 순간","세계와 인물의 기록","남겨진 성취"};
        string[] subtitles={"발견한 장면을 따라 지나온 이야기를 살펴봅니다.","발견한 그림을 모아 다시 감상합니다.","열린 기록을 읽고 세계를 살펴봅니다.","이야기 속에서 남긴 발자취를 확인합니다."};
        for(int i=0;i<roots.Length;i++){
            var section=content.Find(roots[i]);var titleLabel=CreateLabel(section,"M13_SectionHeading",headings[i],26);TextStyle(titleLabel,26,"SemiBold");titleLabel.text=headings[i];
            Stretch((RectTransform)titleLabel.transform,new Vector2(0,1),Vector2.one,new Vector2(0,-39),new Vector2(-20,-3));
            var subtitle=CreateLabel(section,"M13_SectionSubtitle",subtitles[i],17);TextStyle(subtitle,17);subtitle.color=new Color32(183,194,189,255);subtitle.text=subtitles[i];
            Stretch((RectTransform)subtitle.transform,new Vector2(0,1),Vector2.one,new Vector2(0,-69),new Vector2(-20,-42));
        }
        timeline.Find("TimelinePane/GlobalEmptyState/Message").GetComponent<TMP_Text>().text="아직 기록된 장면이 없습니다.";
        timeline.Find("TimelinePane/LockedState/Message").GetComponent<TMP_Text>().text="아직 열리지 않은 이야기입니다.";
        timeline.Find("TimelinePane/EmptyState/Message").GetComponent<TMP_Text>().text="아직 발견한 장면이 없습니다.";
        var chapters=timeline.Find("ChaptersPane");var sequence=timeline.Find("TimelinePane");
        Stretch((RectTransform)chapters,Vector2.zero,new Vector2(.19f,1),Vector2.zero,new Vector2(-8,-80));
        Stretch((RectTransform)sequence,new Vector2(.20f,0),new Vector2(.64f,1),Vector2.zero,new Vector2(-8,-80));Panel(chapters);Panel(sequence);
        PaneHeading(chapters,"CHAPTER INDEX");Stretch((RectTransform)chapters.Find("ChapterScroll"),Vector2.zero,Vector2.one,new Vector2(16,16),new Vector2(-10,-52));
        PaneHeading(sequence,"SCENE SEQUENCE");Stretch((RectTransform)sequence.Find("SelectedChapterTitle"),new Vector2(0,1),Vector2.one,new Vector2(18,-76),new Vector2(-18,-43));Stretch((RectTransform)sequence.Find("SelectedChapterState"),new Vector2(0,1),Vector2.one,new Vector2(18,-108),new Vector2(-18,-78));Stretch((RectTransform)sequence.Find("ContentState"),Vector2.zero,Vector2.one,new Vector2(12,14),new Vector2(-8,-125));
        var selected=timeline.Find("M13_SelectedEntry");if(selected==null){var go=new GameObject("M13_SelectedEntry",typeof(RectTransform));go.transform.SetParent(timeline,false);selected=go.transform;}
        Stretch((RectTransform)selected,new Vector2(.65f,0),Vector2.one,Vector2.zero,new Vector2(0,-80));Panel(selected);
        var selectedHeader=CreateLabel(selected,"Heading","SELECTED MEMORY",16);selectedHeader.text="SELECTED MEMORY";selectedHeader.color=new Color32(215,184,138,255);Stretch((RectTransform)selectedHeader.transform,new Vector2(0,1),Vector2.one,new Vector2(22,-50),new Vector2(-22,-15));
        var hero=selected.Find("M13_NeutralMemory");if(hero==null){var go=new GameObject("M13_NeutralMemory",typeof(RectTransform),typeof(CanvasRenderer),typeof(UnityEngine.UI.Image));go.transform.SetParent(selected,false);hero=go.transform;}
        Stretch((RectTransform)hero,new Vector2(0,1),Vector2.one,new Vector2(22,-270),new Vector2(-22,-65));var heroImage=hero.GetComponent<UnityEngine.UI.Image>();heroImage.color=new Color32(29,40,43,255);heroImage.raycastTarget=false;
        var motif=CreateLabel(hero,"Motif","◇",54);motif.alignment=TextAlignmentOptions.Center;motif.color=new Color32(111,145,137,255);Stretch((RectTransform)motif.transform,Vector2.zero,Vector2.one,Vector2.zero,Vector2.zero);
        var selectedTitle=CreateLabel(selected,"SelectedTitle","선택된 장면 없음",26);Stretch((RectTransform)selectedTitle.transform,new Vector2(0,1),Vector2.one,new Vector2(22,-325),new Vector2(-22,-275));
        var selectedState=CreateLabel(selected,"SelectedState","장면을 선택하면 여기에 표시됩니다.",20);Stretch((RectTransform)selectedState.transform,new Vector2(0,.25f),new Vector2(1,1),new Vector2(22,0),new Vector2(-22,-340));
        var replay=SharedButton(selected,"ReplaySelected","장면 다시 보기");Stretch((RectTransform)replay.transform,new Vector2(0,0),new Vector2(1,0),new Vector2(22,24),new Vector2(-22,80));
        var timelineView=timeline.GetComponent<VNTimelineView>();var timelineSo=new SerializedObject(timelineView);timelineSo.FindProperty("selectedEntryTitleText").objectReferenceValue=selectedTitle;timelineSo.FindProperty("selectedEntryStateText").objectReferenceValue=selectedState;timelineSo.FindProperty("selectedReplayButton").objectReferenceValue=replay;timelineSo.ApplyModifiedPropertiesWithoutUndo();
        var entryTemplate=timeline.Find("Templates/TimelineEntryItemTemplate");var entryImage=entryTemplate.GetComponent<UnityEngine.UI.Image>()??entryTemplate.gameObject.AddComponent<UnityEngine.UI.Image>();entryImage.sprite=Sprite("card");entryImage.type=UnityEngine.UI.Image.Type.Sliced;entryImage.raycastTarget=true;
        var entryButton=entryTemplate.GetComponent<UnityEngine.UI.Button>()??entryTemplate.gameObject.AddComponent<UnityEngine.UI.Button>();entryButton.targetGraphic=entryImage;StyleButton(entryButton);
        entryImage.color=new Color(0,0,0,0);
        var entrySurface=entryTemplate.Find("M13_SelectedSurface");if(entrySurface==null){var surface=new GameObject("M13_SelectedSurface",typeof(RectTransform),typeof(CanvasRenderer),typeof(UnityEngine.UI.Image),typeof(LayoutElement));surface.transform.SetParent(entryTemplate,false);surface.transform.SetAsFirstSibling();Stretch((RectTransform)surface.transform,Vector2.zero,Vector2.one,Vector2.zero,Vector2.zero);surface.GetComponent<LayoutElement>().ignoreLayout=true;var si=surface.GetComponent<UnityEngine.UI.Image>();si.sprite=Sprite("selected");si.type=UnityEngine.UI.Image.Type.Sliced;si.raycastTarget=false;entrySurface=surface.transform;}entryTemplate.GetComponent<M13SharedControlState>().ConfigureSurface(entrySurface.gameObject);
        var gutter=entryTemplate.Find("M13_SequenceGutter");
        if(gutter==null){var go=new GameObject("M13_SequenceGutter",typeof(RectTransform),typeof(LayoutElement));go.transform.SetParent(entryTemplate,false);gutter=go.transform;}
        Stretch((RectTransform)entrySurface,Vector2.zero,Vector2.one,new Vector2(42,0),Vector2.zero);entrySurface.SetAsFirstSibling();gutter.SetSiblingIndex(1);var gutterLayout=gutter.GetComponent<LayoutElement>();gutterLayout.minWidth=42;gutterLayout.preferredWidth=42;gutterLayout.flexibleWidth=0;
        foreach(var segmentName in new[]{"Above","Below"})
        {
            var segment=gutter.Find(segmentName);if(segment==null){var go=new GameObject(segmentName,typeof(RectTransform),typeof(CanvasRenderer),typeof(UnityEngine.UI.Image));go.transform.SetParent(gutter,false);segment=go.transform;}
            var rect=(RectTransform)segment;rect.anchorMin=new Vector2(.5f,segmentName=="Above"?.5f:0);rect.anchorMax=new Vector2(.5f,segmentName=="Above"?1:.5f);rect.sizeDelta=new Vector2(2,12);rect.anchoredPosition=new Vector2(0,segmentName=="Above"?6:-6);
            var graphic=segment.GetComponent<UnityEngine.UI.Image>();graphic.color=new Color32(112,150,142,255);graphic.raycastTarget=false;
        }
        var marker=CreateLabel(gutter,"Marker","●",24);marker.alignment=TextAlignmentOptions.Center;marker.color=new Color32(215,184,138,255);marker.raycastTarget=false;Stretch((RectTransform)marker.transform,Vector2.zero,Vector2.one,Vector2.zero,Vector2.zero);
        var entrySo=new SerializedObject(entryTemplate.GetComponent<VNTimelineEntryItem>());entrySo.FindProperty("selectButton").objectReferenceValue=entryButton;entrySo.FindProperty("selectionOnly").boolValue=true;entrySo.FindProperty("connectorAbove").objectReferenceValue=gutter.Find("Above").gameObject;entrySo.FindProperty("connectorBelow").objectReferenceValue=gutter.Find("Below").gameObject;entrySo.FindProperty("nodeMarker").objectReferenceValue=marker;
        var duplicate=entrySo.FindProperty("completedIndicator").objectReferenceValue as GameObject;if(duplicate!=null)duplicate.SetActive(false);entrySo.FindProperty("completedIndicator").objectReferenceValue=null;entrySo.ApplyModifiedPropertiesWithoutUndo();
        var gallery=content.Find("GalleryRoot");var galleryState=gallery.Find("ContentState");Stretch((RectTransform)galleryState,Vector2.zero,Vector2.one,Vector2.zero,new Vector2(0,-140));
        var all=FilterButton(gallery,"M13_FilterAll","전체",0);var unlocked=FilterButton(gallery,"M13_FilterUnlocked","해금됨",165);var locked=FilterButton(gallery,"M13_FilterLocked","미해금",330);
        foreach(var filter in new[]{all,unlocked,locked}){var rect=(RectTransform)filter.transform;var pos=rect.anchoredPosition;pos.y=-85;rect.anchoredPosition=pos;}
        var galleryGroup=galleryState.GetComponent<CanvasGroup>()??galleryState.gameObject.AddComponent<CanvasGroup>();
        var viewerTransform=gallery.Find("FullscreenViewer");viewerTransform.SetAsLastSibling();
        var viewerDim=viewerTransform.Find("Dimmer").GetComponent<UnityEngine.UI.Image>();viewerDim.sprite=null;viewerDim.color=new Color(0.015f,0.025f,0.03f,.96f);viewerDim.raycastTarget=true;
        var viewerCard=viewerTransform.Find("M13_ViewerCard");if(viewerCard==null){var go=new GameObject("M13_ViewerCard",typeof(RectTransform),typeof(CanvasRenderer),typeof(UnityEngine.UI.Image));go.transform.SetParent(viewerTransform,false);viewerCard=go.transform;}viewerCard.SetSiblingIndex(1);Stretch((RectTransform)viewerCard,new Vector2(.16f,.05f),new Vector2(.84f,.95f),Vector2.zero,Vector2.zero);Panel(viewerCard);
        var fullImage=viewerTransform.Find("FullImage");Stretch((RectTransform)fullImage,new Vector2(.19f,.18f),new Vector2(.81f,.78f),Vector2.zero,Vector2.zero);
        var viewerTitle=viewerTransform.Find("Title").GetComponent<TMP_Text>();TextStyle(viewerTitle,24,"Medium");Stretch((RectTransform)viewerTitle.transform,new Vector2(.19f,.81f),new Vector2(.70f,.91f),Vector2.zero,Vector2.zero);
        var viewerClose=viewerTransform.Find("CloseButton").GetComponent<UnityEngine.UI.Button>();viewerClose.GetComponentInChildren<TMP_Text>(true).text="닫기";Stretch((RectTransform)viewerClose.transform,new Vector2(.70f,.08f),new Vector2(.81f,.15f),Vector2.zero,Vector2.zero);
        var viewer=viewerTransform.GetComponent<VNCGGalleryViewer>();var viewerSo=new SerializedObject(viewer);viewerSo.FindProperty("underlyingContentGroup").objectReferenceValue=galleryGroup;var buttons=viewerSo.FindProperty("underlyingButtons");buttons.arraySize=8;buttons.GetArrayElementAtIndex(0).objectReferenceValue=close;for(int i=0;i<4;i++)buttons.GetArrayElementAtIndex(i+1).objectReferenceValue=tabs.GetChild(i).GetComponent<UnityEngine.UI.Button>();buttons.GetArrayElementAtIndex(5).objectReferenceValue=all;buttons.GetArrayElementAtIndex(6).objectReferenceValue=unlocked;buttons.GetArrayElementAtIndex(7).objectReferenceValue=locked;viewerSo.ApplyModifiedPropertiesWithoutUndo();
        var galleryView=gallery.GetComponent<VNCGGalleryView>();var so=new SerializedObject(galleryView);so.FindProperty("allFilterButton").objectReferenceValue=all;so.FindProperty("unlockedFilterButton").objectReferenceValue=unlocked;so.FindProperty("lockedFilterButton").objectReferenceValue=locked;so.ApplyModifiedPropertiesWithoutUndo();
        var grid=gallery.Find("ContentState/GalleryScroll/Viewport/Content").GetComponent<GridLayoutGroup>();grid.constraint=GridLayoutGroup.Constraint.FixedColumnCount;grid.constraintCount=3;grid.cellSize=new Vector2(525,255);grid.spacing=new Vector2(20,20);grid.childAlignment=TextAnchor.UpperCenter;
        var galleryTemplate=gallery.Find("Templates/GalleryItemTemplate");Panel(galleryTemplate,"card");galleryTemplate.Find("LockedRoot/LockIndicator").GetComponent<TMP_Text>().text="미해금";var titleRect=(RectTransform)galleryTemplate.Find("Title");Stretch(titleRect,new Vector2(0,0),new Vector2(1,0),new Vector2(16,10),new Vector2(-16,52));
        foreach(var n in new[]{"UnlockedRoot","LockedRoot"}){var t=galleryTemplate.Find(n);Stretch((RectTransform)t,Vector2.zero,Vector2.one,new Vector2(12,60),new Vector2(-12,-12));}
        var unlockedWell=galleryTemplate.Find("UnlockedRoot");if(unlockedWell.GetComponent<RectMask2D>()==null)unlockedWell.gameObject.AddComponent<RectMask2D>();var thumb=unlockedWell.Find("Thumbnail");var fit=thumb.GetComponent<AspectRatioFitter>()??thumb.gameObject.AddComponent<AspectRatioFitter>();fit.aspectMode=AspectRatioFitter.AspectMode.EnvelopeParent;fit.aspectRatio=16f/9f;
        var lockedWell=galleryTemplate.Find("LockedRoot");var wellImage=lockedWell.GetComponent<UnityEngine.UI.Image>()??lockedWell.gameObject.AddComponent<UnityEngine.UI.Image>();wellImage.color=new Color32(29,40,43,255);wellImage.raycastTarget=false;
        var lockGlyph=CreateLabel(lockedWell,"M13_LockGlyph","◇",34);lockGlyph.alignment=TextAlignmentOptions.Center;lockGlyph.color=new Color32(185,199,193,255);Stretch((RectTransform)lockGlyph.transform,new Vector2(0,.52f),Vector2.one,Vector2.zero,Vector2.zero);
        Stretch((RectTransform)lockedWell.Find("LockIndicator"),Vector2.zero,new Vector2(1,.52f),Vector2.zero,Vector2.zero);
        var archive=content.Find("ArchiveRoot");Stretch((RectTransform)archive.Find("CategoryPane"),Vector2.zero,new Vector2(.18f,1),Vector2.zero,new Vector2(-10,-80));Stretch((RectTransform)archive.Find("ContentState"),new Vector2(.19f,0),Vector2.one,Vector2.zero,new Vector2(0,-80));Panel(archive.Find("CategoryPane"));Panel(archive.Find("ContentState/EntryPane"));Panel(archive.Find("ContentState/DetailPane"));
        PaneHeading(archive.Find("CategoryPane"),"분류");PaneHeading(archive.Find("ContentState/EntryPane"),"기록 목록");PaneHeading(archive.Find("ContentState/DetailPane"),"ARCHIVE DOCUMENT");
        Stretch((RectTransform)archive.Find("CategoryPane/CategoryScroll"),Vector2.zero,Vector2.one,new Vector2(16,14),new Vector2(-10,-52));
        Stretch((RectTransform)archive.Find("ContentState/EntryPane/EntryScroll"),Vector2.zero,Vector2.one,new Vector2(16,14),new Vector2(-10,-52));
        Stretch((RectTransform)archive.Find("ContentState/DetailPane/ArchiveDetail"),Vector2.zero,Vector2.one,new Vector2(26,20),new Vector2(-26,-52));
        var archiveItem=archive.Find("Templates/ArchiveEntryItemTemplate");var archiveItemSo=new SerializedObject(archiveItem.GetComponent<ProjectAllTime.VN.Records.Archive.UI.VNArchiveEntryItem>());archiveItemSo.FindProperty("lockedTitlePlaceholder").stringValue="미공개 기록";archiveItemSo.ApplyModifiedPropertiesWithoutUndo();
        archiveItem.Find("LockedIndicator").GetComponent<TMP_Text>().text="잠김";archiveItem.Find("UnlockedIndicator").GetComponent<TMP_Text>().text="열림";
        var archiveDetail=archive.Find("ContentState/DetailPane/ArchiveDetail");archiveDetail.Find("DetailRoot/LockedState/Message").GetComponent<TMP_Text>().text="아직 열리지 않은 기록입니다.";ArchiveBodyScroll(archiveDetail);
        var doc=archiveDetail.Find("DetailRoot/UnlockedContent");var docTitle=doc.Find("Title").GetComponent<TMP_Text>();TextStyle(docTitle,29,"SemiBold");Stretch((RectTransform)docTitle.transform,new Vector2(0,1),Vector2.one,new Vector2(8,-63),new Vector2(-12,-4));
        var docSummary=doc.Find("Summary").GetComponent<TMP_Text>();TextStyle(docSummary,19);docSummary.color=new Color32(183,194,189,255);docSummary.enableWordWrapping=true;Stretch((RectTransform)docSummary.transform,new Vector2(0,1),Vector2.one,new Vector2(8,-150),new Vector2(-12,-78));
        var bodyText=doc.Find("M13_BodyScroll/Viewport/Content/Body").GetComponent<TMP_Text>();TextStyle(bodyText,19);bodyText.enableWordWrapping=true;bodyText.lineSpacing=8;
        var achievementRoot=content.Find("AchievementsRoot");var progress=CreateLabel(achievementRoot,"M13_Progress","수집한 업적 0 / 0",20);Stretch((RectTransform)progress.transform,new Vector2(0,1),Vector2.one,new Vector2(12,-125),new Vector2(-12,-80));
        var bar=achievementRoot.Find("M13_ProgressTrack");if(bar==null){var go=new GameObject("M13_ProgressTrack",typeof(RectTransform),typeof(CanvasRenderer),typeof(UnityEngine.UI.Image));go.transform.SetParent(achievementRoot,false);bar=go.transform;}
        Stretch((RectTransform)bar,new Vector2(.4f,1),new Vector2(.72f,1),new Vector2(0,-114),new Vector2(-12,-104));var track=bar.GetComponent<UnityEngine.UI.Image>();track.color=new Color32(52,69,67,255);track.raycastTarget=false;
        var fill=bar.Find("Fill");if(fill==null){var go=new GameObject("Fill",typeof(RectTransform),typeof(CanvasRenderer),typeof(UnityEngine.UI.Image));go.transform.SetParent(bar,false);fill=go.transform;}Stretch((RectTransform)fill,Vector2.zero,Vector2.one,Vector2.zero,Vector2.zero);var fillImage=fill.GetComponent<UnityEngine.UI.Image>();fillImage.type=UnityEngine.UI.Image.Type.Simple;fillImage.color=new Color32(131,183,173,255);fillImage.raycastTarget=false;
        var percent=CreateLabel(achievementRoot,"M13_ProgressPercent","",18);percent.alignment=TextAlignmentOptions.MidlineRight;Stretch((RectTransform)percent.transform,new Vector2(.72f,1),new Vector2(.79f,1),new Vector2(0,-125),new Vector2(0,-85));
        var achView=achievementRoot.GetComponent<VNAchievementsView>();var achSo=new SerializedObject(achView);achSo.FindProperty("progressText").objectReferenceValue=progress;achSo.FindProperty("progressFill").objectReferenceValue=fillImage;achSo.FindProperty("progressPercent").objectReferenceValue=percent;achSo.ApplyModifiedPropertiesWithoutUndo();
        var achievements=achievementRoot.Find("ContentState");Stretch((RectTransform)achievements,Vector2.zero,Vector2.one,Vector2.zero,new Vector2(0,-140));var achScroll=achievements.Find("AchievementScroll");var achDetail=achievements.Find("DetailPane");Stretch((RectTransform)achScroll,Vector2.zero,new Vector2(.75f,1),Vector2.zero,new Vector2(-12,0));Stretch((RectTransform)achDetail,new Vector2(.76f,0),Vector2.one,Vector2.zero,Vector2.zero);Panel(achDetail);
        var itemTemplate=achievementRoot.Find("Templates/AchievementItemTemplate");GenericBadge(itemTemplate,80);
        var cardDescription=CreateLabel(itemTemplate,"M13_Description","",16);cardDescription.color=new Color32(183,194,189,255);cardDescription.alignment=TextAlignmentOptions.TopLeft;Stretch((RectTransform)cardDescription.transform,Vector2.zero,new Vector2(1,.5f),new Vector2(110,20),new Vector2(-135,-5));var itemSo=new SerializedObject(itemTemplate.GetComponent<ProjectAllTime.VN.Records.Achievements.UI.VNAchievementItem>());itemSo.FindProperty("descriptionText").objectReferenceValue=cardDescription;itemSo.ApplyModifiedPropertiesWithoutUndo();
        itemTemplate.Find("LockedIndicator").GetComponent<TMP_Text>().text="미달성";
        itemTemplate.Find("UnlockedIndicator").GetComponent<TMP_Text>().text="달성";
        itemTemplate.Find("SecretLockedIndicator").GetComponent<TMP_Text>().text="비밀";
        Stretch((RectTransform)itemTemplate.Find("Text (TMP)"),new Vector2(0,.5f),Vector2.one,new Vector2(110,0),new Vector2(-135,-22));
        var itemIcon=(RectTransform)itemTemplate.Find("Icon");itemIcon.anchorMin=itemIcon.anchorMax=new Vector2(0,.5f);itemIcon.pivot=new Vector2(0,.5f);itemIcon.sizeDelta=new Vector2(80,80);itemIcon.anchoredPosition=new Vector2(14,0);
        var secret=(RectTransform)itemTemplate.Find("SecretLockedIndicator");secret.anchoredPosition=new Vector2(-12,-65);
        var detailRoot=achDetail.Find("AchievementDetail/DetailRoot");GenericBadge(detailRoot,120);
        PaneHeading(achDetail,"ACHIEVEMENT DETAIL");
        var detailTitle=detailRoot.Find("Title").GetComponent<TMP_Text>();detailTitle.alignment=TextAlignmentOptions.Center;Stretch((RectTransform)detailTitle.transform,new Vector2(0,1),Vector2.one,new Vector2(20,-240),new Vector2(-20,-175));
        var detailDescription=detailRoot.Find("Description").GetComponent<TMP_Text>();detailDescription.alignment=TextAlignmentOptions.Top;Stretch((RectTransform)detailDescription.transform,new Vector2(0,1),Vector2.one,new Vector2(25,-335),new Vector2(-25,-245));
        detailRoot.Find("LockedState").GetComponent<TMP_Text>().text="미달성";detailRoot.Find("UnlockedState").GetComponent<TMP_Text>().text="달성";detailRoot.Find("SecretLockedState").GetComponent<TMP_Text>().text="아직 공개되지 않은 업적";
        var badgeRect=(RectTransform)detailRoot.Find("M13_GenericBadge");badgeRect.anchorMin=badgeRect.anchorMax=new Vector2(.5f,1);badgeRect.pivot=new Vector2(.5f,1);badgeRect.anchoredPosition=new Vector2(0,-50);
        var achContent=achScroll.Find("Viewport/Content");var oldLayout=achContent.GetComponent<VerticalLayoutGroup>();if(oldLayout!=null)UnityEngine.Object.DestroyImmediate(oldLayout);var achGrid=achContent.GetComponent<GridLayoutGroup>()??achContent.gameObject.AddComponent<GridLayoutGroup>();achGrid.constraint=GridLayoutGroup.Constraint.FixedColumnCount;achGrid.constraintCount=2;achGrid.cellSize=new Vector2(565,190);achGrid.spacing=new Vector2(18,18);achGrid.childAlignment=TextAnchor.UpperLeft;
        foreach(var scroll in content.GetComponentsInChildren<ScrollRect>(true))EnsureScrollbar(scroll);
        EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);AssetDatabase.SaveAssets();
    }
}
