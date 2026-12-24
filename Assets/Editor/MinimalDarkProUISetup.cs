using UnityEngine;
using UnityEngine.UI;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using TMPro;

public static class MinimalDarkProUISetup
{
    private static readonly Color ColBg       = new Color(0.067f, 0.075f, 0.094f, 1f); // #111318
    private static readonly Color ColGameBg   = new Color(0.051f, 0.059f, 0.078f, 1f); // #0D0F14
    private static readonly Color ColCard     = new Color(0.090f, 0.102f, 0.129f, 1f); // #171A21
    private static readonly Color ColHudCard  = new Color(0.078f, 0.090f, 0.122f, 0.92f); // #14171F
    private static readonly Color ColBorder   = new Color(0.149f, 0.169f, 0.212f, 1f); // #262B36
    private static readonly Color ColAccent   = new Color(0.220f, 0.741f, 0.973f, 1f); // #38BDF8
    private static readonly Color ColWhite    = new Color(0.973f, 0.980f, 0.988f, 1f); // #F8FAFC
    private static readonly Color ColMuted    = new Color(0.580f, 0.639f, 0.722f, 1f); // #94A3B8
    private static readonly Color ColDim      = new Color(0.392f, 0.455f, 0.545f, 1f); // #64748B
    private static readonly Color ColDarkText = new Color(0.059f, 0.090f, 0.165f, 1f); // #0F172A

    [MenuItem("Tools/Rhythm Game/Apply Starlight Subculture UI")]
    public static void ApplyStarlightAll()
    {
        ApplyAll();
    }

    [MenuItem("Tools/Rhythm Game/Apply Minimal Dark Pro UI")]
    public static void ApplyAll()
    {
        ApplyMenuScene();
        ApplyPlayScene();
        EditorSceneManager.OpenScene("Assets/Scenes/MenuScene.unity", OpenSceneMode.Single);
        Debug.Log("[MinimalDarkProUISetup] MenuScene & PlayScene updated to Starlight Subculture UI!");
    }

