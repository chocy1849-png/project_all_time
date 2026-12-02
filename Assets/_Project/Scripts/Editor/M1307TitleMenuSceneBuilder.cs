using ProjectAllTime.VN.Title;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

internal static class M1307TitleMenuSceneBuilder
{
    private static readonly Color Rail = new Color32(41, 47, 50, 255);
    private static readonly Color Card = new Color32(41, 53, 56, 255);
    private static readonly Color Ivory = new Color32(237, 234, 227, 255);
    private static readonly Color Gold = new Color32(224, 197, 158, 255);

    [MenuItem("Tools/M13/Apply Echoes of Time V4")]
    public static void Apply()
    {
        var scene = EditorSceneManager.GetActiveScene();
        if (scene.path != "Assets/_Project/Scenes/VN_Main.unity")
            throw new System.InvalidOperationException("Open VN_Main before applying the title design.");
        var controller = Object.FindFirstObjectByType<VNTitleFlowController>(FindObjectsInactive.Include);
        if (controller == null) throw new System.InvalidOperationException("Production flow controller is missing.");
        var bindings = new SerializedObject(controller);
        Transform Layer(string name) => ((GameObject)bindings.FindProperty(name).objectReferenceValue).transform;
        Button Action(string name) => (Button)bindings.FindProperty(name).objectReferenceValue;

        var title = Layer("titleLayer");
        var pause = Layer("gameMenu");
        foreach (string legacy in new[] { "Background", "DarkOverlay", "KoreanTitle", "Caption" })
            title.Find(legacy)?.gameObject.SetActive(false);
        PrepareActionContainer(Action("newGame"), title);
        PrepareActionContainer(Action("resumeButton"), pause);
        PrepareActionContainer(Action("cancelButton"), Layer("confirmation"));
        pause.GetComponent<Image>().color = new Color32(16, 23, 25, 82);
        var art = Picture(title, "M1307_TitleArt", Color.white);
        art.sprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/_Project/Art/Backgrounds/bg_family_kitchen_morning.png");
        if (art.sprite == null) throw new System.InvalidOperationException("The production kitchen sprite was not found.");
        Box(art.rectTransform, 0, 0, 1600, 900);
        art.transform.SetSiblingIndex(0);
        var fit = art.GetComponent<AspectRatioFitter>() ?? art.gameObject.AddComponent<AspectRatioFitter>();
        fit.aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent;
        fit.aspectRatio = art.sprite.rect.width / art.sprite.rect.height;

        title.Find("M1307_BrandBacking")?.gameObject.SetActive(false);
        var shade = Texture(title, "M1307_BrandGradient", "TitleBrandScrimV4.png");
        Box(shade.rectTransform, 0, 420, 1240, 480);
        shade.transform.SetSiblingIndex(1);
        var orbit = Texture(title, "M1307_Orbit", "TitleOrbitV4.png");
        Box(orbit.rectTransform, 35, 527, 350, 278);
        orbit.transform.SetSiblingIndex(2);
        Label(title, "M1307_BrandLine", "우리가 만났던", 43, Ivory, 88, 565, 700, 65);
        Label(title, "M1307_Wordmark", "<color=#EDEAE3>모든</color> 시대", 100, Gold, 88, 620, 760, 122);
        Label(title, "M1307_BrandEnglish", "A L L   T I M E", 25, Ivory, 93, 735, 220, 42);

        var titleRail = Picture(title, "M1307_TitleRail", Color.clear);
        Box(titleRail.rectTransform, 1114, 0, 486, 900);
        titleRail.transform.SetSiblingIndex(2);
        var railArt = titleRail.transform.Find("SlopedSurface");
        var railImage = railArt != null ? railArt.GetComponent<RawImage>() :
            new GameObject("SlopedSurface", typeof(RectTransform), typeof(RawImage)).GetComponent<RawImage>();
        railImage.transform.SetParent(titleRail.transform, false);
        railImage.texture = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/_Project/Art/UI/M13/TitleRailV4.png");
        railImage.raycastTarget = false;
        Box(railImage.rectTransform, 0, 0, 486, 900, 486, 900);
        Label(title, "M1307_RailMark", "◇  A L L  T I M E", 13, Gold, 1191, 80, 120, 29);
        Rule(title, "M1307_RailHeaderRule", 1310, 95, 243);
        Rule(title, "M1307_WordmarkRule", 319, 755, 122);
        Configure(Action("newGame"), title, "새 게임", "NEW GAME", 1191, 151, 362, 91);
        Configure(Action("continueGame"), title, "이어하기", "CONTINUE", 1191, 251, 362, 91);
        Configure(Action("loadGame"), title, "불러오기", "LOAD GAME", 1191, 351, 362, 91);
        Configure(Action("recordsButton"), title, "기록", null, 1191, 547, 175, 100);
        Configure(Action("settingsButton"), title, "설정", null, 1378, 547, 175, 100);
        Configure(Action("quitButton"), title, "종료", null, 1410, 744, 143, 46);
        Rule(title, "M1307_UtilityRule", 1191, 522, 362);
        Rule(title, "M1307_FooterRule", 1191, 801, 362);
        var status = (TMP_Text)bindings.FindProperty("statusText").objectReferenceValue;
        status.transform.SetParent(title, false);
        status.transform.SetAsLastSibling();
        Box(status.rectTransform, 1191, 454, 362, 65);
        Style(status, 15, Ivory);

        var pauseRail = Picture(pause, "M1307_PauseRail", Rail);
        Box(pauseRail.rectTransform, 1114, 0, 486, 900);
        pauseRail.transform.SetAsFirstSibling();
        Label(pause, "M1307_PauseMark", "ALL TIME", 14, Gold, 1161, 115, 392, 26);
        Label(pause, "M1307_PauseTitle", "게임 메뉴", 42, Ivory, 1161, 153, 392, 65);
        Label(pause, "M1307_PauseNote", "진행 중인 이야기가 일시 정지되었습니다.", 16, Ivory, 1161, 223, 392, 34);
        Configure(Action("resumeButton"), pause, "계속하기", "RESUME", 1161, 290, 392, 88);
        Configure(Action("titleButton"), pause, "타이틀로 돌아가기", "RETURN TO TITLE", 1161, 396, 392, 88);
        Configure(Action("gameQuitButton"), pause, "게임 종료", "EXIT GAME", 1161, 502, 392, 88);

        var confirmation = Layer("confirmation");
        confirmation.GetComponent<Image>().color = Color.clear;
        var legacyDialog = confirmation.Find("Dialog");
        if (legacyDialog != null && legacyDialog.TryGetComponent<Image>(out var legacySurface))
            legacySurface.enabled = false;
        var scrim = Picture(confirmation, "M1307_ConfirmationScrim", new Color32(16, 23, 25, 184));
        Box(scrim.rectTransform, 0, 0, 1600, 900);
        scrim.raycastTarget = true;
        scrim.transform.SetAsFirstSibling();
        var panel = Picture(confirmation, "M1307_ConfirmationPanel", Rail);
        Box(panel.rectTransform, 450, 301, 700, 298);
        panel.transform.SetSiblingIndex(1);
        Label(confirmation, "M1307_ConfirmationMark", "ALL TIME", 13, Gold, 490, 327, 620, 26);
        Label(confirmation, "M1307_ConfirmationHeading", "게임 종료", 33, Ivory, 490, 356, 620, 48);
        var message = (TMP_Text)bindings.FindProperty("confirmationText").objectReferenceValue;
        message.transform.SetParent(confirmation, false);
        message.transform.SetAsLastSibling();
        Box(message.rectTransform, 490, 415, 620, 63);
        Style(message, 20, Ivory);
        Configure(Action("cancelButton"), confirmation, "취소", null, 814, 514, 142, 53);
        Configure(Action("confirmButton"), confirmation, "확인", null, 968, 514, 142, 53);
        SetButtonColors(Action("cancelButton"), new Color32(53, 88, 85, 255));
        SetButtonColors(Action("confirmButton"), new Color32(89, 61, 57, 255));
        bindings.FindProperty("confirmationHeading").objectReferenceValue = confirmation.Find("M1307_ConfirmationHeading").GetComponent<TMP_Text>();
        bindings.FindProperty("confirmationActionLabel").objectReferenceValue = Action("confirmButton").GetComponentInChildren<TMP_Text>(true);
        bindings.ApplyModifiedPropertiesWithoutUndo();

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
    }

