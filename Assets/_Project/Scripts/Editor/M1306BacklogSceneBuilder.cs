using System;
using System.Linq;
using ProjectAllTime.VN.Dialogue;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public static class M1306BacklogSceneBuilder
{
    private const string ScenePath = "Assets/_Project/Scenes/VN_Main.unity";
    private const string PrefabPath = "Assets/_Project/Prefabs/UI/M6/BacklogItem.prefab";
    private static readonly Color Ivory = ColorOf(0xEDEAE3);
    private static readonly Color Pale = ColorOf(0xB7C2BD);
    private static readonly Color Muted = ColorOf(0xA3B2AD);
    private static readonly Color Gold = ColorOf(0xD7B88A);
    private static readonly Color Teal = ColorOf(0x83B7AD);
    private static readonly Color Rule = ColorOf(0x465654);

    [MenuItem("Tools/M13/Apply Backlog Direction B")]
    public static void Apply()
    {
        ImportMask("Backlog_RoundedMask", true);
        ImportMask("Backlog_DotMask", false);
        var scene = EditorSceneManager.GetSceneByPath(ScenePath);
        if (!scene.isLoaded) throw new InvalidOperationException("Open VN_Main first.");
        var modal = scene.GetRootGameObjects().SelectMany(root => root.GetComponentsInChildren<VNBacklogModal>(true)).Single();
        var fields = new SerializedObject(modal);
        var scroll = Get<ScrollRect>(fields, "scrollRect");
        var close = Get<Button>(fields, "closeButton");
        var panel = scroll.transform;
        while (panel.parent != modal.transform) panel = panel.parent;
        var dimmer = modal.transform.Find("Dimmer")?.GetComponent<Image>();
        if (dimmer != null) dimmer.color = new Color(.013f, .025f, .034f, .94f);

        Box(panel, 78, 38, 1444, 823);
        var panelRect = (RectTransform)panel;
        panelRect.anchorMin = panelRect.anchorMax = panelRect.pivot = new Vector2(.5f, .5f);
        panelRect.anchoredPosition = new Vector2(0, U(.5f));
        Surface(panel, 0xFFFFFF, 0x8B7C66, 12);
        Component<VNBacklogMatte>(panel.Find("SurfaceFace"));
        panel.GetComponent<Image>().raycastTarget = true;


        var legacyHeader = panel.Find("Header");
        if (legacyHeader != null) legacyHeader.gameObject.SetActive(false);
        var header = Child(panel, "ReaderHeader");
        Box(header, 1, 1, 1442, 132);
        SpeechMark(header, 32, 54, 55);
        var brand = Label(header, "Eyebrow", "ALL TIME / INTERFACE SYSTEM", 13, Gold, "SemiBold");
        brand.characterSpacing = 12;
        Box(brand.transform, 105, 25, 540, 21);
        Box(Label(header, "Title", "대화 기록", 34, Ivory, "SemiBold").transform, 105, 49, 540, 42);
        Box(Label(header, "Subtitle", "지나온 대화를 다시 살펴봅니다.", 16, Pale).transform, 105, 95, 680, 22);
        close.transform.SetParent(header, false);
        StyleButton(close, "×", false, 26);
        Box(close.transform, 1366, 41, 44, 44);

        var reader = Child(panel, "Reader");
        Box(reader, 33, 133, 1378, 594);
        Surface(reader, 0x222D30, 0x52625E, 8);
        var heading = Child(reader, "ColumnHeading");
        Box(heading, 1, 1, 1376, 63);
        Rounded(heading, ColorOf(0x263337), 7);
        Fill(heading, "SquareLowerCorners", 0, 9, 1376, 54, ColorOf(0x263337)).transform.SetAsFirstSibling();
        Box(Label(heading, "Speaker", "화자", 15, Pale, "SemiBold").transform, 32, 0, 174, 63);
        Box(Label(heading, "Body", "대화 내용", 15, Pale, "SemiBold").transform, 230, 0, 200, 63);
        var countCaption = Label(heading, "CountCaption", "현재 세션", 14, Muted);
        countCaption.alignment = TextAlignmentOptions.MidlineRight;
        Box(countCaption.transform, 1160, 0, 74, 63);
        var count = Label(heading, "Count", "", 16, Ivory, "SemiBold");
        count.alignment = TextAlignmentOptions.MidlineRight;
        Box(count.transform, 1186, 0, 150, 63);
        count.textWrappingMode = TextWrappingModes.NoWrap;
        Fill(heading, "Separator", 0, 62, 1376, 1, Rule);

        scroll.transform.SetParent(reader, false);
        Box(scroll.transform, 25, 81, 1334, 496);
        scroll.horizontal = false;
        scroll.vertical = true;
        scroll.movementType = ScrollRect.MovementType.Clamped;
        scroll.verticalScrollbar = null;
        scroll.horizontalScrollbar = null;
        scroll.scrollSensitivity = 42;
        if (scroll.TryGetComponent<Image>(out var scrollImage)) scrollImage.enabled = false;
        var viewport = scroll.viewport;
        foreach (var mask in viewport.GetComponents<Mask>()) UnityEngine.Object.DestroyImmediate(mask);
        Component<RectMask2D>(viewport);
        Box(viewport, 0, 0, 1286, 496);
        var reading = Component<VNBacklogReadingArea>(viewport);
        StyleSelectable(reading, Color.clear);
        var content = scroll.content;
        foreach (var group in content.GetComponents<LayoutGroup>()) UnityEngine.Object.DestroyImmediate(group);
        foreach (var fitter in content.GetComponents<ContentSizeFitter>()) UnityEngine.Object.DestroyImmediate(fitter);
        content.anchorMin = new Vector2(0, 1);
        content.anchorMax = new Vector2(1, 1);
        content.pivot = new Vector2(0, 1);
        content.sizeDelta = new Vector2(-U(9), 0);
        content.anchoredPosition = Vector2.zero;

        var rail = Component<VNBacklogRail>(Child(scroll.transform, "Rail"));
        Box(rail.transform, 1298, 0, 36, 496);
        StyleSelectable(rail, Color.clear);
        var track = Child(rail.transform, "Track");
        Box(track, 14, 0, 8, 496);
        Rounded(track, ColorOf(0x405652), 4);
        var thumb = Child(rail.transform, "Thumb");
        Box(thumb, 10, 0, 16, 48);
        thumb.anchorMin = thumb.anchorMax = new Vector2(.5f, 1);
        thumb.pivot = new Vector2(.5f, 1);
        thumb.anchoredPosition = Vector2.zero;
        Surface(thumb, 0x83B7AD, 0xB5D4CC, 6);
        var railFields = new SerializedObject(rail);
        Set(railFields, "thumb", thumb);
        Set(railFields, "thumbFace", thumb.Find("SurfaceFace").GetComponent<Image>());
        railFields.ApplyModifiedPropertiesWithoutUndo();

        var legacyEmpty = panel.Find("EmptyStateText");
        if (legacyEmpty != null) legacyEmpty.gameObject.SetActive(false);
        Set(fields, "emptyStateText", null);
        var empty = Child(viewport, "EmptyState");
        Box(empty, 0, 0, 1277, 496);
        SpeechMark(empty, 604.5f, 168, 68);
        var emptyTitle = Label(empty, "Title", "아직 기록된 대화가 없습니다.", 24, Ivory, "SemiBold");
        emptyTitle.alignment = TextAlignmentOptions.Center;
        Box(emptyTitle.transform, 0, 250, 1277, 33);
        var emptyDescription = Label(empty, "Description", "게임을 진행하면 지나온 대화가 이곳에 표시됩니다.", 18, Pale);
        emptyDescription.alignment = TextAlignmentOptions.Center;
        Box(emptyDescription.transform, 0, 296, 1277, 32);

        var footer = Child(panel, "ReaderFooter");
        Box(footer, 1, 727, 1442, 95);
        Dot(footer, "PositionDot", 32, 33);
        var position = Label(footer, "Position", "", 15, Pale);
        Box(position.transform, 46, 23, 450, 26);
        Box(Label(footer, "Hint", "읽기 전용 기록", 13, Muted).transform, 32, 47, 450, 24);
        var first = FooterButton(footer, "First", "처음으로", 984, 122);
        var latest = FooterButton(footer, "Latest", "최신으로", 1116, 122);
        var back = FooterButton(footer, "Return", "게임으로 돌아가기", 1248, 162, true);
        JumpIcon(first.transform, true);
        JumpIcon(latest.transform, false);

        Set(fields, "readingArea", reading);
        Set(fields, "rail", rail);
        Set(fields, "emptyState", empty.gameObject);
        Set(fields, "countText", count);
        Set(fields, "countCaption", countCaption);
        Set(fields, "positionText", position);
        Set(fields, "firstButton", first);
        Set(fields, "latestButton", latest);
        Set(fields, "returnButton", back);
        fields.ApplyModifiedPropertiesWithoutUndo();
        ConfigurePrefab();
        EditorSceneManager.MarkSceneDirty(scene);
        if (!EditorSceneManager.SaveScene(scene)) throw new InvalidOperationException("Unable to save VN_Main.");
    }

    private static void ConfigurePrefab()
    {
        var root = PrefabUtility.LoadPrefabContents(PrefabPath);
        try
        {
            var item = root.GetComponent<VNBacklogItem>();
            var fields = new SerializedObject(item);
            var speaker = Get<TMP_Text>(fields, "speakerNameText");
            var body = Get<TMP_Text>(fields, "dialogueText");
            var speakerContainer = Get<GameObject>(fields, "speakerContainer").transform;
            foreach (var layout in root.GetComponentsInChildren<LayoutGroup>(true)) UnityEngine.Object.DestroyImmediate(layout);
            foreach (var fitter in root.GetComponentsInChildren<ContentSizeFitter>(true)) UnityEngine.Object.DestroyImmediate(fitter);
            foreach (var element in root.GetComponentsInChildren<LayoutElement>(true)) UnityEngine.Object.DestroyImmediate(element);
            var rect = (RectTransform)root.transform;
            rect.anchorMin = new Vector2(0, 1);
            rect.anchorMax = new Vector2(1, 1);
            rect.pivot = new Vector2(0, 1);
            rect.sizeDelta = new Vector2(0, U(78));
            rect.anchoredPosition = Vector2.zero;
            Stretch(speakerContainer, 0);
            StyleLabel(speaker, 20, Gold, "SemiBold");
            StyleLabel(body, 23, Ivory, "Regular");
            foreach (var label in new[] { speaker, body })
            {
                label.alignment = TextAlignmentOptions.TopLeft;
                label.textWrappingMode = TextWrappingModes.Normal;
                label.richText = false;
                Box(label.transform, 0, 0, 1, 1);
            }
            body.lineSpacing = 46;
            body.characterSpacing = 2;
            var surface = Child(root.transform, "LatestSurface");
            Stretch(surface, 0);
            Surface(surface, 0x304744, 0x618A81, 6);
            surface.SetAsFirstSibling();
            var accent = Child(surface, "Accent");
            Stretch(accent, 1);
            accent.anchorMax = new Vector2(0, 1);
            accent.offsetMax = new Vector2(U(4), -U(1));
            Paint(accent, Teal);
            var divider = Child(root.transform, "Divider");
            Stretch(divider, 0);
            divider.anchorMax = new Vector2(1, 0);
            divider.offsetMax = new Vector2(0, U(1));
            Paint(divider, ColorOf(0x43524F));
            var rule = Fill(root.transform, "SpeakerRule", 8, 19, 2, 33, ColorOf(0x8C8873));
            var tag = Child(root.transform, "LatestTag");
            Box(tag, 206, 55, 150, 17);
            Dot(tag, "Dot", 0, 6);
            Box(Label(tag, "Label", "가장 최근 대화", 12, ColorOf(0xB9DED3), "SemiBold").transform, 12, 0, 135, 17);
            Set(fields, "latestSurface", surface.gameObject);
            Set(fields, "latestTag", tag.gameObject);
            Set(fields, "speakerRule", rule);
            Set(fields, "divider", divider.gameObject);
            fields.ApplyModifiedPropertiesWithoutUndo();
            PrefabUtility.SaveAsPrefabAsset(root, PrefabPath);
        }
        finally { PrefabUtility.UnloadPrefabContents(root); }
    }

    private static Button FooterButton(Transform parent, string name, string text, float x, float width, bool primary = false)
    {
        var button = Component<Button>(Child(parent, name));
        Box(button.transform, x, 25, width, 44);
        StyleButton(button, text, primary, 16);
        Component<CanvasGroup>(button.transform);
        return button;
    }

    private static void StyleButton(Button button, string text, bool primary, float size)
    {
        var target = button.transform;
        var isClose = size == 26;
        var radius = isClose ? 7 : 6;
        var border = ColorOf(isClose ? 0x79847D : primary ? 0x85B7AD : 0x758781);
        StyleSelectable(button, border);
        Rounded(target, border, radius).raycastTarget = true;
        var existing = target.GetComponentInChildren<TMP_Text>(true);
        var face = Child(target, "Face");
        Stretch(face, 1);
        Rounded(face, ColorOf(isClose ? 0x3A4445 : primary ? 0x426B64 : 0x354244), radius - 1);
        face.SetAsFirstSibling();
        var label = existing != null ? existing : Label(target, "Label", text, size, Ivory);
        StyleLabel(label, size, Ivory, "SemiBold");
        label.text = text;
        label.alignment = TextAlignmentOptions.Center;
        Stretch(label.transform, 0);
        label.transform.SetAsLastSibling();
    }

    private static void StyleSelectable(Selectable control, Color border)
    {
        var target = Paint(control.transform, border);
        target.raycastTarget = true;
        control.targetGraphic = target;
        control.navigation = new Navigation { mode = Navigation.Mode.Explicit };
        var colors = ColorBlock.defaultColorBlock;
        colors.normalColor = Color.white;
        colors.highlightedColor = new Color(1, .88f, .67f);
        colors.selectedColor = Color.white;
        colors.disabledColor = new Color(.45f, .47f, .47f, .67f);
        control.colors = colors;
        var focus = Child(control.transform, "Focus");
        Stretch(focus, 1);
        Component<VNBacklogFocus>(control.transform).Configure(focus.gameObject, border.a > 0f ? target : null);
        InsetRule(focus, "Top", Vector2.up, Vector2.one, Vector2.zero, new Vector2(0, -U(2)));
        InsetRule(focus, "Bottom", Vector2.zero, Vector2.right, Vector2.zero, new Vector2(0, U(2)));
        InsetRule(focus, "Left", Vector2.zero, Vector2.up, Vector2.zero, new Vector2(U(2), 0));
        InsetRule(focus, "Right", Vector2.right, Vector2.one, new Vector2(-U(2), 0), Vector2.zero);
        focus.SetAsLastSibling();
        focus.gameObject.SetActive(false);
    }

    private static void InsetRule(Transform parent, string name, Vector2 min, Vector2 max, Vector2 offsetMin, Vector2 offsetMax)
    {
        var r = Child(parent, name);
        r.anchorMin = min;
        r.anchorMax = max;
        r.offsetMin = Vector2.Min(offsetMin, offsetMax);
        r.offsetMax = Vector2.Max(offsetMin, offsetMax);
        Paint(r, Gold);
    }

    private static void SpeechMark(Transform parent, float x, float y, float size)
    {
        var mark = Child(parent, "SpeechMark");
        Box(mark, x, y, size, size);
        Surface(mark, 0x304442, 0x657A74, 9);
        var icon = Child(mark, "Speech");
        Box(icon, (size - 30) / 2, (size - 30) / 2, 30, 30);
        Line(icon, "Top", 5, 5, 25, 5, Teal);
        Line(icon, "Right", 25, 5, 25, 20, Teal);
        Line(icon, "Bottom", 25, 20, 11, 20, Teal);
        Line(icon, "Tail", 11, 20, 5, 25, Teal);
        Line(icon, "Left", 5, 25, 5, 5, Teal);
        Line(icon, "Text1", 10, 10, 20, 10, Teal);
        Line(icon, "Text2", 10, 15, 18, 15, Teal);
    }

    private static void JumpIcon(Transform parent, bool up)
    {
        var label = parent.GetComponentInChildren<TMP_Text>(true);
        Box(label.transform, 36, 0, 75, 44);
        var icon = Child(parent, "JumpIcon");
        Box(icon, 17, 13, 18, 18);
        var end = up ? 6 : 12;
        Line(icon, "Stem", 9, up ? 16 : 2, 9, end, Ivory);
        Line(icon, "TipLeft", 5, up ? 10 : 8, 9, end, Ivory);
        Line(icon, "TipRight", 13, up ? 10 : 8, 9, end, Ivory);
        Line(icon, "Stop", 4, up ? 2 : 16, 14, up ? 2 : 16, Ivory);
    }

    private static void Line(Transform parent, string name, float x1, float y1, float x2, float y2, Color color)
    {
        var line = Child(parent, name);
        var delta = new Vector2(x2 - x1, y1 - y2);
        Box(line, x1, y1, delta.magnitude, 1.5f);
        line.pivot = new Vector2(0, .5f);
        line.anchoredPosition = new Vector2(U(x1), -U(y1));
        line.localEulerAngles = new Vector3(0, 0, Mathf.Atan2(delta.y, delta.x) * Mathf.Rad2Deg);
        Paint(line, color);
    }

    private static void Surface(Transform target, int face, int border, float radius)
    {
        Rounded(target, ColorOf(border), radius);
        var interior = Child(target, "SurfaceFace");
        Stretch(interior, 1);
        Rounded(interior, ColorOf(face), radius - 1);
        interior.SetAsFirstSibling();
    }

    private static void Dot(Transform parent, string name, float x, float y)
    {
        var image = Fill(parent, name, x, y, 6, 6, Teal);
        image.sprite = AssetDatabase.LoadAssetAtPath<Sprite>(MaskPath("Backlog_DotMask"));
    }

    private static Image Rounded(Transform target, Color color, float radius)
    {
        var image = Paint(target, color);
        image.sprite = AssetDatabase.LoadAssetAtPath<Sprite>(MaskPath("Backlog_RoundedMask"));
        image.type = Image.Type.Sliced;
        image.pixelsPerUnitMultiplier = 24 / U(radius);
        return image;
    }

    private static string MaskPath(string name) => $"Assets/_Project/Art/UI/M13/{name}.png";

    private static void ImportMask(string name, bool sliced)
    {
        var path = MaskPath(name);
        var importer = (TextureImporter)AssetImporter.GetAtPath(path);
        var border = sliced ? Vector4.one * 24 : Vector4.zero;
        if (importer.textureType == TextureImporterType.Sprite && importer.spriteBorder == border) return;
        importer.textureType = TextureImporterType.Sprite;
        importer.spriteImportMode = SpriteImportMode.Single;
        importer.spritePixelsPerUnit = 100;
        importer.spriteBorder = border;
        importer.alphaIsTransparency = true;
        importer.mipmapEnabled = false;
        importer.textureCompression = TextureImporterCompression.Uncompressed;
        importer.SaveAndReimport();
    }

    private static TMP_Text Label(Transform parent, string name, string value, float size, Color color, string weight = "Regular")
    {
        var text = Component<TextMeshProUGUI>(Child(parent, name));
        StyleLabel(text, size, color, weight);
        text.text = value;
        return text;
    }

    private static void StyleLabel(TMP_Text text, float size, Color color, string weight)
    {
        text.font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(
            $"Assets/_Project/Fonts/Pretendard/Pretendard-{weight} SDF.asset");
        text.fontSharedMaterial = text.font.material;
        text.fontSize = U(size);
        text.color = color;
        text.enableAutoSizing = false;
        text.overflowMode = TextOverflowModes.Overflow;
        text.alignment = TextAlignmentOptions.MidlineLeft;
        text.raycastTarget = false;
        text.margin = Vector4.zero;
    }

    private static Image Fill(Transform parent, string name, float x, float y, float w, float h, Color color)
    {
        var rect = Child(parent, name);
        Box(rect, x, y, w, h);
        return Paint(rect, color);
    }

    private static Image Paint(Transform target, Color color)
    {
        var image = Component<Image>(target);
        image.sprite = null;
        image.type = Image.Type.Simple;
        image.pixelsPerUnitMultiplier = 1f;
        image.color = color;
        image.raycastTarget = false;
        return image;
    }

    private static RectTransform Child(Transform parent, string name)
    {
        if (parent.Find(name) is RectTransform found) return found;
        var child = new GameObject(name, typeof(RectTransform)) { layer = parent.gameObject.layer };
        child.transform.SetParent(parent, false);
        return (RectTransform)child.transform;
    }

    private static void Box(Transform target, float x, float y, float width, float height)
    {
        var rect = (RectTransform)target;
        rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(0, 1);
        rect.anchoredPosition = new Vector2(U(x), -U(y));
        rect.sizeDelta = new Vector2(U(width), U(height));
    }

    private static void Stretch(Transform target, float inset)
    {
        var rect = (RectTransform)target;
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.one * U(inset);
        rect.offsetMax = -rect.offsetMin;
    }

    private static float U(float value) => 1.2f * value;
    private static Color ColorOf(int rgb) => new Color32((byte)(rgb >> 16), (byte)(rgb >> 8), (byte)rgb, 255);
    private static T Component<T>(Transform transform) where T : Component =>
        transform.TryGetComponent<T>(out var value) ? value : transform.gameObject.AddComponent<T>();
    private static T Get<T>(SerializedObject fields, string name) where T : UnityEngine.Object =>
        (T)fields.FindProperty(name).objectReferenceValue;
    private static void Set(SerializedObject fields, string name, UnityEngine.Object value) =>
        fields.FindProperty(name).objectReferenceValue = value;
}