    public static void ApplyMenuScene()
    {
        var scene = EditorSceneManager.OpenScene("Assets/Scenes/MenuScene.unity", OpenSceneMode.Single);
        if (Camera.main != null) Camera.main.backgroundColor = ColBg;

        var font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/Fonts/A몬스터 SDF.asset");
        EnsureSpriteImport("Assets/Sprite/Starlight/StarlightBg.png");
        EnsureSpriteImport("Assets/Sprite/Starlight/GlassPanelFrame.png", new Vector4(48, 48, 48, 48));
        var starlightBg = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprite/Starlight/StarlightBg.png");
        var glassFrame  = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprite/Starlight/GlassPanelFrame.png");

        var menuMgr = Object.FindObjectOfType<MenuManager>();
        var canvas = Object.FindObjectOfType<Canvas>();
        if (menuMgr == null || canvas == null)
        {
            Debug.LogError("[MinimalDarkProUISetup] MenuManager or Canvas not found in MenuScene.");
            return;
        }

        ConfigureCanvasScaler(canvas);

        for (int i = canvas.transform.childCount - 1; i >= 0; i--)
            Object.DestroyImmediate(canvas.transform.GetChild(i).gameObject);

        // ==================== 1. MAIN MENU PANEL ====================
        var mainPanel = MakePanel("MainMenuPanel", canvas.transform, starlightBg != null ? Color.white : ColBg);
        if (starlightBg != null) mainPanel.GetComponent<Image>().sprite = starlightBg;
        Stretch(mainPanel.GetComponent<RectTransform>());

        var mainBox = MakePanel("CenterContainer", mainPanel.transform, Color.clear);
        var mainBoxRt = mainBox.GetComponent<RectTransform>();
        mainBoxRt.anchorMin = new Vector2(0.5f, 0.5f);
        mainBoxRt.anchorMax = new Vector2(0.5f, 0.5f);
        mainBoxRt.sizeDelta = new Vector2(640, 440);

        var titleTmp = MakeText("TitleText", mainBox.transform, font, "연습용리듬게임", 64, FontStyles.Bold, ColWhite, TextAlignmentOptions.Center);
        titleTmp.characterSpacing = 4f;
        var titleRt = titleTmp.rectTransform;
        titleRt.anchorMin = new Vector2(0, 0.68f); titleRt.anchorMax = new Vector2(1, 0.96f);
        titleRt.offsetMin = Vector2.zero; titleRt.offsetMax = Vector2.zero;

        var subTmp = MakeText("SubtitleText", mainBox.transform, font, "4K RHYTHM PRACTICE", 20, FontStyles.Normal, ColMuted, TextAlignmentOptions.Center);
        subTmp.characterSpacing = 6f;
        var subRt = subTmp.rectTransform;
        subRt.anchorMin = new Vector2(0, 0.55f); subRt.anchorMax = new Vector2(1, 0.67f);
        subRt.offsetMin = Vector2.zero; subRt.offsetMax = Vector2.zero;

        var accentLine = MakePanel("AccentLine", mainBox.transform, ColAccent);
        var alRt = accentLine.GetComponent<RectTransform>();
        alRt.anchorMin = new Vector2(0.5f, 0.5f); alRt.anchorMax = new Vector2(0.5f, 0.5f);
        alRt.anchoredPosition = new Vector2(0, 8);
        alRt.sizeDelta = new Vector2(84, 3);

        var mainPlayBtnGo = MakePanel("PlayButton", mainBox.transform, ColWhite);
        var mpRt = mainPlayBtnGo.GetComponent<RectTransform>();
        mpRt.anchorMin = new Vector2(0.5f, 0.5f); mpRt.anchorMax = new Vector2(0.5f, 0.5f);
        mpRt.anchoredPosition = new Vector2(0, -64);
        mpRt.sizeDelta = new Vector2(300, 60);
        var mainPlayBtn = mainPlayBtnGo.AddComponent<Button>();
        mainPlayBtn.targetGraphic = mainPlayBtnGo.GetComponent<Image>();
        UnityEventTools.AddPersistentListener(mainPlayBtn.onClick, menuMgr.OpenSongSelect);
        var mpTxt = MakeText("Label", mainPlayBtnGo.transform, font, "플레이", 24, FontStyles.Bold, ColDarkText, TextAlignmentOptions.Center);
        Stretch(mpTxt.rectTransform);

        // UI Theme Switcher Button
        var themeBtnGo = MakePanel("ThemeButton", mainBox.transform, ColCard);
        var tbRt = themeBtnGo.GetComponent<RectTransform>();
        tbRt.anchorMin = new Vector2(0.5f, 0.5f); tbRt.anchorMax = new Vector2(0.5f, 0.5f);
        tbRt.anchoredPosition = new Vector2(0, -134);
        tbRt.sizeDelta = new Vector2(300, 50);
        AddHairlineOutline(themeBtnGo, ColAccent, 1.5f);
        var themeBtn = themeBtnGo.AddComponent<Button>();
        themeBtn.targetGraphic = themeBtnGo.GetComponent<Image>();
        UnityEventTools.AddPersistentListener(themeBtn.onClick, menuMgr.ToggleUITheme);
        var tbTxt = MakeText("Label", themeBtnGo.transform, font, "UI 테마 : 스타라이트", 19, FontStyles.Bold, ColWhite, TextAlignmentOptions.Center);
        Stretch(tbTxt.rectTransform);

        var editorBtnGo = MakePanel("EditorButton", mainBox.transform, ColCard);
        var ebRt = editorBtnGo.GetComponent<RectTransform>();
        ebRt.anchorMin = new Vector2(0.5f, 0.5f); ebRt.anchorMax = new Vector2(0.5f, 0.5f);
        ebRt.anchoredPosition = new Vector2(0, -200);
        ebRt.sizeDelta = new Vector2(300, 50);
        AddHairlineOutline(editorBtnGo, ColBorder, 1.5f);
        var editorBtn = editorBtnGo.AddComponent<Button>();
        editorBtn.targetGraphic = editorBtnGo.GetComponent<Image>();
        UnityEventTools.AddPersistentListener(editorBtn.onClick, menuMgr.OpenChartEditor);
        var ebTxt = MakeText("Label", editorBtnGo.transform, font, "채보 만들기", 20, FontStyles.Normal, ColMuted, TextAlignmentOptions.Center);
        Stretch(ebTxt.rectTransform);
        editorBtnGo.SetActive(false);

        // Quit Button (.exe 종료용)
        var quitBtnGo = MakePanel("QuitButton", mainBox.transform, ColCard);
        var qbRt = quitBtnGo.GetComponent<RectTransform>();
        qbRt.anchorMin = new Vector2(0.5f, 0.5f); qbRt.anchorMax = new Vector2(0.5f, 0.5f);
        qbRt.anchoredPosition = new Vector2(0, -200);
        qbRt.sizeDelta = new Vector2(300, 50);
        AddHairlineOutline(quitBtnGo, ColBorder, 1.5f);
        var quitBtn = quitBtnGo.AddComponent<Button>();
        quitBtn.targetGraphic = quitBtnGo.GetComponent<Image>();
        UnityEventTools.AddPersistentListener(quitBtn.onClick, menuMgr.QuitGame);
        var qbTxt = MakeText("Label", quitBtnGo.transform, font, "게임 종료", 19, FontStyles.Normal, ColMuted, TextAlignmentOptions.Center);
        Stretch(qbTxt.rectTransform);

        // ==================== 2. SONG SELECT PANEL ====================
        var songPanel = MakePanel("SongSelectPanel", canvas.transform, starlightBg != null ? Color.white : ColBg);
        if (starlightBg != null) songPanel.GetComponent<Image>().sprite = starlightBg;
        Stretch(songPanel.GetComponent<RectTransform>());

        // Header Bar
        var header = MakePanel("HeaderBar", songPanel.transform, Color.clear);
        var hRt = header.GetComponent<RectTransform>();
        hRt.anchorMin = new Vector2(0, 1); hRt.anchorMax = new Vector2(1, 1);
        hRt.pivot = new Vector2(0.5f, 1);
        hRt.anchoredPosition = new Vector2(0, -32);
        hRt.sizeDelta = new Vector2(-160, 68);

        var hTitle = MakeText("HeaderTitle", header.transform, font, "SONG SELECT", 22, FontStyles.Bold, ColMuted, TextAlignmentOptions.MidlineLeft);
        hTitle.characterSpacing = 5f;
        var htRt = hTitle.rectTransform;
        htRt.anchorMin = new Vector2(0, 0); htRt.anchorMax = new Vector2(0.5f, 1);
        htRt.offsetMin = Vector2.zero; htRt.offsetMax = Vector2.zero;

        var backBtnGo = MakePanel("BackButton", header.transform, ColCard);
        var bkRt = backBtnGo.GetComponent<RectTransform>();
        bkRt.anchorMin = new Vector2(1, 0.5f); bkRt.anchorMax = new Vector2(1, 0.5f);
        bkRt.pivot = new Vector2(1, 0.5f);
        bkRt.sizeDelta = new Vector2(170, 42);
        AddHairlineOutline(backBtnGo, ColBorder, 1.5f);
        var backBtn = backBtnGo.AddComponent<Button>();
        backBtn.targetGraphic = backBtnGo.GetComponent<Image>();
        UnityEventTools.AddPersistentListener(backBtn.onClick, menuMgr.ShowMainMenu);
        var bkTxt = MakeText("Label", backBtnGo.transform, font, "ESC  뒤로가기", 16, FontStyles.Normal, ColMuted, TextAlignmentOptions.Center);
        Stretch(bkTxt.rectTransform);

        var headerLine = MakePanel("HeaderDivider", header.transform, ColBorder);
        var hlRt = headerLine.GetComponent<RectTransform>();
        hlRt.anchorMin = new Vector2(0, 0); hlRt.anchorMax = new Vector2(1, 0);
        hlRt.pivot = new Vector2(0.5f, 0);
        hlRt.sizeDelta = new Vector2(0, 1.5f);

        // Center Content Area
        var content = MakePanel("ContentArea", songPanel.transform, Color.clear);
        var cRt = content.GetComponent<RectTransform>();
        cRt.anchorMin = Vector2.zero; cRt.anchorMax = Vector2.one;
        cRt.offsetMin = new Vector2(80, 96);
        cRt.offsetMax = new Vector2(-80, -124);

        // Left Column: Song List
        var listWrap = MakePanel("SongListWrap", content.transform, Color.clear);
        var lwRt = listWrap.GetComponent<RectTransform>();
        lwRt.anchorMin = new Vector2(0, 0.1f); lwRt.anchorMax = new Vector2(0.56f, 0.9f);
        lwRt.offsetMin = Vector2.zero; lwRt.offsetMax = Vector2.zero;

        var listTopLine = MakePanel("TopDivider", listWrap.transform, ColBorder);
        var ltlRt = listTopLine.GetComponent<RectTransform>();
        ltlRt.anchorMin = new Vector2(0, 1); ltlRt.anchorMax = new Vector2(1, 1);
        ltlRt.pivot = new Vector2(0.5f, 1);
        ltlRt.sizeDelta = new Vector2(0, 1.5f);

        var listContainer = new GameObject("SongListContainer", typeof(RectTransform), typeof(VerticalLayoutGroup));
        listContainer.transform.SetParent(listWrap.transform, false);
        var lcRt = listContainer.GetComponent<RectTransform>();
        lcRt.anchorMin = Vector2.zero; lcRt.anchorMax = Vector2.one;
        lcRt.offsetMin = Vector2.zero; lcRt.offsetMax = new Vector2(0, -2);
        var vlg = listContainer.GetComponent<VerticalLayoutGroup>();
        vlg.childControlWidth = true;
        vlg.childControlHeight = true;
        vlg.childForceExpandWidth = true;
        vlg.childForceExpandHeight = false;
        vlg.spacing = 0f;

        // Right Column: Detail & Difficulty Card
        var detailCard = MakePanel("DetailCard", content.transform, glassFrame != null ? Color.white : ColCard);
        if (glassFrame != null)
        {
            var dcImg = detailCard.GetComponent<Image>();
            dcImg.sprite = glassFrame;
            dcImg.type = Image.Type.Sliced;
        }
        else
        {
            AddHairlineOutline(detailCard, ColBorder, 2f);
        }
        var dcRt = detailCard.GetComponent<RectTransform>();
        dcRt.anchorMin = new Vector2(0.60f, 0.08f); dcRt.anchorMax = new Vector2(1f, 0.92f);
        dcRt.offsetMin = Vector2.zero; dcRt.offsetMax = Vector2.zero;

        var dcPad = new GameObject("Inner", typeof(RectTransform), typeof(VerticalLayoutGroup));
        dcPad.transform.SetParent(detailCard.transform, false);
        var dcpRt = dcPad.GetComponent<RectTransform>();
        dcpRt.anchorMin = Vector2.zero; dcpRt.anchorMax = Vector2.one;
        dcpRt.offsetMin = new Vector2(36, 32); dcpRt.offsetMax = new Vector2(-36, -32);
        var dcVlg = dcPad.GetComponent<VerticalLayoutGroup>();
        dcVlg.childControlWidth = true;
        dcVlg.childControlHeight = true;
        dcVlg.childForceExpandWidth = true;
        dcVlg.childForceExpandHeight = false;
        dcVlg.spacing = 18f;

        var dTitle = MakeText("DetailTitle", dcPad.transform, font, "Milkyway Fantasia", 32, FontStyles.Bold, ColWhite, TextAlignmentOptions.MidlineLeft);
        dTitle.gameObject.AddComponent<LayoutElement>().preferredHeight = 46f;

        var dArtist = MakeText("DetailArtist", dcPad.transform, font, "Eno (feat. ちょこ)", 18, FontStyles.Normal, ColMuted, TextAlignmentOptions.MidlineLeft);
        dArtist.gameObject.AddComponent<LayoutElement>().preferredHeight = 28f;

        var cardDiv = MakePanel("CardDivider", dcPad.transform, ColBorder);
        cardDiv.AddComponent<LayoutElement>().preferredHeight = 1.5f;

        var diffLabel = MakeText("DiffLabel", dcPad.transform, font, "난이도", 17, FontStyles.Bold, ColMuted, TextAlignmentOptions.MidlineLeft);
        diffLabel.gameObject.AddComponent<LayoutElement>().preferredHeight = 24f;

        var diffContainer = new GameObject("DifficultyButtonContainer", typeof(RectTransform), typeof(HorizontalLayoutGroup), typeof(LayoutElement));
        diffContainer.transform.SetParent(dcPad.transform, false);
        diffContainer.GetComponent<LayoutElement>().preferredHeight = 48f;
        var hlg = diffContainer.GetComponent<HorizontalLayoutGroup>();
        hlg.childControlWidth = true;
        hlg.childControlHeight = true;
        hlg.childForceExpandWidth = true;
        hlg.childForceExpandHeight = true;
        hlg.spacing = 12f;

        var dNotes = MakeText("DetailNotes", dcPad.transform, font, "BPM 175   |   NOTES 533", 18, FontStyles.Normal, ColMuted, TextAlignmentOptions.MidlineLeft);
        dNotes.gameObject.AddComponent<LayoutElement>().preferredHeight = 26f;

        var dBest = MakeText("DetailBest", dcPad.transform, font, "BEST  -", 16, FontStyles.Bold, ColAccent, TextAlignmentOptions.MidlineLeft);
        dBest.gameObject.AddComponent<LayoutElement>().preferredHeight = 24f;

        // Scroll Speed Control Row (BPM-independent)
        var speedRow = new GameObject("SpeedControlRow", typeof(RectTransform), typeof(HorizontalLayoutGroup), typeof(LayoutElement));
        speedRow.transform.SetParent(dcPad.transform, false);
        speedRow.GetComponent<LayoutElement>().preferredHeight = 40f;
        var spHlg = speedRow.GetComponent<HorizontalLayoutGroup>();
        spHlg.childControlWidth = true; spHlg.childControlHeight = true;
        spHlg.childForceExpandWidth = false; spHlg.childForceExpandHeight = true;
        spHlg.spacing = 10f;

        var spLbl = MakeText("SpeedLabel", speedRow.transform, font, "노트 속도", 16, FontStyles.Bold, ColMuted, TextAlignmentOptions.MidlineLeft);
        spLbl.gameObject.AddComponent<LayoutElement>().flexibleWidth = 1f;

        var minusBtnGo = MakePanel("SpeedMinusBtn", speedRow.transform, ColBg);
        minusBtnGo.AddComponent<LayoutElement>().preferredWidth = 44f;
        AddHairlineOutline(minusBtnGo, ColBorder, 1.5f);
        var minusBtn = minusBtnGo.AddComponent<Button>();
        minusBtn.targetGraphic = minusBtnGo.GetComponent<Image>();
        UnityEventTools.AddPersistentListener(minusBtn.onClick, menuMgr.DecreaseScrollSpeed);
        var minusTxt = MakeText("Label", minusBtnGo.transform, font, "-", 22, FontStyles.Bold, ColWhite, TextAlignmentOptions.Center);
        Stretch(minusTxt.rectTransform);

        var speedValTxt = MakeText("SpeedValue", speedRow.transform, font, "8.0", 20, FontStyles.Bold, ColAccent, TextAlignmentOptions.Center);
        speedValTxt.gameObject.AddComponent<LayoutElement>().preferredWidth = 76f;

        var plusBtnGo = MakePanel("SpeedPlusBtn", speedRow.transform, ColBg);
        plusBtnGo.AddComponent<LayoutElement>().preferredWidth = 44f;
        AddHairlineOutline(plusBtnGo, ColBorder, 1.5f);
        var plusBtn = plusBtnGo.AddComponent<Button>();
        plusBtn.targetGraphic = plusBtnGo.GetComponent<Image>();
        UnityEventTools.AddPersistentListener(plusBtn.onClick, menuMgr.IncreaseScrollSpeed);
        var plusTxt = MakeText("Label", plusBtnGo.transform, font, "+", 22, FontStyles.Bold, ColWhite, TextAlignmentOptions.Center);
        Stretch(plusTxt.rectTransform);

        // Judgement Offset Control Row (+-ms)
        var offsetRow = new GameObject("OffsetControlRow", typeof(RectTransform), typeof(HorizontalLayoutGroup), typeof(LayoutElement));
        offsetRow.transform.SetParent(dcPad.transform, false);
        offsetRow.GetComponent<LayoutElement>().preferredHeight = 40f;
        var ofHlg = offsetRow.GetComponent<HorizontalLayoutGroup>();
        ofHlg.childControlWidth = true; ofHlg.childControlHeight = true;
        ofHlg.childForceExpandWidth = false; ofHlg.childForceExpandHeight = true;
        ofHlg.spacing = 10f;

        var ofLbl = MakeText("OffsetLabel", offsetRow.transform, font, "판정 싱크", 16, FontStyles.Bold, ColMuted, TextAlignmentOptions.MidlineLeft);
        ofLbl.gameObject.AddComponent<LayoutElement>().flexibleWidth = 1f;

        var ofMinusGo = MakePanel("OffsetMinusBtn", offsetRow.transform, ColBg);
        ofMinusGo.AddComponent<LayoutElement>().preferredWidth = 44f;
        AddHairlineOutline(ofMinusGo, ColBorder, 1.5f);
        var ofMinusBtn = ofMinusGo.AddComponent<Button>();
        ofMinusBtn.targetGraphic = ofMinusGo.GetComponent<Image>();
        UnityEventTools.AddPersistentListener(ofMinusBtn.onClick, menuMgr.DecreaseOffset);
        var ofMinusTxt = MakeText("Label", ofMinusGo.transform, font, "-", 22, FontStyles.Bold, ColWhite, TextAlignmentOptions.Center);
        Stretch(ofMinusTxt.rectTransform);

        var offsetValTxt = MakeText("OffsetValue", offsetRow.transform, font, "0ms", 19, FontStyles.Bold, ColWhite, TextAlignmentOptions.Center);
        offsetValTxt.gameObject.AddComponent<LayoutElement>().preferredWidth = 76f;

        var ofPlusGo = MakePanel("OffsetPlusBtn", offsetRow.transform, ColBg);
        ofPlusGo.AddComponent<LayoutElement>().preferredWidth = 44f;
        AddHairlineOutline(ofPlusGo, ColBorder, 1.5f);
        var ofPlusBtn = ofPlusGo.AddComponent<Button>();
        ofPlusBtn.targetGraphic = ofPlusGo.GetComponent<Image>();
        UnityEventTools.AddPersistentListener(ofPlusBtn.onClick, menuMgr.IncreaseOffset);
        var ofPlusTxt = MakeText("Label", ofPlusGo.transform, font, "+", 22, FontStyles.Bold, ColWhite, TextAlignmentOptions.Center);
        Stretch(ofPlusTxt.rectTransform);

        var spacer = new GameObject("Spacer", typeof(RectTransform), typeof(LayoutElement));
        spacer.transform.SetParent(dcPad.transform, false);
        spacer.GetComponent<LayoutElement>().flexibleHeight = 1f;

        var songPlayBtnGo = MakePanel("PlayButton", dcPad.transform, ColWhite);
        songPlayBtnGo.AddComponent<LayoutElement>().preferredHeight = 58f;
        var songPlayBtn = songPlayBtnGo.AddComponent<Button>();
        songPlayBtn.targetGraphic = songPlayBtnGo.GetComponent<Image>();
        UnityEventTools.AddPersistentListener(songPlayBtn.onClick, menuMgr.PlaySelectedChart);
        var spTxt = MakeText("Label", songPlayBtnGo.transform, font, "플레이", 22, FontStyles.Bold, ColDarkText, TextAlignmentOptions.Center);
        Stretch(spTxt.rectTransform);

        // Footer Bar
        var footer = MakePanel("FooterBar", songPanel.transform, Color.clear);
        var fRt = footer.GetComponent<RectTransform>();
        fRt.anchorMin = new Vector2(0, 0); fRt.anchorMax = new Vector2(1, 0);
        fRt.pivot = new Vector2(0.5f, 0);
        fRt.anchoredPosition = new Vector2(0, 24);
        fRt.sizeDelta = new Vector2(-160, 48);

        var footerLine = MakePanel("FooterDivider", footer.transform, ColBorder);
        var flRt = footerLine.GetComponent<RectTransform>();
        flRt.anchorMin = new Vector2(0, 1); flRt.anchorMax = new Vector2(1, 1);
        flRt.pivot = new Vector2(0.5f, 1);
        flRt.sizeDelta = new Vector2(0, 1.5f);

        var fLeft = MakeText("FooterInfo", footer.transform, font, "4K  ·  Milkyway Fantasia", 16, FontStyles.Normal, ColDim, TextAlignmentOptions.MidlineLeft);
        var fltRt = fLeft.rectTransform;
        fltRt.anchorMin = new Vector2(0, 0); fltRt.anchorMax = new Vector2(0.6f, 1);
        fltRt.offsetMin = Vector2.zero; fltRt.offsetMax = Vector2.zero;

        var fRight = MakeText("FooterKeys", footer.transform, font, "D   F   J   K", 16, FontStyles.Bold, ColDim, TextAlignmentOptions.MidlineRight);
        var frtRt = fRight.rectTransform;
        frtRt.anchorMin = new Vector2(0.6f, 0); frtRt.anchorMax = new Vector2(1, 1);
        frtRt.offsetMin = Vector2.zero; frtRt.offsetMax = Vector2.zero;

        // Wire MenuManager
        menuMgr.mainMenuPanel = mainPanel;
        menuMgr.songSelectPanel = songPanel;
        menuMgr.uiFont = font;
        menuMgr.songListContainer = listContainer.transform;
        menuMgr.difficultyButtonContainer = diffContainer.transform;
        menuMgr.detailTitleText = dTitle;
        menuMgr.detailArtistText = dArtist;
        menuMgr.detailNotesText = dNotes;
        menuMgr.detailBestText = dBest;
        menuMgr.speedValueText = speedValTxt;
        menuMgr.offsetValueText = offsetValTxt;
        menuMgr.footerInfoText = fLeft;
        menuMgr.playButton = songPlayBtn;
        menuMgr.mainMenuBgImage = mainPanel.GetComponent<Image>();
        menuMgr.songSelectBgImage = songPanel.GetComponent<Image>();
        menuMgr.detailCardImage = detailCard.GetComponent<Image>();
        menuMgr.themeButtonLabel = tbTxt;
        menuMgr.starlightBgSprite = starlightBg;
        menuMgr.starlightGlassSprite = glassFrame;
        menuMgr.songDropdown = null;
        menuMgr.chartDropdown = null;

        if (menuMgr.songEvents.Count >= 1)
        {
            menuMgr.songEvents[0].displayTitle = "Milkyway Fantasia";
            menuMgr.songEvents[0].artist = "Eno (feat. ちょこ)";
            menuMgr.songEvents[0].bpm = 175;
            menuMgr.songEvents[0].previewStartMs = 56000;
        }
        if (menuMgr.songEvents.Count >= 2)
        {
            menuMgr.songEvents[1].displayTitle = "Cosmic Sensation";
            menuMgr.songEvents[1].artist = "Eno (feat. ころねぽち)";
            menuMgr.songEvents[1].bpm = 188;
            menuMgr.songEvents[1].previewStartMs = 42000;
        }

        mainPanel.SetActive(true);
        songPanel.SetActive(false);

        EditorUtility.SetDirty(menuMgr);
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
    }