    private static void Configure(Button button, Transform parent, string korean, string english, float x, float y, float width, float height)
    {
        var rect = (RectTransform)button.transform;
        rect.SetAsLastSibling();
        Box(rect, x, y, width, height);
        var graphic = button.GetComponent<Image>();
        graphic.sprite = null;
        SetButtonColors(button, Card);
        var text = button.GetComponentInChildren<TMP_Text>(true);
        Style(text, width > 200 ? 28 : 19, Ivory);
        text.text = korean;
        bool utility = korean == "기록" || korean == "설정";
        bool exit = korean == "종료";
        var iconName = korean switch
        {
            "새 게임" => "New", "이어하기" => "Play", "불러오기" => "Load",
            "기록" => "Records", "설정" => "Settings", "종료" => "Quit",
            "계속하기" => "Play", "타이틀로 돌아가기" => "Home", "게임 종료" => "Quit", _ => null
        };
        float textInset = english != null ? 74 : 22;
        if (utility || exit) text.alignment = TextAlignmentOptions.Center;
        Box(text.rectTransform, textInset, utility ? 51 : english == null ? 0 : 10,
            width - textInset - 22, utility ? 35 : english == null ? height : 45, width, height);
        if (english != null)
            Label(rect, "M1307_English", english, 12, Ivory, textInset, 55, width - textInset - 22, 23, width, height);
        else rect.Find("M1307_English")?.gameObject.SetActive(false);
        if (iconName != null)
        {
            var icon = Texture(rect, "M1307_Icon", $"TitleIcon{iconName}V4.png");
            icon.color = new Color32(131, 183, 173, 255);
            float size = utility ? 28 : exit ? 20 : 34;
            Box(icon.rectTransform, utility ? (width - size) / 2 : exit ? width - 30 : 15,
                utility ? 17 : (height - size) / 2, size, size, width, height);
        }
        // The shared sprite already carries its gold color. Multiplying it by gold
        // darkens the line below the required contrast against the selected fill.
        var outline = Picture(rect, "M1307_Focus", Color.white);
        outline.sprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/_Project/Art/UI/M13/B_focus.png");
        outline.type = Image.Type.Sliced;
        Box(outline.rectTransform, 3, 3, width - 6, height - 6, width, height);
        outline.transform.SetAsLastSibling();
        var state = button.GetComponent<ProjectAllTime.VN.Dialogue.M13SharedControlState>() ??
            button.gameObject.AddComponent<ProjectAllTime.VN.Dialogue.M13SharedControlState>();
        state.Configure(outline.gameObject, null);
    }

