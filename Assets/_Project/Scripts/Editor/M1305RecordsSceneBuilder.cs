using System;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using ProjectAllTime.VN.Dialogue;
using ProjectAllTime.VN.Records.UI;
using ProjectAllTime.VN.Records.Gallery.UI;
using ProjectAllTime.VN.Records.Archive.UI;
using ProjectAllTime.VN.Records.Timeline.UI;
using ProjectAllTime.VN.Records.Achievements.UI;

/// <summary>Applies M13 Direction B styling to the existing production Records hierarchy.</summary>
public static class M1305RecordsSceneBuilder
{
    private const string ScenePath = "Assets/_Project/Scenes/VN_Main.unity";
    private static Sprite Sprite(string name) => AssetDatabase.LoadAssetAtPath<Sprite>("Assets/_Project/Art/UI/M13/B_" + name + ".png");
    private static TMP_FontAsset Font(string weight) => AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/_Project/Fonts/Pretendard/Pretendard-" + weight + " SDF.asset");
    private static void Stretch(RectTransform r, Vector2 min, Vector2 max, Vector2 lo, Vector2 hi)
    {
        r.anchorMin = min;
        r.anchorMax = max;
        r.sizeDelta = hi - lo;
        r.anchoredPosition = lo + Vector2.Scale(r.sizeDelta, r.pivot);
    }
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
    // Records uses the approved 1600 × 900 stage on the existing 1920 × 1080 canvas.
    private const float DesignToCanvas = 1.2f;
    private static float Units(float value) => value * DesignToCanvas;

    private static void Band(Transform target, float left, float top, float right, float height)
    {
        Stretch((RectTransform)target, new Vector2(0, 1), Vector2.one,
            new Vector2(Units(left), -Units(top + height)), new Vector2(-Units(right), -Units(top)));
    }

    private static void Insets(Transform target, float left, float top, float right, float bottom)
    {
        Stretch((RectTransform)target, Vector2.zero, Vector2.one,
            new Vector2(Units(left), Units(bottom)), new Vector2(-Units(right), -Units(top)));
    }

    private static void Column(Transform target, float left, float width, float top)
    {
        Stretch((RectTransform)target, Vector2.zero, new Vector2(0, 1),
            new Vector2(Units(left), 0), new Vector2(Units(left + width), -Units(top)));
    }

    private static void Role(TMP_Text label, float size, string weight, Color color)
    {
        TextStyle(label, Units(size), weight);
        label.color = color;
        label.margin = Vector4.zero;
        label.alignment = TextAlignmentOptions.MidlineLeft;
    }

    private static readonly Color MainText = new Color32(237, 234, 227, 255);
    private static readonly Color SecondaryText = new Color32(183, 194, 189, 255);
    private static readonly Color CompactText = new Color32(207, 216, 210, 255);
    private static readonly Color Gold = new Color32(215, 184, 138, 255);