    [MenuItem("Tools/Rhythm Game/Apply PlayScene Gear-Docked UI")]
    public static void ApplyPlayScene()
    {
        var scene = EditorSceneManager.OpenScene("Assets/Scenes/PlayScene.unity", OpenSceneMode.Single);
        if (Camera.main != null) Camera.main.backgroundColor = ColGameBg;

        var font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/Fonts/A몬스터 SDF.asset");
        var squareSprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprite/Square.png");
        EnsureSpriteImport("Assets/Sprite/Starlight/StarlightBg.png");
        EnsureSpriteImport("Assets/Sprite/Starlight/StarlightGear.png");
        EnsureSpriteImport("Assets/Sprite/Starlight/GlassPanelFrame.png", new Vector4(48, 48, 48, 48));
        EnsureSpriteImport("Assets/Sprite/IIDX/IidxClassicGear.png");
        EnsureSpriteImport("Assets/Sprite/IIDX/IidxWhiteNote.png");
        EnsureSpriteImport("Assets/Sprite/IIDX/IidxBlueNote.png");
        EnsureSpriteImport("Assets/Sprite/IIDX/IidxLeftBlueNote.png");
        EnsureSpriteImport("Assets/Sprite/IIDX/IidxRightRedNote.png");
        var starlightBg    = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprite/Starlight/StarlightBg.png");
        var starlightGear  = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprite/Starlight/StarlightGear.png");
        var minimalGear    = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprite/Gear.png");
        var glassFrame     = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprite/Starlight/GlassPanelFrame.png");
        var iidxGear       = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprite/IIDX/IidxClassicGear.png");
        var iidxWhiteNote  = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprite/IIDX/IidxWhiteNote.png");
        var iidxBlueNote   = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprite/IIDX/IidxBlueNote.png");
        var iidxLeftBlue   = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprite/IIDX/IidxLeftBlueNote.png");
        var iidxRightRed   = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprite/IIDX/IidxRightRedNote.png");

        var noteMgr = Object.FindObjectOfType<NoteManager>();
        var canvas = Object.FindObjectOfType<Canvas>();
        if (noteMgr == null || canvas == null)
        {
            Debug.LogError("[MinimalDarkProUISetup] NoteManager or Canvas not found in PlayScene.");
            return;
        }

        // ==================== 0. 4+2 SHIFT PLAYFIELD SETUP ====================
        float laneStep = 1.455f;
        float[] laneXs = { -3.6375f, -2.1825f, -0.7275f, 0.7275f, 2.1825f, 3.6375f };

        GameObject playfield = GameObject.Find("--- Playfield ---");
        if (playfield != null)
        {
            // ActiveGearFrame (moves left/right on shift)
            Transform gearFrameTf = playfield.transform.Find("ActiveGearFrame");
            if (gearFrameTf == null)
            {
                var gf = new GameObject("ActiveGearFrame");
                gf.transform.SetParent(playfield.transform, false);
                gf.transform.position = Vector3.zero;
                gearFrameTf = gf.transform;
            }
            else
            {
                gearFrameTf.position = Vector3.zero;
            }

            // Reparent GearBackground, KeyBeams, JudgeLine into ActiveGearFrame (preserving world pos)
            string[] movableNames = { "GearBackground", "KeyBeams", "JudgeLine" };
            foreach (var mName in movableNames)
            {
                Transform found = playfield.transform.Find(mName) ?? gearFrameTf.Find(mName);
                if (found != null && found.parent != gearFrameTf)
                    found.SetParent(gearFrameTf, true);
            }

            // Align KeyBeam_0..3 to center 4 lanes inside ActiveGearFrame
            Transform kbParent = gearFrameTf.Find("KeyBeams");
            if (kbParent != null)
            {
                for (int i = 0; i < 4; i++)
                {
                    Transform kb = kbParent.Find($"KeyBeam_{i}");
                    if (kb != null)
                    {
                        Vector3 p = kb.position;
                        p.x = laneXs[i + 1];
                        kb.position = p;
                    }
                }
            }

            // Assign StarlightGear sprite to GearBackground (original Gear.png remains untouched)
            Transform gearBgTf = gearFrameTf.Find("GearBackground");
            SpriteRenderer gearBgSr = null;
            if (gearBgTf != null)
            {
                gearBgSr = gearBgTf.GetComponent<SpriteRenderer>();
                if (gearBgSr != null && starlightGear != null)
                {
                    gearBgSr.sprite = starlightGear;
                    gearBgSr.color = Color.white;
                }
            }

            // Add StarlightBackground behind Playfield (1920x1080 @ PPU 100 = 19.2 x 10.8 world units)
            Transform oldBg = playfield.transform.Find("StarlightBackground");
            if (oldBg != null) Object.DestroyImmediate(oldBg.gameObject);
            GameObject starlightBgObj = null;
            if (starlightBg != null)
            {
                starlightBgObj = new GameObject("StarlightBackground");
                starlightBgObj.transform.SetParent(playfield.transform, false);
                starlightBgObj.transform.position = new Vector3(0f, 0f, 1f);
                starlightBgObj.transform.localScale = Vector3.one;
                var bsr = starlightBgObj.AddComponent<SpriteRenderer>();
                bsr.sprite = starlightBg;
                bsr.color = Color.white;
                bsr.sortingOrder = -10;
            }

            noteMgr.gearBackgroundRenderer = gearBgSr;
            noteMgr.starlightBackgroundObj = starlightBgObj;
            noteMgr.starlightGearSprite = starlightGear;
            noteMgr.minimalGearSprite = minimalGear;
            noteMgr.iidxGearSprite = iidxGear;
            noteMgr.starlightGlassSprite = glassFrame;
            noteMgr.iidxWhiteNoteSprite = iidxWhiteNote;
            noteMgr.iidxBlueNoteSprite = iidxBlueNote;
            noteMgr.iidxLeftBlueNoteSprite = iidxLeftBlue;
            noteMgr.iidxRightRedNoteSprite = iidxRightRed;

            // Static SideTracks behind ActiveGearFrame
            Transform sideTracks = playfield.transform.Find("SideTracks");
            if (sideTracks != null) Object.DestroyImmediate(sideTracks.gameObject);
            var stObj = new GameObject("SideTracks");
            stObj.transform.SetParent(playfield.transform, false);

            noteMgr.leftSideTrackRenderer = CreateSideTrack("LeftSideTrack", stObj.transform, squareSprite, laneXs[0], new Color(0.937f, 0.267f, 0.267f, 0.18f));
            noteMgr.rightSideTrackRenderer = CreateSideTrack("RightSideTrack", stObj.transform, squareSprite, laneXs[5], new Color(0.231f, 0.510f, 0.965f, 0.18f));

            // Ensure 6 Lanes (Lane_0 ~ Lane_5) under Lanes
            Transform lanesParent = playfield.transform.Find("Lanes");
            if (lanesParent == null)
            {
                var lp = new GameObject("Lanes");
                lp.transform.SetParent(playfield.transform, false);
                lanesParent = lp.transform;
            }

            Transform[] sixLanes = new Transform[6];
            for (int i = 0; i < 6; i++)
            {
                Transform lt = lanesParent.Find($"Lane_{i}");
                if (lt == null)
                {
                    var lo = new GameObject($"Lane_{i}");
                    lo.transform.SetParent(lanesParent, false);
                    lt = lo.transform;
                }
                lt.position = new Vector3(laneXs[i], 5f, 0f);
                sixLanes[i] = lt;
            }

            noteMgr.activeGearFrame = gearFrameTf;
            noteMgr.lanes = sixLanes;
            noteMgr.laneStepWidth = laneStep;
            noteMgr.sideNoteSprite = squareSprite;

            // Ensure new side note PNGs are imported as Single Sprites and assign them
            EnsureSpriteImport("Assets/Sprite/RNote.png");
            EnsureSpriteImport("Assets/Sprite/SideBNote.png");
            noteMgr.redSideNoteSprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprite/RNote.png");
            noteMgr.blueSideNoteSprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprite/SideBNote.png");
        }

        ConfigureCanvasScaler(canvas);

        for (int i = canvas.transform.childCount - 1; i >= 0; i--)
            Object.DestroyImmediate(canvas.transform.GetChild(i).gameObject);

        Color colGreat = new Color(0.290f, 0.871f, 0.502f, 1f); // #4ADE80
        Color colGood  = new Color(0.980f, 0.800f, 0.082f, 1f); // #FACC15
        Color colMiss  = new Color(0.973f, 0.443f, 0.443f, 1f); // #F87171

        // ==================== 1. LEFT DOCKED STATS CARD (Frosted Glass Frame) ====================
        var leftCard = MakePanel("LeftDockedCard", canvas.transform, glassFrame != null ? Color.white : ColHudCard);
        if (glassFrame != null)
        {
            var lImg = leftCard.GetComponent<Image>();
            lImg.sprite = glassFrame;
            lImg.type = Image.Type.Sliced;
        }
        else
        {
            AddHairlineOutline(leftCard, ColBorder, 1.5f);
        }
        var lcRt = leftCard.GetComponent<RectTransform>();
        lcRt.anchorMin = new Vector2(0.5f, 0.5f); lcRt.anchorMax = new Vector2(0.5f, 0.5f);
        lcRt.pivot = new Vector2(1f, 0.5f);
        lcRt.anchoredPosition = new Vector2(-515, 0);
        lcRt.sizeDelta = new Vector2(260, 444);

        var leftInner = new GameObject("Inner", typeof(RectTransform), typeof(VerticalLayoutGroup));
        leftInner.transform.SetParent(leftCard.transform, false);
        var liRt = leftInner.GetComponent<RectTransform>();
        liRt.anchorMin = Vector2.zero; liRt.anchorMax = Vector2.one;
        liRt.offsetMin = new Vector2(22, 22); liRt.offsetMax = new Vector2(-22, -22);
        var liVlg = leftInner.GetComponent<VerticalLayoutGroup>();
        liVlg.childControlWidth = true; liVlg.childControlHeight = true;
        liVlg.childForceExpandWidth = true; liVlg.childForceExpandHeight = false;
        liVlg.spacing = 6f;

        var scoreLbl = MakeText("ScoreLabel", leftInner.transform, font, "SCORE", 14, FontStyles.Bold, ColDim, TextAlignmentOptions.MidlineLeft);
        scoreLbl.characterSpacing = 3f;
        scoreLbl.gameObject.AddComponent<LayoutElement>().preferredHeight = 20f;

        var hudScore = MakeText("HudScore", leftInner.transform, font, "0", 36, FontStyles.Bold, ColWhite, TextAlignmentOptions.MidlineLeft);
        hudScore.gameObject.AddComponent<LayoutElement>().preferredHeight = 46f;

        var accSpacer = new GameObject("Spacer1", typeof(RectTransform), typeof(LayoutElement));
        accSpacer.transform.SetParent(leftInner.transform, false);
        accSpacer.GetComponent<LayoutElement>().preferredHeight = 6f;

        var accLbl = MakeText("AccLabel", leftInner.transform, font, "ACCURACY", 14, FontStyles.Bold, ColDim, TextAlignmentOptions.MidlineLeft);
        accLbl.characterSpacing = 3f;
        accLbl.gameObject.AddComponent<LayoutElement>().preferredHeight = 20f;

        var hudAcc = MakeText("HudAccuracy", leftInner.transform, font, "100.00%", 26, FontStyles.Bold, ColAccent, TextAlignmentOptions.MidlineLeft);
        hudAcc.gameObject.AddComponent<LayoutElement>().preferredHeight = 36f;

        var divSpacer1 = new GameObject("Spacer2", typeof(RectTransform), typeof(LayoutElement));
        divSpacer1.transform.SetParent(leftInner.transform, false);
        divSpacer1.GetComponent<LayoutElement>().preferredHeight = 8f;

        var leftDiv = MakePanel("Divider", leftInner.transform, ColBorder);
        leftDiv.AddComponent<LayoutElement>().preferredHeight = 1.5f;

        var divSpacer2 = new GameObject("Spacer3", typeof(RectTransform), typeof(LayoutElement));
        divSpacer2.transform.SetParent(leftInner.transform, false);
        divSpacer2.GetComponent<LayoutElement>().preferredHeight = 8f;

        var hudPerfCnt  = MakeStatRow("PerfRow",  leftInner.transform, font, "PERF",  ColAccent);
        var hudGreatCnt = MakeStatRow("GreatRow", leftInner.transform, font, "GREAT", colGreat);
        var hudGoodCnt  = MakeStatRow("GoodRow",  leftInner.transform, font, "GOOD",  colGood);
        var hudMissCnt  = MakeStatRow("MissRow",  leftInner.transform, font, "MISS",  colMiss);

        var speedDiv = MakePanel("SpeedDivider", leftInner.transform, ColBorder);
        speedDiv.AddComponent<LayoutElement>().preferredHeight = 1.5f;

        var hudSpeed = MakeText("HudSpeed", leftInner.transform, font, $"SPEED {GameSession.NoteScrollSpeed:F1}", 16, FontStyles.Bold, ColMuted, TextAlignmentOptions.MidlineLeft);
        hudSpeed.gameObject.AddComponent<LayoutElement>().preferredHeight = 28f;

        // ==================== 2. RIGHT CHARACTER PORTRAIT CARD ====================
        EnsureSpriteImport("Assets/Sprite/character_normal.png");
        EnsureSpriteImport("Assets/Sprite/character_weak.png");
        EnsureSpriteImport("Assets/Sprite/character_laugh.png");
        var charNormal = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprite/character_normal.png");
        var charWeak   = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprite/character_weak.png");
        var charLaugh  = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprite/character_laugh.png");

        var charCard = MakePanel("RightCharacterCard", canvas.transform, glassFrame != null ? Color.white : ColHudCard);
        if (glassFrame != null)
        {
            var cImg = charCard.GetComponent<Image>();
            cImg.sprite = glassFrame;
            cImg.type = Image.Type.Sliced;
        }
        else
        {
            AddHairlineOutline(charCard, ColBorder, 1.5f);
        }
        var ccRt = charCard.GetComponent<RectTransform>();
        ccRt.anchorMin = new Vector2(0.5f, 0.5f); ccRt.anchorMax = new Vector2(0.5f, 0.5f);
        ccRt.pivot = new Vector2(0f, 0.5f);
        ccRt.anchoredPosition = new Vector2(515, 0);
        ccRt.sizeDelta = new Vector2(260, 260);

        var portraitGo = new GameObject("CharacterPortrait", typeof(RectTransform), typeof(Image));
        portraitGo.transform.SetParent(charCard.transform, false);
        var pRt = portraitGo.GetComponent<RectTransform>();
        pRt.anchorMin = Vector2.zero; pRt.anchorMax = Vector2.one;
        pRt.offsetMin = new Vector2(12, 12); pRt.offsetMax = new Vector2(-12, -12);
        var portraitImg = portraitGo.GetComponent<Image>();
        portraitImg.sprite = charNormal;
        portraitImg.color = Color.white;
        portraitImg.preserveAspect = true;
        portraitImg.raycastTarget = false;

        // ==================== 3. CENTER COMBO & JUDGEMENT OVERLAY ====================
        var comboNum = MakeText("HudComboNumber", canvas.transform, font, "0", 78, FontStyles.Bold, ColWhite, TextAlignmentOptions.Center);
        var cnRt = comboNum.rectTransform;
        cnRt.anchorMin = new Vector2(0.5f, 0.5f); cnRt.anchorMax = new Vector2(0.5f, 0.5f);
        cnRt.anchoredPosition = new Vector2(0, 150);
        cnRt.sizeDelta = new Vector2(400, 96);

        var comboLbl = MakeText("HudComboLabel", canvas.transform, font, "COMBO", 18, FontStyles.Bold, ColMuted, TextAlignmentOptions.Center);
        comboLbl.characterSpacing = 6f;
        var clRt = comboLbl.rectTransform;
        clRt.anchorMin = new Vector2(0.5f, 0.5f); clRt.anchorMax = new Vector2(0.5f, 0.5f);
        clRt.anchoredPosition = new Vector2(0, 96);
        clRt.sizeDelta = new Vector2(300, 30);

        var judgeTxt = MakeText("HudJudgement", canvas.transform, font, "", 34, FontStyles.Bold, ColAccent, TextAlignmentOptions.Center);
        judgeTxt.characterSpacing = 4f;
        var jRt = judgeTxt.rectTransform;
        jRt.anchorMin = new Vector2(0.5f, 0.5f); jRt.anchorMax = new Vector2(0.5f, 0.5f);
        jRt.anchoredPosition = new Vector2(0, 12);
        jRt.sizeDelta = new Vector2(400, 56);

        // Ensure EventSystem exists in PlayScene for Pause/Result button clicks
        if (Object.FindObjectOfType<UnityEngine.EventSystems.EventSystem>() == null)
        {
            new GameObject("EventSystem", typeof(UnityEngine.EventSystems.EventSystem), typeof(UnityEngine.EventSystems.StandaloneInputModule));
        }

        // Wire NoteManager
        noteMgr.uiFont = font;
        noteMgr.hudSongTitleText = null;
        noteMgr.hudScoreText = hudScore;
        noteMgr.hudAccuracyText = hudAcc;
        noteMgr.hudDifficultyText = null;
        noteMgr.hudTimeText = null;
        noteMgr.hudProgressFill = null;
        noteMgr.hudComboNumberText = comboNum;
        noteMgr.hudComboLabelText = comboLbl;
        noteMgr.hudJudgementText = judgeTxt;
        noteMgr.hudPerfectCountText = hudPerfCnt;
        noteMgr.hudGreatCountText = hudGreatCnt;
        noteMgr.hudGoodCountText = hudGoodCnt;
        noteMgr.hudMissCountText = hudMissCnt;
        noteMgr.hudSpeedText = hudSpeed;
        noteMgr.hudShiftStateText = null;
        noteMgr.characterPortraitImage = portraitImg;
        noteMgr.leftDockedCardImage = leftCard.GetComponent<Image>();
        noteMgr.rightCharacterCardImage = charCard.GetComponent<Image>();
        noteMgr.mikuNormalSprite = charNormal;
        noteMgr.mikuWeakSprite = charWeak;
        noteMgr.mikuLaughSprite = charLaugh;
        noteMgr.scoreText = null;
        noteMgr.comboText = null;
        noteMgr.judgementText = null;

        EditorUtility.SetDirty(noteMgr);
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        Debug.Log("[MinimalDarkProUISetup] PlayScene updated to 4+2 Shift Gear UI!");
    }