    private static void Rule(Transform root, string name, float x, float y, float width)
    {
        var line = Picture(root, name, new Color32(70, 86, 84, 255));
        Box(line.rectTransform, x, y, width, 1);
    }

    private static void SetButtonColors(Button button, Color background)
    {
        button.image.color = Color.white;
        button.targetGraphic = button.image;
        button.transition = Selectable.Transition.ColorTint;
        var colors = button.colors;
        colors.normalColor = background;
        colors.highlightedColor = Color.Lerp(background, new Color32(83, 127, 120, 255), .35f);
        colors.selectedColor = Color.Lerp(background, new Color32(83, 127, 120, 255), .22f);
        colors.pressedColor = Color.Lerp(background, Color.black, .25f);
        colors.disabledColor = new Color32(35, 42, 44, 255);
        button.colors = colors;
    }

    private static void PrepareActionContainer(Button button, Transform root)
    {
        for (var current = button.transform.parent; current != null && current != root; current = current.parent)
        {
            if (current.TryGetComponent<LayoutGroup>(out var layout)) layout.enabled = false;
            Box((RectTransform)current, 0, 0, 1600, 900);
        }
    }

    private static Image Picture(Transform parent, string name, Color color)
    {
        var child = parent.Find(name);
        var image = child != null ? child.GetComponent<Image>() : new GameObject(name, typeof(RectTransform), typeof(Image)).GetComponent<Image>();
        image.transform.SetParent(parent, false);
        image.color = color;
        image.raycastTarget = false;
        return image;
    }

    private static RawImage Texture(Transform parent, string name, string asset)
    {
        var child = parent.Find(name);
        var image = child != null ? child.GetComponent<RawImage>() :
            new GameObject(name, typeof(RectTransform), typeof(RawImage)).GetComponent<RawImage>();
        image.transform.SetParent(parent, false);
        image.texture = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/_Project/Art/UI/M13/" + asset);
        image.raycastTarget = false;
        return image;
    }

    private static void Label(Transform parent, string name, string value, float size, Color color, float x, float y, float width, float height, float parentWidth = 1600, float parentHeight = 900)
    {
        var child = parent.Find(name);
        var text = child != null ? child.GetComponent<TMP_Text>() : new GameObject(name, typeof(RectTransform), typeof(TextMeshProUGUI)).GetComponent<TMP_Text>();
        text.transform.SetParent(parent, false);
        Style(text, size, color);
        text.text = value;
        Box(text.rectTransform, x, y, width, height, parentWidth, parentHeight);
    }

    private static void Style(TMP_Text text, float size, Color color)
    {
        text.font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/_Project/Fonts/Pretendard/Pretendard-Medium SDF.asset");
        text.fontSize = size * 1.2f;
        text.enableAutoSizing = false;
        text.alignment = TextAlignmentOptions.MidlineLeft;
        text.color = color;
        text.raycastTarget = false;
    }

    private static void Box(RectTransform rect, float x, float y, float width, float height, float parentWidth = 1600, float parentHeight = 900)
    {
        rect.anchorMin = new Vector2(x / parentWidth, 1 - (y + height) / parentHeight);
        rect.anchorMax = new Vector2((x + width) / parentWidth, 1 - y / parentHeight);
        rect.offsetMin = rect.offsetMax = Vector2.zero;
    }
}