    private static void ClearScrollSurfaces(Transform content)
    {
        foreach (var scroll in content.GetComponentsInChildren<ScrollRect>(true))
        {
            if (scroll.viewport == null) continue;
            var mask = scroll.viewport.GetComponent<Mask>();
            if (mask != null) mask.showMaskGraphic = false;
            foreach (var rect in new[] { (RectTransform)scroll.transform, scroll.viewport, scroll.content })
            {
                if (rect == null || !rect.TryGetComponent<UnityEngine.UI.Image>(out var image)) continue;
                image.color = mask != null && rect == scroll.viewport ? Color.white : Color.clear;
            }
            var input = scroll.viewport.Find("InputSurface")?.GetComponent<UnityEngine.UI.Image>();
            if (input != null) input.color = Color.clear;
            if (scroll.verticalScrollbar == null) continue;
            var bar = (RectTransform)scroll.verticalScrollbar.transform;
            Stretch(bar, new Vector2(1, 0), Vector2.one,
                new Vector2(Units(4), 0), new Vector2(Units(10), 0));
            Stretch(scroll.viewport, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
        }
    }

    private static UnityEngine.UI.Image RecordsImage(Transform parent, string name)
    {
        var target = parent.Find(name);
        if (target == null)
        {
            target = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer),
                typeof(UnityEngine.UI.Image)).transform;
            target.SetParent(parent, false);
        }
        var image = target.GetComponent<UnityEngine.UI.Image>();
        image.raycastTarget = false;
        return image;
    }

    private static Sprite RecordsSprite(string name) =>
        AssetDatabase.LoadAssetAtPath<Sprite>("Assets/_Project/Art/UI/M13/Records_" + name + ".png");

    private static void Matte(Transform target, string surface)
    {
        var image = target.GetComponent<UnityEngine.UI.Image>();
        image.sprite = RecordsSprite(surface);
        image.type = UnityEngine.UI.Image.Type.Sliced;
        image.pixelsPerUnitMultiplier = 1f / DesignToCanvas;
        image.color = Color.white;
        if (PrefabUtility.IsPartOfPrefabInstance(image))
            PrefabUtility.RecordPrefabInstancePropertyModifications(image);
    }

    private static void Rule(Transform target, string name, float left, float top, float right)
    {
        var image = RecordsImage(target, name);
        image.color = new Color32(83, 96, 97, 154);
        Band(image.transform, left, top, right, 1);
    }

    private static void ConfigureShell(Transform root, Transform panel, Transform header,
        Transform tabs, Transform content, TMP_Text footer)
    {
        Stretch((RectTransform)panel, new Vector2(78f / 1600, 39f / 900),
            new Vector2(1522f / 1600, 862f / 900), Vector2.zero, Vector2.zero);
        Matte(panel, "Shell");
        root.Find("Dimmer").GetComponent<UnityEngine.UI.Image>().color = new Color(.03f, .05f, .05f, .68f);
        Band(header, 32, 0, 32, 124);
        var brand = header.Find("M13_Brand").GetComponent<TMP_Text>();
        Role(brand, 12, "Medium", Gold);
        Band(brand.transform, 0, 24, 80, 16);
        var title = header.Find("Title").GetComponent<TMP_Text>();
        Role(title, 31, "SemiBold", MainText);
        Band(title.transform, 0, 47, 80, 40);
        var description = header.Find("M13_Description").GetComponent<TMP_Text>();
        Role(description, 14, "Regular", SecondaryText);
        Band(description.transform, 0, 89, 80, 22);
        Stretch((RectTransform)header.Find("CloseButton"), Vector2.one, Vector2.one,
            new Vector2(-Units(39), -Units(65)), new Vector2(0, -Units(27)));

        Band(tabs, 32, 125, 32, 49);
        var layout = tabs.GetComponent<HorizontalLayoutGroup>();
        layout.padding = new RectOffset();
        layout.spacing = Units(12);
        layout.childControlHeight = true;
        layout.childForceExpandHeight = true;
        var iconNames = new[] { "TimelineIcon", "GalleryIcon", "ArchiveIcon", "AchievementsIcon" };
        for (var i = 0; i < tabs.childCount; i++)
        {
            var tab = tabs.GetChild(i);
            Matte(tab, "Card");
            var legacyIcon = tab.Find("M13_TabIcon");
            if (legacyIcon != null) legacyIcon.gameObject.SetActive(false);
            var icon = RecordsImage(tab, "RecordsIcon");
            icon.sprite = RecordsSprite(iconNames[i]);
            icon.color = SecondaryText;
            Stretch((RectTransform)icon.transform, new Vector2(0, .5f), new Vector2(0, .5f),
                new Vector2(Units(20), -Units(11.5f)), new Vector2(Units(43), Units(11.5f)));
            var label = tab.GetComponentInChildren<TMP_Text>(true);
            Role(label, 16, "SemiBold", MainText);
            Insets(label.transform, 53, 0, 85, 0);
            var tag = tab.Find("M13_TabTag").GetComponent<TMP_Text>();
            Role(tag, 11, "Medium", new Color32(231, 235, 231, 255));
            tag.alignment = TextAlignmentOptions.MidlineRight;
            var indicator = tab.Find("SelectedIndicator").GetComponent<UnityEngine.UI.Image>();
            var underline = RecordsImage(indicator.transform, "Underline");
            underline.color = Gold;
            Stretch((RectTransform)underline.transform, Vector2.zero, new Vector2(1, 0),
                new Vector2(Units(18), Units(2)), new Vector2(-Units(18), Units(4)));
            Matte(indicator.transform, "Selected");
            Stretch((RectTransform)indicator.transform, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
        }

        Rule(panel, "RecordsNavRule", 32, 189, 32);
        var footerRule = RecordsImage(panel, "RecordsFooterRule");
        footerRule.color = new Color32(83, 96, 97, 154);
        Stretch((RectTransform)footerRule.transform, Vector2.zero, new Vector2(1, 0),
            new Vector2(Units(32), Units(66)), new Vector2(-Units(32), Units(67)));
        Insets(content, 32, 209, 32, 66);
        Role(footer, 12, "Regular", SecondaryText);
        Stretch((RectTransform)footer.transform, Vector2.zero, new Vector2(1, 0),
            new Vector2(Units(32), Units(12)), new Vector2(-Units(32), Units(48)));

        foreach (Transform section in content)
        {
            var heading = section.Find("M13_SectionHeading")?.GetComponent<TMP_Text>();
            var subtitle = section.Find("M13_SectionSubtitle")?.GetComponent<TMP_Text>();
            if (heading == null || subtitle == null) continue;
            Role(heading, 22, "SemiBold", MainText);
            Band(heading.transform, 0, 0, 0, 43);
            var headingWidth = heading.GetPreferredValues(heading.text).x / DesignToCanvas;
            Role(subtitle, 13, "Regular", SecondaryText);
            Band(subtitle.transform, Mathf.Ceil(headingWidth) + 16, 2, 0, 43);
        }
    }

    private static void ConfigureTimeline(Transform timeline, Transform chapters, Transform sequence,
        Transform detail, Transform chapterTemplate, Transform entryTemplate)
    {
        SectionContext(timeline, "STORY / TIMELINE");
        const float contentTop = 57;
        Column(chapters, 0, 265, contentTop);
        Column(sequence, 279, 600, contentTop);
        Stretch((RectTransform)detail, Vector2.zero, Vector2.one,
            new Vector2(Units(893), 0), new Vector2(0, -Units(contentTop)));

        Matte(chapters, "Pane");
        Matte(sequence, "Sequence");
        Matte(detail, "Detail");
        Matte(chapterTemplate, "Card");
        Matte(entryTemplate.Find("M13_SelectedSurface"), "SelectedGold");
        foreach (var pane in new[] { chapters, sequence, detail })
        {
            var label = (pane.Find("M13_PaneHeading") ?? pane.Find("Heading")).GetComponent<TMP_Text>();
            var inset = pane == chapters ? 15 : 20;
            Role(label, 12, "SemiBold", Gold);
            Band(label.transform, inset, 15, inset, 23);
        }

        var chapterScroll = chapters.Find("ChapterScroll").GetComponent<ScrollRect>();
        Insets(chapterScroll.transform, 15, 56, 15, 14);
        var chapterList = chapterScroll.content.GetComponent<VerticalLayoutGroup>();
        chapterList.padding = new RectOffset();
        chapterList.spacing = Units(9);
        chapterList.childControlWidth = true;
        chapterList.childForceExpandWidth = true;
        chapterList.childControlHeight = true;
        chapterList.childForceExpandHeight = false;

        var card = chapterTemplate.GetComponent<LayoutElement>() ?? chapterTemplate.gameObject.AddComponent<LayoutElement>();
        card.minHeight = card.preferredHeight = Units(139);
        card.minWidth = card.preferredWidth = 0;
        card.flexibleWidth = 1;
        var inheritedLayout = chapterTemplate.GetComponent<LayoutGroup>();
        if (inheritedLayout != null) UnityEngine.Object.DestroyImmediate(inheritedLayout);
        ConfigureRailFocus(chapterTemplate);
        var chapter = new SerializedObject(chapterTemplate.GetComponent<VNTimelineChapterItem>());
        var legacyLock = chapter.FindProperty("lockedIndicator");
        var legacyLockObject = legacyLock.objectReferenceValue as GameObject;
        if (legacyLockObject != null)
        {
            legacyLock.objectReferenceValue = null;
            chapter.ApplyModifiedPropertiesWithoutUndo();
            UnityEngine.Object.DestroyImmediate(legacyLockObject);
        }
        var chapterTitle = (TMP_Text)chapter.FindProperty("titleText").objectReferenceValue;
        var chapterState = (TMP_Text)chapter.FindProperty("stateText").objectReferenceValue;
        var tag = CreateLabel(chapterTemplate, "M13_ChapterTag", "CHAPTER", 12);
        Role(tag, 12, "Medium", new Color32(242, 220, 181, 255));
        Band(tag.transform, 17, 27, 17, 20);
        Role(chapterTitle, 17, "SemiBold", MainText);
        chapterTitle.enableWordWrapping = true;
        Band(chapterTitle.transform, 17, 48, 17, 49);
        Role(chapterState, 12, "Regular", new Color32(231, 235, 231, 255));
        Band(chapterState.transform, 17, 100, 17, 20);
        var accent = (GameObject)chapter.FindProperty("selectedIndicator").objectReferenceValue;
        if (accent != null && accent.TryGetComponent<UnityEngine.UI.Image>(out var accentImage))
        {
            Matte(accent.transform, "Selected");
            accentImage.raycastTarget = false;
            accent.transform.SetAsFirstSibling();
            Insets(accent.transform, 0, 0, 0, 0);
            var stripe = RecordsImage(accent.transform, "GoldAccent");
            stripe.color = Gold;
            Stretch((RectTransform)stripe.transform, Vector2.zero, new Vector2(0, 1),
                new Vector2(Units(1), Units(15)), new Vector2(Units(3), -Units(15)));
        }

        var obsoleteGuidance = chapters.Find("M13_RailGuidance");
        if (obsoleteGuidance != null) UnityEngine.Object.DestroyImmediate(obsoleteGuidance.gameObject);
        var guidance = chapterScroll.content.Find("RecordsRailGuidance");
        if (guidance == null)
        {
            guidance = new GameObject("RecordsRailGuidance", typeof(RectTransform), typeof(LayoutElement)).transform;
            guidance.SetParent(chapterScroll.content, false);
        }
        guidance.GetComponent<LayoutElement>().preferredHeight = Units(131);
        var prompt = CreateLabel(guidance, "Prompt", "챕터를 선택해 장면을 살펴보세요.", 12);
        Role(prompt, 12, "Regular", SecondaryText);
        prompt.enableWordWrapping = true;
        Band(prompt.transform, 0, 14, 0, 45);
        Rule(guidance, "Divider", 0, 63, 0);
        var privacy = CreateLabel(guidance, "Privacy", "잠긴 장면은 제목과 내용을 공개하지 않습니다.", 12);
        Role(privacy, 12, "Regular", SecondaryText);
        privacy.enableWordWrapping = true;
        Band(privacy.transform, 0, 68, 0, 55);
        var view = new SerializedObject(timeline.GetComponent<VNTimelineView>());
        view.FindProperty("chapterGuidance").objectReferenceValue = guidance;
        view.ApplyModifiedPropertiesWithoutUndo();

        sequence.Find("SelectedChapterTitle").gameObject.SetActive(false);
        sequence.Find("SelectedChapterState").gameObject.SetActive(false);
        var sequenceContent = sequence.Find("ContentState");
        Insets(sequenceContent, 20, 45, 40, 14);
        var sceneScroll = sequenceContent.GetComponentInChildren<ScrollRect>(true);
        Insets(sceneScroll.transform, 0, 0, 0, 0);
        var rows = sceneScroll.content.GetComponent<VerticalLayoutGroup>();
        rows.padding = new RectOffset();
        rows.spacing = Units(7);
        rows.childControlHeight = true;
        rows.childForceExpandHeight = false;
        var row = entryTemplate.GetComponent<LayoutElement>() ?? entryTemplate.gameObject.AddComponent<LayoutElement>();
        row.minHeight = row.preferredHeight = Units(66);
        var rowLayout = entryTemplate.GetComponent<HorizontalLayoutGroup>();
        rowLayout.padding = new RectOffset(0, Mathf.RoundToInt(Units(14)), 0, 0);
        rowLayout.spacing = 0;
        var gutter = entryTemplate.Find("M13_SequenceGutter");
        var gutterSize = gutter.GetComponent<LayoutElement>();
        gutterSize.minWidth = gutterSize.preferredWidth = Units(34);
        Stretch((RectTransform)entryTemplate.Find("M13_SelectedSurface"), Vector2.zero, Vector2.one,
            new Vector2(Units(34), 0), Vector2.zero);
        ConfigureRailFocus(entryTemplate, leftInset: 36);
        var node = gutter.Find("Marker").GetComponent<TMP_Text>();
        Role(node, 15, "SemiBold", Gold);
        node.alignment = TextAlignmentOptions.Center;
        foreach (var side in new[] { "Above", "Below" })
        {
            var segment = (RectTransform)gutter.Find(side);
            var above = side == "Above";
            Stretch(segment, new Vector2(.5f, above ? .5f : 0), new Vector2(.5f, above ? 1 : .5f),
                new Vector2(-Units(.5f), above ? Units(6) : -Units(3.5f)),
                new Vector2(Units(.5f), above ? Units(3.5f) : -Units(6)));
        }

        var item = new SerializedObject(entryTemplate.GetComponent<VNTimelineEntryItem>());
        var rowTitle = (TMP_Text)item.FindProperty("titleText").objectReferenceValue;
        var status = (TMP_Text)item.FindProperty("stateText").objectReferenceValue;
        var copy = entryTemplate.Find("RecordsRowCopy");
        if (copy == null)
        {
            copy = new GameObject("RecordsRowCopy", typeof(RectTransform), typeof(LayoutElement)).transform;
            copy.SetParent(entryTemplate, false);
        }
        copy.GetComponent<LayoutElement>().flexibleWidth = 1;
        rowTitle.transform.SetParent(copy, false);
        Role(rowTitle, 16, "SemiBold", MainText);
        Band(rowTitle.transform, 14, 7, 12, 30);
        var metadata = CreateLabel(copy, "StatusMetadata", "", 11);
        Role(metadata, 11, "Medium", CompactText);
        Band(metadata.transform, 14, 37, 12, 18);
        Role(status, 11, "Medium", SecondaryText);
        status.alignment = TextAlignmentOptions.Center;
        var chip = status.transform.parent;
        if (chip == entryTemplate)
        {
            chip = RecordsImage(entryTemplate, "RecordsStateChip").transform;
            status.transform.SetParent(chip, false);
        }
        copy.SetSiblingIndex(entryTemplate.childCount - 2);
        chip.SetAsLastSibling();
        Matte(chip, "Well");
        var chipLayout = chip.GetComponent<LayoutElement>() ?? chip.gameObject.AddComponent<LayoutElement>();
        chipLayout.minWidth = chipLayout.preferredWidth = Units(52);
        chipLayout.minHeight = chipLayout.preferredHeight = Units(22);
        rowLayout.childAlignment = TextAnchor.MiddleLeft;
        rowLayout.childForceExpandHeight = false;
        Insets(status.transform, 0, 0, 0, 0);
        var copyLayout = copy.GetComponent<LayoutElement>();
        copyLayout.minHeight = copyLayout.preferredHeight = Units(66);
        gutterSize.minHeight = gutterSize.preferredHeight = Units(66);
        item.FindProperty("sequenceMetadata").objectReferenceValue = metadata;
        item.ApplyModifiedPropertiesWithoutUndo();

        var hero = detail.Find("M13_NeutralMemory");
        Band(hero, 19, 50, 19, 190);
        Matte(hero, "Well");
        var motif = hero.Find("Motif").GetComponent<TMP_Text>();
        motif.text = "MEMORY ARCHIVE";
        Role(motif, 14, "Medium", SecondaryText);
        motif.alignment = TextAlignmentOptions.Center;
        Rule(detail, "DetailRule", 19, 386, 19);
        var replayNote = CreateLabel(detail, "M13_ReplayEligibility",
            "완료된 장면 중 다시 보기가 허용된 장면만 재생할 수 있습니다.", 12);
        Role(replayNote, 12, "Regular", SecondaryText);
        replayNote.enableWordWrapping = true;
        Band(replayNote.transform, 19, 390, 19, 30);
        var detailTitle = detail.Find("SelectedTitle").GetComponent<TMP_Text>();
        Role(detailTitle, 22, "SemiBold", MainText);
        detailTitle.enableWordWrapping = true;
        Band(detailTitle.transform, 19, 265, 19, 54);
        var detailState = detail.Find("SelectedState").GetComponent<TMP_Text>();
        Role(detailState, 14, "Regular", SecondaryText);
        Band(detailState.transform, 19, 326, 19, 44);
        var replay = detail.Find("ReplaySelected");
        Matte(replay, "Selected");
        var replayLabel = replay.GetComponentInChildren<TMP_Text>(true);
        Role(replayLabel, 15, "SemiBold", MainText);
        replayLabel.alignment = TextAlignmentOptions.Center;
        Stretch((RectTransform)replay, Vector2.zero, new Vector2(1, 0),
            new Vector2(Units(19), Units(18)), new Vector2(-Units(19), Units(62)));
    }

    private static void SectionContext(Transform section, string value)
    {
        var label = CreateLabel(section, "RecordsSectionContext", value, 12);
        Role(label, 12, "Medium", SecondaryText);
        label.alignment = TextAlignmentOptions.MidlineRight;
        Band(label.transform, 1020, 0, 0, 43);
    }

    private static void ConfigureGallery(Transform root, Transform gallery, UnityEngine.UI.Button close,
        Transform tabs, VNRecordsModal modal)
    {
        var state = gallery.Find("ContentState");
        Insets(state, 0, 112, 0, 0);
        var empty = gallery.Find("EmptyState")?.GetComponentInChildren<TMP_Text>(true);
        if (empty != null)
        {
            Role(empty, 16, "Regular", SecondaryText);
            empty.text = "표시할 그림이 없습니다.";
            empty.alignment = TextAlignmentOptions.Center;
        }
        var galleryGroup = state.GetComponent<CanvasGroup>() ?? state.gameObject.AddComponent<CanvasGroup>();
        var filters = new[]
        {
            FilterButton(gallery, "M13_FilterAll", "전체", 0),
            FilterButton(gallery, "M13_FilterUnlocked", "해금됨", 0),
            FilterButton(gallery, "M13_FilterLocked", "미해금", 0),
        };
        var filterX = 0f;
        for (var i = 0; i < filters.Length; i++)
        {
            var button = filters[i];
            var width = i == 0 ? 58 : 72;
            Stretch((RectTransform)button.transform, new Vector2(0, 1), new Vector2(0, 1),
                new Vector2(Units(filterX), -Units(95)), new Vector2(Units(filterX + width), -Units(59)));
            Matte(button.transform, "Card");
            Matte(button.transform.Find("M13_FilterSelected"), "Selected");
            var label = button.GetComponentInChildren<TMP_Text>(true);
            Role(label, 13, "Medium", MainText);
            label.alignment = TextAlignmentOptions.Center;
            filterX += width + 8;
        }

        var note = CreateLabel(gallery, "RecordsGalleryNote", "잠긴 그림은 제목과 이미지를 공개하지 않습니다.", 12);
        Role(note, 12, "Regular", SecondaryText);
        note.alignment = TextAlignmentOptions.MidlineRight;
        Band(note.transform, 225, 59, 0, 36);
        var count = CreateLabel(gallery, "RecordsGalleryCount", "", 12);
        Role(count, 12, "Medium", SecondaryText);
        count.alignment = TextAlignmentOptions.MidlineRight;
        Band(count.transform, 1020, 0, 0, 43);

        var scroll = state.Find("GalleryScroll").GetComponent<ScrollRect>();
        Insets(scroll.transform, 0, 0, 0, 0);
        ConfigureGrid(scroll, 3, 15, 0);
        var card = gallery.Find("Templates/GalleryItemTemplate");
        Matte(card, "Card");
        var wells = new[] { card.Find("UnlockedRoot"), card.Find("LockedRoot") };
        foreach (var well in wells) Insets(well, 9, 9, 9, 44);
        var unlockedWell = wells[0];
        if (unlockedWell.GetComponent<RectMask2D>() == null) unlockedWell.gameObject.AddComponent<RectMask2D>();
        var thumb = unlockedWell.Find("Thumbnail");
        var aspect = thumb.GetComponent<AspectRatioFitter>() ?? thumb.gameObject.AddComponent<AspectRatioFitter>();
        aspect.aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent;
        aspect.aspectRatio = 16f / 9f;
        Panel(wells[1]);
        Matte(wells[1], "Well");
        var oldGlyph = wells[1].Find("M13_LockGlyph");
        if (oldGlyph != null) UnityEngine.Object.DestroyImmediate(oldGlyph.gameObject);
        var lockRing = RecordsImage(wells[1], "RecordsLock");
        lockRing.sprite = RecordsSprite("Lock");
        lockRing.color = SecondaryText;
        Center(lockRing.transform, 60, 60);
        var caption = card.Find("Title").GetComponent<TMP_Text>();
        Role(caption, 15, "SemiBold", MainText);
        Stretch((RectTransform)caption.transform, Vector2.zero, new Vector2(1, 0),
            new Vector2(Units(12), Units(5)), new Vector2(-Units(98), Units(41)));
        var locked = (card.Find("LockIndicator") ?? wells[1].Find("LockIndicator")).GetComponent<TMP_Text>();
        locked.transform.SetParent(card, false);
        var available = CreateLabel(card, "RecordsAvailable", "감상하기", 12);
        foreach (var status in new[] { locked, available })
        {
            Role(status, 12, "Medium", Gold);
            status.alignment = TextAlignmentOptions.MidlineRight;
            Stretch((RectTransform)status.transform, new Vector2(1, 0), new Vector2(1, 0),
                new Vector2(-Units(95), Units(5)), new Vector2(-Units(12), Units(41)));
        }
        locked.text = "미해금";
        var item = new SerializedObject(card.GetComponent<VNCGGalleryItem>());
        item.FindProperty("availableCaption").objectReferenceValue = available.gameObject;
        item.ApplyModifiedPropertiesWithoutUndo();

        var galleryView = new SerializedObject(gallery.GetComponent<VNCGGalleryView>());
        galleryView.FindProperty("allFilterButton").objectReferenceValue = filters[0];
        galleryView.FindProperty("unlockedFilterButton").objectReferenceValue = filters[1];
        galleryView.FindProperty("lockedFilterButton").objectReferenceValue = filters[2];
        galleryView.FindProperty("collectionCount").objectReferenceValue = count;
        galleryView.ApplyModifiedPropertiesWithoutUndo();

        var overlay = root.Find("FullscreenViewer") ?? gallery.Find("FullscreenViewer");
        overlay.SetParent(root, false);
        overlay.SetAsLastSibling();
        Insets(overlay, 0, 0, 0, 0);
        var dim = overlay.Find("Dimmer").GetComponent<UnityEngine.UI.Image>();
        Insets(dim.transform, 0, 0, 0, 0);
        dim.sprite = null;
        dim.color = new Color(.015f, .025f, .03f, .82f);
        dim.raycastTarget = true;
        var dialog = RecordsImage(overlay, "M13_ViewerCard");
        dialog.transform.SetAsLastSibling();
        Matte(dialog.transform, "Detail");
        Center(dialog.transform, 880, 600);
        var title = (dialog.transform.Find("Title") ?? overlay.Find("Title")).GetComponent<TMP_Text>();
        title.transform.SetParent(dialog.transform, false);
        Role(title, 20, "SemiBold", MainText);
        Band(title.transform, 22, 18, 70, 44);
        var image = dialog.transform.Find("FullImage") ?? overlay.Find("FullImage");
        image.SetParent(dialog.transform, false);
        Insets(image, 22, 72, 22, 58);
        var bottomClose = (dialog.transform.Find("CloseButton") ?? overlay.Find("CloseButton")).GetComponent<UnityEngine.UI.Button>();
        bottomClose.transform.SetParent(dialog.transform, false);
        StyleButton(bottomClose);
        Matte(bottomClose.transform, "Card");
        bottomClose.GetComponentInChildren<TMP_Text>(true).text = "닫기";
        Stretch((RectTransform)bottomClose.transform, new Vector2(1, 0), new Vector2(1, 0),
            new Vector2(-Units(87), Units(14)), new Vector2(-Units(22), Units(48)));
        var topClose = SharedButton(dialog.transform, "RecordsViewerClose", "×");
        Matte(topClose.transform, "Card");
        Stretch((RectTransform)topClose.transform, Vector2.one, Vector2.one,
            new Vector2(-Units(61), -Units(58)), new Vector2(-Units(22), -Units(20)));

        var viewer = overlay.GetComponent<VNCGGalleryViewer>();
        var viewerFields = new SerializedObject(viewer);
        viewerFields.FindProperty("dialog").objectReferenceValue = dialog.rectTransform;
        viewerFields.FindProperty("topCloseButton").objectReferenceValue = topClose;
        viewerFields.FindProperty("underlyingContentGroup").objectReferenceValue = galleryGroup;
        var buttons = viewerFields.FindProperty("underlyingButtons");
        buttons.arraySize = 8;
        buttons.GetArrayElementAtIndex(0).objectReferenceValue = close;
        for (var i = 0; i < 4; i++)
            buttons.GetArrayElementAtIndex(i + 1).objectReferenceValue = tabs.GetChild(i).GetComponent<UnityEngine.UI.Button>();
        for (var i = 0; i < filters.Length; i++)
            buttons.GetArrayElementAtIndex(i + 5).objectReferenceValue = filters[i];
        viewerFields.ApplyModifiedPropertiesWithoutUndo();
        var modalFields = new SerializedObject(modal);
        modalFields.FindProperty("stageGalleryViewer").objectReferenceValue = viewer;
        modalFields.ApplyModifiedPropertiesWithoutUndo();
    }

    private static void Center(Transform target, float width, float height)
    {
        var center = new Vector2(.5f, .5f);
        var half = new Vector2(Units(width) / 2, Units(height) / 2);
        Stretch((RectTransform)target, center, center, -half, half);
    }

    private static void ConfigureGrid(ScrollRect scroll, int columns, float gap, float bottom)
    {
        var previous = scroll.content.GetComponent<GridLayoutGroup>();
        if (previous != null && previous is not RecordsGridLayout)
            UnityEngine.Object.DestroyImmediate(previous);
        var layout = scroll.content.GetComponent<RecordsGridLayout>() ?? scroll.content.gameObject.AddComponent<RecordsGridLayout>();
        layout.Configure(scroll.viewport, columns, Units(gap), Mathf.RoundToInt(Units(bottom)));
    }

    private static void ConfigureArchive(Transform archive)
    {
        SectionContext(archive, "ARCHIVE / ENTRIES");
        var categoryPane = archive.Find("CategoryPane");
        var state = archive.Find("ContentState");
        var entries = state.Find("EntryPane");
        var reader = state.Find("DetailPane");
        Column(categoryPane, 0, 250, 57);
        Insets(state, 264, 57, 0, 0);
        Column(entries, 0, 340, 0);
        Insets(reader, 354, 0, 0, 0);
        foreach (var pane in new[] { categoryPane, entries, reader })
        {
            Panel(pane);
            Matte(pane, pane == reader ? "Detail" : "Pane");
        }
        ArchiveHeading(categoryPane, "분류", 15, 15);
        ArchiveHeading(entries, "기록 목록", 15, 15);
        ArchiveHeading(reader, "ARCHIVE DOCUMENT", 31, 19);

        var categories = categoryPane.Find("CategoryScroll").GetComponent<ScrollRect>();
        var entryScroll = entries.Find("EntryScroll").GetComponent<ScrollRect>();
        Insets(categories.transform, 15, 47, 15, 78);
        Insets(entryScroll.transform, 15, 47, 15, 16);
        var note = CreateLabel(categoryPane, "RecordsArchivePrivacy", "미해금 항목은 내용을 표시하지 않습니다.", 12);
        Role(note, 12, "Regular", SecondaryText);
        note.enableWordWrapping = true;
        Stretch((RectTransform)note.transform, Vector2.zero, new Vector2(1, 0),
            new Vector2(Units(15), Units(16)), new Vector2(-Units(15), Units(66)));

        var category = archive.Find("Templates/ArchiveCategoryItemTemplate");
        var entry = archive.Find("Templates/ArchiveEntryItemTemplate");
        var categoryFields = new SerializedObject(category.GetComponent<VNArchiveCategoryItem>());
        var entryFields = new SerializedObject(entry.GetComponent<VNArchiveEntryItem>());
        ConfigureArchiveRows(categories, category, categoryFields, 55, 11);
        ConfigureArchiveRows(entryScroll, entry, entryFields, 61, 9);
        var categoryCount = (TMP_Text)categoryFields.FindProperty("completionCountText").objectReferenceValue;
        if (categoryCount != null) ArchiveRowStatus(categoryCount, SecondaryText);
        ArchiveRowStatus(entry.Find("LockedIndicator").GetComponent<TMP_Text>(), SecondaryText);
        ArchiveRowStatus(entry.Find("UnlockedIndicator").GetComponent<TMP_Text>(), Gold);
        entry.Find("LockedIndicator").GetComponent<TMP_Text>().text = "잠김";
        entry.Find("UnlockedIndicator").GetComponent<TMP_Text>().text = "열람";
        entryFields.FindProperty("lockedTitlePlaceholder").stringValue = "미공개 기록";
        entryFields.ApplyModifiedPropertiesWithoutUndo();

        var detail = reader.Find("ArchiveDetail");
        Insets(detail, 31, 53, 31, 20);
        var fields = new SerializedObject(detail.GetComponent<VNArchiveDetailView>());
        var unlocked = detail.Find("DetailRoot/UnlockedContent");
        var locked = detail.Find("DetailRoot/LockedState");
        var lockedMessage = locked.Find("Message").GetComponent<TMP_Text>();
        Role(lockedMessage, 24, "SemiBold", MainText);
        lockedMessage.text = "아직 열리지 않은 문서";
        lockedMessage.alignment = TextAlignmentOptions.Center;
        Stretch((RectTransform)lockedMessage.transform, new Vector2(0, .5f), new Vector2(1, .5f),
            new Vector2(0, -Units(30)), new Vector2(0, Units(12)));
        var lockedIcon = RecordsImage(locked, "RecordsLock");
        lockedIcon.sprite = RecordsSprite("Lock");
        Center(lockedIcon.transform, 52, 52);
        lockedIcon.rectTransform.anchoredPosition = new Vector2(0, Units(51));
        var lockedNote = CreateLabel(locked, "RecordsLockedNote", "게임에서 발견한 뒤에만 내용을 읽을 수 있습니다.", 13);
        Role(lockedNote, 13, "Regular", SecondaryText);
        lockedNote.alignment = TextAlignmentOptions.Center;
        Stretch((RectTransform)lockedNote.transform, new Vector2(0, .5f), new Vector2(1, .5f),
            new Vector2(0, -Units(61)), new Vector2(0, -Units(30)));

        var scrollRect = unlocked.Find("M13_BodyScroll");
        if (scrollRect == null)
        {
            scrollRect = new GameObject("M13_BodyScroll", typeof(RectTransform),
                typeof(UnityEngine.UI.Image), typeof(ScrollRect)).transform;
            scrollRect.SetParent(unlocked, false);
        }
        Insets(scrollRect, 0, 0, 0, 0);
        var input = scrollRect.GetComponent<UnityEngine.UI.Image>();
        input.color = Color.clear;
        input.raycastTarget = true;
        var flow = scrollRect.GetComponent<ScrollRect>();
        var viewport = scrollRect.Find("Viewport");
        if (viewport == null)
        {
            viewport = new GameObject("Viewport", typeof(RectTransform), typeof(RectMask2D)).transform;
            viewport.SetParent(scrollRect, false);
        }
        Insets(viewport, 0, 0, 0, 0);
        var flowContent = viewport.Find("Content");
        if (flowContent == null)
        {
            flowContent = new GameObject("Content", typeof(RectTransform),
                typeof(VerticalLayoutGroup), typeof(ContentSizeFitter)).transform;
            flowContent.SetParent(viewport, false);
        }
        var flowRect = (RectTransform)flowContent;
        flowRect.anchorMin = new Vector2(0, 1);
        flowRect.anchorMax = Vector2.one;
        flowRect.pivot = new Vector2(.5f, 1);
        flowRect.anchoredPosition = Vector2.zero;
        flowRect.sizeDelta = Vector2.zero;
        flowContent.GetComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;
        ConfigureVertical(flowContent.GetComponent<VerticalLayoutGroup>(), 16);
        flow.viewport = (RectTransform)viewport;
        flow.content = flowRect;
        flow.horizontal = false;
        flow.vertical = true;
        flow.movementType = ScrollRect.MovementType.Clamped;
        flow.scrollSensitivity = Units(34);

        var eyebrow = CreateLabel(flowContent, "DocumentState", "열람 가능", 12);
        Role(eyebrow, 12, "Medium", Gold);
        eyebrow.transform.SetAsFirstSibling();
        var title = (TMP_Text)fields.FindProperty("titleText").objectReferenceValue;
        title.transform.SetParent(flowContent, false);
        title.transform.SetSiblingIndex(1);
        DocumentText(title, 25, "SemiBold", MainText);
        var line = RecordsImage(flowContent, "DocumentRule");
        line.color = new Color32(83, 96, 97, 220);
        SetHeight(line.transform, 1);
        line.transform.SetSiblingIndex(2);

        var optional = (UnityEngine.UI.Image)fields.FindProperty("optionalImage").objectReferenceValue;
        if (optional != null)
        {
            optional.transform.SetParent(flowContent, false);
            optional.transform.SetSiblingIndex(3);
            SetHeight(optional.transform, 160);
        }
        var callout = RecordsImage(flowContent, "SummaryCallout");
        Matte(callout.transform, "Well");
        callout.transform.SetAsLastSibling();
        var calloutLayout = callout.GetComponent<VerticalLayoutGroup>() ?? callout.gameObject.AddComponent<VerticalLayoutGroup>();
        ConfigureVertical(calloutLayout, 0);
        calloutLayout.padding = new RectOffset(Mathf.RoundToInt(Units(16)), Mathf.RoundToInt(Units(16)),
            Mathf.RoundToInt(Units(11)), Mathf.RoundToInt(Units(11)));
        var summary = (TMP_Text)fields.FindProperty("summaryText").objectReferenceValue;
        summary.transform.SetParent(callout.transform, false);
        DocumentText(summary, 14, "Regular", SecondaryText);
        var calloutRule = RecordsImage(callout.transform, "GoldRule");
        calloutRule.color = Gold;
        var ruleLayout = calloutRule.GetComponent<LayoutElement>() ?? calloutRule.gameObject.AddComponent<LayoutElement>();
        ruleLayout.ignoreLayout = true;
        Stretch(calloutRule.rectTransform, Vector2.zero, new Vector2(0, 1),
            new Vector2(0, Units(5)), new Vector2(Units(3), -Units(5)));
        var body = (TMP_Text)fields.FindProperty("bodyText").objectReferenceValue;
        body.transform.SetParent(flowContent, false);
        body.transform.SetAsLastSibling();
        DocumentText(body, 15, "Regular", MainText);
        body.lineSpacing = 11;
        body.margin = new Vector4(0, 0, Units(75), 0);

        fields.FindProperty("bodyScrollRect").objectReferenceValue = scrollRect;
        fields.FindProperty("summaryCallout").objectReferenceValue = callout.gameObject;
        fields.ApplyModifiedPropertiesWithoutUndo();
    }

    private static void ArchiveHeading(Transform pane, string text, float inset, float top)
    {
        var heading = CreateLabel(pane, "M13_PaneHeading", text, 12);
        Role(heading, 12, "SemiBold", Gold);
        Band(heading.transform, inset, top, inset, 23);
    }

    private static void ArchiveRowStatus(TMP_Text label, Color color)
    {
        Role(label, 12, "Medium", color);
        label.alignment = TextAlignmentOptions.MidlineRight;
        Stretch((RectTransform)label.transform, new Vector2(1, 0), Vector2.one,
            new Vector2(-Units(55), 0), new Vector2(-Units(13), 0));
    }

    private static void ConfigureArchiveRows(ScrollRect scroll, Transform template, SerializedObject fields,
        float height, float gap)
    {
        ConfigureVertical(scroll.content.GetComponent<VerticalLayoutGroup>(), gap);
        var oldLayout = template.GetComponent<LayoutGroup>();
        if (oldLayout != null) UnityEngine.Object.DestroyImmediate(oldLayout);
        SetHeight(template, height);
        var size = template.GetComponent<LayoutElement>();
        size.minWidth = size.preferredWidth = 0;
        size.flexibleWidth = 1;
        Matte(template, "Card");
        ConfigureRailFocus(template);
        var title = (TMP_Text)fields.FindProperty("titleText").objectReferenceValue;
        Role(title, 15, "Medium", MainText);
        Insets(title.transform, 14, 0, 63, 0);
        var selection = (GameObject)fields.FindProperty("selectedIndicator").objectReferenceValue;
        if (selection == null || selection.GetComponent<UnityEngine.UI.Image>() == null) return;
        Matte(selection.transform, template.name == "ArchiveEntryItemTemplate" ? "SelectedGold" : "Selected");
        selection.transform.SetAsFirstSibling();
        Insets(selection.transform, 0, 0, 0, 0);
    }

    private static void ConfigureRailFocus(Transform row, float leftInset = 2)
    {
        var focus = row.Find("M13_Focus");
        Insets(focus, leftInset, 2, 2, 2);
        focus.SetAsLastSibling();
        if (row.GetComponent<RecordsRailFocus>() == null)
            row.gameObject.AddComponent<RecordsRailFocus>();
    }

    private static void SetHeight(Transform item, float height)
    {
        var size = item.GetComponent<LayoutElement>() ?? item.gameObject.AddComponent<LayoutElement>();
        size.minHeight = size.preferredHeight = Units(height);
    }

    private static void ConfigureVertical(VerticalLayoutGroup list, float spacing)
    {
        list.padding = new RectOffset();
        list.spacing = Units(spacing);
        list.childControlWidth = true;
        list.childControlHeight = true;
        list.childForceExpandWidth = true;
        list.childForceExpandHeight = false;
        list.childAlignment = TextAnchor.UpperLeft;
    }

    private static void DocumentText(TMP_Text text, float size, string weight, Color color)
    {
        Role(text, size, weight, color);
        text.alignment = TextAlignmentOptions.TopLeft;
        text.enableWordWrapping = true;
        text.overflowMode = TextOverflowModes.Overflow;
    }

    private static void ConfigureAchievements(Transform root)
    {
        var state = root.Find("ContentState");
        Insets(state, 0, 57, 0, 0);
        var collection = RecordsImage(state, "RecordsCollection");
        Matte(collection.transform, "Pane");
        Column(collection.transform, 0, 1035, 0);
        var detailPane = state.Find("DetailPane");
        Panel(detailPane);
        Matte(detailPane, "Detail");
        Insets(detailPane, 1050, 0, 0, 0);
        ArchiveHeading(collection.transform, "ACHIEVEMENT COLLECTION", 19, 15);
        ArchiveHeading(detailPane, "ACHIEVEMENT DETAIL", 18, 15);

        var track = RecordsImage(collection.transform, "M13_ProgressTrack");
        var olderTrack = root.Find("M13_ProgressTrack");
        if (olderTrack != null) UnityEngine.Object.DestroyImmediate(olderTrack.gameObject);
        track.color = new Color32(52, 69, 67, 255);
        Band(track.transform, 150, 62, 78, 8);
        var progressFill = RecordsImage(track.transform, "Fill");
        progressFill.color = Gold;
        Insets(progressFill.transform, 0, 0, 0, 0);
        var progress = MoveLabel(root, collection.transform, "M13_Progress", "수집한 업적 0 / 0");
        Role(progress, 12, "Regular", SecondaryText);
        Band(progress.transform, 19, 54, 885, 25);
        var percent = MoveLabel(root, collection.transform, "M13_ProgressPercent", "0%");
        Role(percent, 13, "Medium", Gold);
        percent.alignment = TextAlignmentOptions.MidlineRight;
        Band(percent.transform, 958, 54, 19, 25);
        var count = CreateLabel(root, "RecordsAchievementCount", "", 12);
        Role(count, 12, "Medium", SecondaryText);
        count.alignment = TextAlignmentOptions.MidlineRight;
        Band(count.transform, 1040, 0, 0, 43);

        var fields = new SerializedObject(root.GetComponent<VNAchievementsView>());
        fields.FindProperty("progressText").objectReferenceValue = progress;
        fields.FindProperty("progressFill").objectReferenceValue = progressFill;
        fields.FindProperty("progressPercent").objectReferenceValue = percent;
        fields.FindProperty("sectionCount").objectReferenceValue = count;
        fields.ApplyModifiedPropertiesWithoutUndo();

        var scroll = (collection.transform.Find("AchievementScroll") ?? state.Find("AchievementScroll")).GetComponent<ScrollRect>();
        scroll.transform.SetParent(collection.transform, false);
        Insets(scroll.transform, 18, 95, 18, 23);
        ConfigureGrid(scroll, 2, 13, 0);
        var card = root.Find("Templates/AchievementItemTemplate");
        Matte(card, "Card");
        GenericBadge(card, Units(88));
        BadgeAt(card.Find("M13_GenericBadge"), 16, 88, 97);
        BadgeAt(card.Find("Icon"), 16, 88, 97);
        var item = new SerializedObject(card.GetComponent<VNAchievementItem>());
        var selected = (GameObject)item.FindProperty("selectedIndicator").objectReferenceValue;
        if (selected != null && selected.TryGetComponent<UnityEngine.UI.Image>(out var selectedImage))
        {
            Matte(selected.transform, "SelectedGold");
            Insets(selected.transform, 0, 0, 0, 0);
            selectedImage.raycastTarget = false;
            selected.transform.SetAsFirstSibling();
        }
        var title = (TMP_Text)item.FindProperty("titleText").objectReferenceValue;
        Role(title, 16, "SemiBold", MainText);
        title.enableWordWrapping = true;
        Band(title.transform, 120, 37, 16, 30);
        var description = CreateLabel(card, "M13_Description", "", 13);
        DocumentText(description, 13, "Regular", CompactText);
        description.overflowMode = TextOverflowModes.Ellipsis;
        Band(description.transform, 120, 70, 16, 48);
        foreach (var statusName in new[] { "LockedIndicator", "UnlockedIndicator" })
        {
            var status = card.Find(statusName).GetComponent<TMP_Text>();
            var unlocked = statusName == "UnlockedIndicator";
            Role(status, 12, "Medium", unlocked ? Gold : SecondaryText);
            status.text = unlocked ? "달성 완료" : "미달성";
            Band(status.transform, 120, 120, 16, 23);
        }
        var secret = card.Find("SecretLockedIndicator").GetComponent<TMP_Text>();
        secret.text = string.Empty;
        item.FindProperty("descriptionText").objectReferenceValue = description;
        item.ApplyModifiedPropertiesWithoutUndo();

        ConfigureAchievementDetail(detailPane.Find("AchievementDetail"));
    }

    private static TMP_Text MoveLabel(Transform oldParent, Transform parent, string name, string initial)
    {
        var previous = oldParent.Find(name);
        if (previous != null) previous.SetParent(parent, false);
        return CreateLabel(parent, name, initial, 12);
    }

    private static void BadgeAt(Transform badge, float left, float width, float height)
    {
        Stretch((RectTransform)badge, new Vector2(0, .5f), new Vector2(0, .5f),
            new Vector2(Units(left), -Units(height / 2)), new Vector2(Units(left + width), Units(height / 2)));
    }

    private static void ConfigureAchievementDetail(Transform detail)
    {
        Insets(detail, 18, 54, 18, 18);
        var fields = new SerializedObject(detail.GetComponent<VNAchievementDetailView>());
        var detailRoot = ((GameObject)fields.FindProperty("detailRoot").objectReferenceValue).transform;
        var scroll = detail.GetComponent<ScrollRect>() ?? detail.gameObject.AddComponent<ScrollRect>();
        var input = detail.GetComponent<UnityEngine.UI.Image>() ?? detail.gameObject.AddComponent<UnityEngine.UI.Image>();
        input.color = Color.clear;
        input.raycastTarget = true;
        var viewport = detail.Find("RecordsDetailViewport");
        if (viewport == null)
        {
            viewport = new GameObject("RecordsDetailViewport", typeof(RectTransform), typeof(RectMask2D)).transform;
            viewport.SetParent(detail, false);
        }
        Insets(viewport, 0, 0, 0, 0);
        detailRoot.SetParent(viewport, false);
        var rect = (RectTransform)detailRoot;
        rect.anchorMin = new Vector2(0, 1);
        rect.anchorMax = Vector2.one;
        rect.pivot = new Vector2(.5f, 1);
        rect.anchoredPosition = Vector2.zero;
        rect.sizeDelta = Vector2.zero;
        var layout = detailRoot.GetComponent<VerticalLayoutGroup>() ?? detailRoot.gameObject.AddComponent<VerticalLayoutGroup>();
        ConfigureVertical(layout, 12);
        var fitter = detailRoot.GetComponent<ContentSizeFitter>() ?? detailRoot.gameObject.AddComponent<ContentSizeFitter>();
        fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
        scroll.viewport = (RectTransform)viewport;
        scroll.content = rect;
        scroll.horizontal = false;
        scroll.vertical = true;
        scroll.movementType = ScrollRect.MovementType.Clamped;

        GenericBadge(detailRoot, Units(122));
        var badge = detailRoot.Find("M13_GenericBadge");
        SetHeight(badge, 137);
        ((RectTransform)badge).pivot = new Vector2(.5f, .5f);
        badge.SetAsFirstSibling();
        var icon = (UnityEngine.UI.Image)fields.FindProperty("iconImage").objectReferenceValue;
        if (icon != null)
        {
            SetHeight(icon.transform, 137);
            icon.rectTransform.pivot = new Vector2(.5f, .5f);
            icon.transform.SetSiblingIndex(1);
        }
        var title = (TMP_Text)fields.FindProperty("titleText").objectReferenceValue;
        var description = (TMP_Text)fields.FindProperty("descriptionText").objectReferenceValue;
        DocumentText(title, 20, "SemiBold", MainText);
        DocumentText(description, 13, "Regular", CompactText);
        title.alignment = description.alignment = TextAlignmentOptions.Top;
        title.transform.SetAsLastSibling();
        description.transform.SetAsLastSibling();

        var secretCopy = CreateLabel(detailRoot, "RecordsSecretCopy", "???\n\n이야기를 진행하고 조건을 충족하면 열립니다.", 13);
        DocumentText(secretCopy, 13, "Regular", MainText);
        secretCopy.alignment = TextAlignmentOptions.Top;
        secretCopy.transform.SetAsLastSibling();
        fields.FindProperty("secretCopy").objectReferenceValue = secretCopy.gameObject;

        var line = RecordsImage(detailRoot, "RecordsStatusRule");
        line.color = new Color32(83, 96, 97, 220);
        SetHeight(line.transform, 1);
        line.transform.SetAsLastSibling();
        var statusHeading = CreateLabel(detailRoot, "RecordsStatusHeading", "수집 상태", 12);
        Role(statusHeading, 12, "SemiBold", Gold);
        statusHeading.transform.SetAsLastSibling();
        foreach (var name in new[] { "LockedState", "UnlockedState", "SecretLockedState" })
        {
            var status = detailRoot.Find(name).GetComponent<TMP_Text>();
            var unlocked = name == "UnlockedState";
            Role(status, 13, "Regular", unlocked ? Gold : SecondaryText);
            status.text = unlocked ? "달성 완료" : "미달성";
            status.transform.SetAsLastSibling();
        }

        fields.FindProperty("detailScroll").objectReferenceValue = scroll;
        fields.ApplyModifiedPropertiesWithoutUndo();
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
        var gallery = content.Find("GalleryRoot");
        ConfigureGallery(root, gallery, close, tabs, modal);
        ConfigureArchive(content.Find("ArchiveRoot"));
        ConfigureAchievements(content.Find("AchievementsRoot"));
        foreach(var scroll in content.GetComponentsInChildren<ScrollRect>(true))EnsureScrollbar(scroll);
        ConfigureShell(root, panel, header, tabs, content, footer);
        ConfigureTimeline(timeline, chapters, sequence, selected,
            timeline.Find("Templates/TimelineChapterItemTemplate"), entryTemplate);
        ClearScrollSurfaces(content);
        EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);AssetDatabase.SaveAssets();
    }
}