    private static void EnsureSpriteImport(string assetPath, Vector4? sliceBorder = null)
    {
        var importer = AssetImporter.GetAtPath(assetPath) as TextureImporter;
        if (importer != null)
        {
            bool dirty = false;
            if (importer.textureType != TextureImporterType.Sprite)
            {
                importer.textureType = TextureImporterType.Sprite;
                importer.spriteImportMode = SpriteImportMode.Single;
                importer.spritePixelsPerUnit = 100f;
                dirty = true;
            }
            if (sliceBorder.HasValue && importer.spriteBorder != sliceBorder.Value)
            {
                importer.spriteBorder = sliceBorder.Value;
                dirty = true;
            }
            if (dirty) importer.SaveAndReimport();
        }
    }

    private static SpriteRenderer CreateSideTrack(string name, Transform parent, Sprite sprite, float xPos, Color color)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent, false);
        go.transform.position = new Vector3(xPos, 0f, 0f);
        go.transform.localScale = new Vector3(0.567f, 3.94f, 1f); // ~1.45 x 10.09 world units
        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        sr.color = color;
        sr.sortingOrder = -2;
        return sr;
    }

    private static TextMeshProUGUI MakeStatRow(string name, Transform parent, TMP_FontAsset font, string label, Color labelColor)
    {
        var row = new GameObject(name, typeof(RectTransform), typeof(LayoutElement));
        row.transform.SetParent(parent, false);
        row.GetComponent<LayoutElement>().preferredHeight = 30f;

        var lbl = MakeText("Label", row.transform, font, label, 16, FontStyles.Bold, labelColor, TextAlignmentOptions.MidlineLeft);
        var lRt = lbl.rectTransform;
        lRt.anchorMin = new Vector2(0, 0); lRt.anchorMax = new Vector2(0.55f, 1);
        lRt.offsetMin = Vector2.zero; lRt.offsetMax = Vector2.zero;

        var val = MakeText("Value", row.transform, font, "0", 18, FontStyles.Bold, ColWhite, TextAlignmentOptions.MidlineRight);
        var vRt = val.rectTransform;
        vRt.anchorMin = new Vector2(0.55f, 0); vRt.anchorMax = new Vector2(1, 1);
        vRt.offsetMin = Vector2.zero; vRt.offsetMax = Vector2.zero;

        return val;
    }

    private static void ConfigureCanvasScaler(Canvas canvas)
    {
        var scaler = canvas.GetComponent<CanvasScaler>();
        if (scaler == null) scaler = canvas.gameObject.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        scaler.matchWidthOrHeight = 0.5f;
    }

    private static void Stretch(RectTransform rt)
    {
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
    }

    private static GameObject MakePanel(string name, Transform parent, Color color)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(Image));
        go.transform.SetParent(parent, false);
        go.GetComponent<Image>().color = color;
        return go;
    }

    private static void AddHairlineOutline(GameObject go, Color color, float dist)
    {
        var o = go.AddComponent<Outline>();
        o.effectColor = color;
        o.effectDistance = new Vector2(dist, -dist);
    }

    private static TextMeshProUGUI MakeText(string name, Transform parent, TMP_FontAsset font, string txt, float size, FontStyles style, Color color, TextAlignmentOptions align)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(TextMeshProUGUI));
        go.transform.SetParent(parent, false);
        var tmp = go.GetComponent<TextMeshProUGUI>();
        if (font != null) tmp.font = font;
        tmp.text = txt;
        tmp.fontSize = size;
        tmp.fontStyle = style;
        tmp.color = color;
        tmp.alignment = align;
        tmp.raycastTarget = false;
        return tmp;
    }
}
