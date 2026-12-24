using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;
using FMODUnity;
using FMOD.Studio;

[Serializable]
public class PlayableSongEntry
{
    public string songTitle;         // Charts 폴더명과 동일하게 입력 (예: "1번")
    public string displayTitle;      // UI 표시용 곡 제목 (비어있으면 songTitle 사용)
    public string artist;            // 아티스트명
    public int bpm;                  // 표시용 BPM (0이면 채보 JSON에서 자동 읽음)
    public int previewStartMs;       // 미리듣기 시작 시간(ms), 0이면 기본값 자동 적용
    public EventReference fmodEvent; // 해당 곡의 FMOD 이벤트

    public string GetDisplayTitle()
    {
        return string.IsNullOrEmpty(displayTitle) ? songTitle : displayTitle;
    }
}

public class MenuManager : MonoBehaviour
{
    [Header("Feature Flags")]
    public bool enableChartEditor = false;
    public bool enableAudioPreview = true;
    [Range(0.1f, 1f)] public float previewVolume = 0.65f;

    [Header("UI Panels")]
    public GameObject mainMenuPanel;
    public GameObject songSelectPanel;

    [Header("Minimal Dark Pro UI")]
    public TMP_FontAsset uiFont;
    public Transform songListContainer;
    public Transform difficultyButtonContainer;
    public TMP_Text detailTitleText;
    public TMP_Text detailArtistText;
    public TMP_Text detailNotesText;
    public TMP_Text detailBestText;
    public TMP_Text speedValueText;
    public TMP_Text offsetValueText;
    public TMP_Text footerInfoText;
    public Button playButton;

    [Header("Theme Switcher")]
    public Image mainMenuBgImage;
    public Image songSelectBgImage;
    public Image detailCardImage;
    public TMP_Text themeButtonLabel;
    public Sprite starlightBgSprite;
    public Sprite starlightGlassSprite;

    [Header("Legacy Dropdown UI (Optional)")]
    public TMP_Dropdown songDropdown;
    public TMP_Dropdown chartDropdown;

    [Header("Song Library")]
    public List<PlayableSongEntry> songEvents = new List<PlayableSongEntry>();

    private static readonly string[] DifficultyOrder = { "easy", "normal", "hard", "expert", "master" };

    private static readonly Color ColRowNormal = new Color(0.067f, 0.075f, 0.094f, 0f);
    private static readonly Color ColRowSelected = new Color(0.110f, 0.125f, 0.161f, 1f);
    private static readonly Color ColAccent = new Color(0.220f, 0.741f, 0.973f, 1f);       // #38BDF8
    private static readonly Color ColTextBright = new Color(0.973f, 0.980f, 0.988f, 1f);   // #F8FAFC
    private static readonly Color ColTextMuted = new Color(0.580f, 0.639f, 0.722f, 1f);    // #94A3B8
    private static readonly Color ColTextDim = new Color(0.392f, 0.455f, 0.545f, 1f);      // #64748B
    private static readonly Color ColBtnDark = new Color(0.067f, 0.075f, 0.094f, 1f);      // #111318
    private static readonly Color ColBorder = new Color(0.149f, 0.169f, 0.212f, 1f);       // #262B36
    private static readonly Color ColDarkText = new Color(0.043f, 0.055f, 0.078f, 1f);     // #0B0E14

    private readonly List<string> currentChartPaths = new List<string>();
    private readonly List<string> currentDiffNames = new List<string>();
    private readonly List<GameObject> spawnedSongRows = new List<GameObject>();
    private readonly List<GameObject> spawnedDiffButtons = new List<GameObject>();

    private int selectedSongIndex = 0;
    private int selectedChartIndex = 0;

    private EventInstance previewInstance;
    private int previewingSongIndex = -1;

    private void Start()
    {
        if (songDropdown != null)
            songDropdown.onValueChanged.AddListener(OnSongSelected);

        UpdateSpeedText();
        UpdateOffsetText();
        ApplyTheme();

        if (GameSession.openSongSelectOnLoad)
        {
            GameSession.openSongSelectOnLoad = false;
            selectedSongIndex = GameSession.lastSelectedSongIndex;
            OpenSongSelect();
        }
        else
        {
            ShowMainMenu();
        }
    }

    private void OnDestroy()
    {
        StopPreview();
    }

    private void Update()
    {
        if (songSelectPanel != null && songSelectPanel.activeSelf)
        {
            if (Input.GetKeyDown(KeyCode.Escape))
                ShowMainMenu();
            else if (Input.GetKeyDown(KeyCode.Alpha1) || Input.GetKeyDown(KeyCode.Minus) || Input.GetKeyDown(KeyCode.DownArrow))
                DecreaseScrollSpeed();
            else if (Input.GetKeyDown(KeyCode.Alpha2) || Input.GetKeyDown(KeyCode.Equals) || Input.GetKeyDown(KeyCode.UpArrow))
                IncreaseScrollSpeed();
            else if (Input.GetKeyDown(KeyCode.LeftBracket))
                DecreaseOffset();
            else if (Input.GetKeyDown(KeyCode.RightBracket))
                IncreaseOffset();
        }
    }

    public void DecreaseScrollSpeed()
    {
        GameSession.AdjustScrollSpeed(-GameSession.ScrollSpeedStep);
        UpdateSpeedText();
    }

    public void IncreaseScrollSpeed()
    {
        GameSession.AdjustScrollSpeed(GameSession.ScrollSpeedStep);
        UpdateSpeedText();
    }

    public void DecreaseOffset()
    {
        GameSession.AdjustOffsetMs(-GameSession.OffsetStepMs);
        UpdateOffsetText();
    }

    public void IncreaseOffset()
    {
        GameSession.AdjustOffsetMs(GameSession.OffsetStepMs);
        UpdateOffsetText();
    }

    private void UpdateSpeedText()
    {
        if (speedValueText != null)
            speedValueText.text = $"{GameSession.NoteScrollSpeed:F1}";
    }

    private void UpdateOffsetText()
    {
        if (offsetValueText != null)
        {
            int ms = GameSession.JudgementOffsetMs;
            offsetValueText.text = ms > 0 ? $"+{ms}ms" : $"{ms}ms";
        }
    }

    // [플레이] 버튼: 노래 선택창 열기
    public void OpenSongSelect()
    {
        if (mainMenuPanel != null) mainMenuPanel.SetActive(false);
        if (songSelectPanel != null) songSelectPanel.SetActive(true);
        UpdateSpeedText();
        UpdateOffsetText();
        RefreshSongList();
    }

    // [뒤로가기] 버튼
    public void ShowMainMenu()
    {
        StopPreview();
        if (mainMenuPanel != null) mainMenuPanel.SetActive(true);
        if (songSelectPanel != null) songSelectPanel.SetActive(false);
    }

    // [UI 테마 변경] 버튼
    public void ToggleUITheme()
    {
        GameSession.ToggleTheme();
        ApplyTheme();
    }

    public void ApplyTheme()
    {
        UITheme theme = GameSession.CurrentTheme;
        bool isStarlight = (theme == UITheme.Starlight);

        if (themeButtonLabel != null)
        {
            if (theme == UITheme.Starlight) themeButtonLabel.text = "UI 테마 : 스타라이트";
            else if (theme == UITheme.MinimalDark) themeButtonLabel.text = "UI 테마 : 미니멀 다크";
            else themeButtonLabel.text = "UI 테마 : IIDX 클래식";
        }

        Color fallbackBg = (theme == UITheme.IidxClassic) ? new Color(0.04f, 0.04f, 0.05f, 1f) : ColBtnDark;

        if (mainMenuBgImage != null)
        {
            mainMenuBgImage.sprite = isStarlight ? starlightBgSprite : null;
            mainMenuBgImage.color = (isStarlight && starlightBgSprite != null) ? Color.white : fallbackBg;
        }

        if (songSelectBgImage != null)
        {
            songSelectBgImage.sprite = isStarlight ? starlightBgSprite : null;
            songSelectBgImage.color = (isStarlight && starlightBgSprite != null) ? Color.white : fallbackBg;
        }

        if (detailCardImage != null)
        {
            if (isStarlight && starlightGlassSprite != null)
            {
                detailCardImage.sprite = starlightGlassSprite;
                detailCardImage.type = Image.Type.Sliced;
                detailCardImage.color = Color.white;
                var ol = detailCardImage.GetComponent<Outline>();
                if (ol != null) ol.enabled = false;
            }
            else
            {
                detailCardImage.sprite = null;
                detailCardImage.type = Image.Type.Simple;
                detailCardImage.color = (theme == UITheme.IidxClassic)
                    ? new Color(0.065f, 0.070f, 0.085f, 1f)
                    : new Color(0.090f, 0.102f, 0.129f, 1f);
                var ol = detailCardImage.GetComponent<Outline>();
                if (ol == null)
                {
                    ol = detailCardImage.gameObject.AddComponent<Outline>();
                    ol.effectColor = ColBorder;
                    ol.effectDistance = new Vector2(2f, -2f);
                }
                ol.enabled = true;
            }
        }
    }

    // [게임 종료] 버튼
    public void QuitGame()
    {
        StopPreview();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    // [채보 만들기] 버튼
    public void OpenChartEditor()
    {
        if (!enableChartEditor) return;
        StopPreview();
        SceneManager.LoadScene("ChartEditorScene");
    }

    private void StartPreview(int songIndex)
    {
        if (!enableAudioPreview || songIndex < 0 || songIndex >= songEvents.Count) return;
        if (previewingSongIndex == songIndex && previewInstance.isValid()) return;

        StopPreview();

        var entry = songEvents[songIndex];
        if (entry.fmodEvent.IsNull) return;

        previewInstance = RuntimeManager.CreateInstance(entry.fmodEvent);
        previewInstance.setVolume(previewVolume);

        int startMs = entry.previewStartMs;
        if (startMs <= 0)
            startMs = (songIndex == 0) ? 56000 : (songIndex == 1 ? 42000 : 15000);

        previewInstance.setTimelinePosition(startMs);
        previewInstance.start();
        previewingSongIndex = songIndex;
    }

    private void StopPreview()
    {
        if (previewInstance.isValid())
        {
            previewInstance.stop(FMOD.Studio.STOP_MODE.ALLOWFADEOUT);
            previewInstance.release();
        }
        previewingSongIndex = -1;
    }

    // 1단계: 등록된 노래 목록 채우기
    private void RefreshSongList()
    {
        if (songDropdown != null)
        {
            songDropdown.ClearOptions();
            List<string> songTitles = new List<string>();
            foreach (var song in songEvents)
                songTitles.Add(song.GetDisplayTitle());

            if (songTitles.Count == 0)
                songTitles.Add("등록된 노래 없음");

            songDropdown.AddOptions(songTitles);
            songDropdown.SetValueWithoutNotify(0);
        }

        if (songEvents.Count == 0)
        {
            RebuildSongRows();
            RefreshChartList("");
            return;
        }

        selectedSongIndex = Mathf.Clamp(selectedSongIndex, 0, songEvents.Count - 1);
        RebuildSongRows();
        OnSongSelected(selectedSongIndex);
    }

    private void RebuildSongRows()
    {
        if (songListContainer == null) return;

        foreach (var go in spawnedSongRows)
            if (go != null) Destroy(go);
        spawnedSongRows.Clear();

        for (int i = 0; i < songEvents.Count; i++)
        {
            int idx = i;
            PlayableSongEntry entry = songEvents[i];
            bool isSelected = (i == selectedSongIndex);

            GameObject row = new GameObject($"SongRow_{i}", typeof(RectTransform), typeof(Image), typeof(Button), typeof(LayoutElement));
            row.transform.SetParent(songListContainer, false);

            LayoutElement le = row.GetComponent<LayoutElement>();
            le.preferredHeight = 76f;
            le.flexibleWidth = 1f;

            Image bg = row.GetComponent<Image>();
            bg.color = isSelected ? ColRowSelected : ColRowNormal;

            Button btn = row.GetComponent<Button>();
            btn.targetGraphic = bg;
            ColorBlock cb = btn.colors;
            cb.normalColor = Color.white;
            cb.highlightedColor = new Color(1.15f, 1.15f, 1.2f, 1f);
            cb.pressedColor = new Color(0.9f, 0.9f, 0.95f, 1f);
            btn.colors = cb;
            btn.onClick.AddListener(() => OnSongSelected(idx));

            GameObject bar = new GameObject("AccentBar", typeof(RectTransform), typeof(Image));
            bar.transform.SetParent(row.transform, false);
            RectTransform barRt = bar.GetComponent<RectTransform>();
            barRt.anchorMin = new Vector2(0f, 0.2f);
            barRt.anchorMax = new Vector2(0f, 0.8f);
            barRt.pivot = new Vector2(0f, 0.5f);
            barRt.anchoredPosition = new Vector2(14f, 0f);
            barRt.sizeDelta = new Vector2(5f, 0f);
            bar.GetComponent<Image>().color = isSelected ? ColAccent : new Color(0f, 0f, 0f, 0f);

            TMP_Text titleTxt = CreateText("Title", row.transform, entry.GetDisplayTitle(), 24, FontStyles.Bold, isSelected ? ColTextBright : ColTextMuted, TextAlignmentOptions.MidlineLeft);
            RectTransform tRt = titleTxt.rectTransform;
            tRt.anchorMin = new Vector2(0f, 0.45f);
            tRt.anchorMax = new Vector2(0.76f, 0.92f);
            tRt.offsetMin = new Vector2(34f, 0f);
            tRt.offsetMax = new Vector2(-8f, 0f);

            string artistStr = string.IsNullOrEmpty(entry.artist) ? entry.songTitle : entry.artist;
            TMP_Text artistTxt = CreateText("Artist", row.transform, artistStr, 15, FontStyles.Normal, ColTextDim, TextAlignmentOptions.MidlineLeft);
            RectTransform aRt = artistTxt.rectTransform;
            aRt.anchorMin = new Vector2(0f, 0.1f);
            aRt.anchorMax = new Vector2(0.76f, 0.48f);
            aRt.offsetMin = new Vector2(34f, 0f);
            aRt.offsetMax = new Vector2(-8f, 0f);

            string bpmStr = entry.bpm > 0 ? $"{entry.bpm} BPM" : "";
            TMP_Text bpmTxt = CreateText("BPM", row.transform, bpmStr, 17, FontStyles.Normal, isSelected ? ColTextBright : ColTextDim, TextAlignmentOptions.MidlineRight);
            RectTransform bRt = bpmTxt.rectTransform;
            bRt.anchorMin = new Vector2(0.74f, 0f);
            bRt.anchorMax = new Vector2(1f, 1f);
            bRt.offsetMin = new Vector2(0f, 0f);
            bRt.offsetMax = new Vector2(-20f, 0f);

            GameObject div = new GameObject("Divider", typeof(RectTransform), typeof(Image));
            div.transform.SetParent(row.transform, false);
            RectTransform dRt = div.GetComponent<RectTransform>();
            dRt.anchorMin = new Vector2(0f, 0f);
            dRt.anchorMax = new Vector2(1f, 0f);
            dRt.pivot = new Vector2(0.5f, 0f);
            dRt.sizeDelta = new Vector2(0f, 1.5f);
            div.GetComponent<Image>().color = ColBorder;

            spawnedSongRows.Add(row);
        }
    }

    public void OnSongSelected(int songIndex)
    {
        if (songIndex < 0 || songIndex >= songEvents.Count) return;
        selectedSongIndex = songIndex;
        selectedChartIndex = 0;

        if (songDropdown != null)
            songDropdown.SetValueWithoutNotify(songIndex);

        RebuildSongRows();
        RefreshChartList(songEvents[songIndex].songTitle);
        StartPreview(songIndex);
    }

    private void RefreshChartList(string songTitle)
    {
        currentChartPaths.Clear();
        currentDiffNames.Clear();

        if (!string.IsNullOrEmpty(songTitle))
        {
            string songFolderPath = Path.Combine(Application.streamingAssetsPath, "Charts", songTitle);
            if (Directory.Exists(songFolderPath))
            {
                string[] files = Directory.GetFiles(songFolderPath, "*.json");
                Array.Sort(files, CompareDifficultyFiles);
                foreach (string file in files)
                {
                    currentChartPaths.Add(file);
                    currentDiffNames.Add(Path.GetFileNameWithoutExtension(file));
                }
            }
        }

        bool hasCharts = currentChartPaths.Count > 0;
        selectedChartIndex = hasCharts ? Mathf.Clamp(selectedChartIndex, 0, currentChartPaths.Count - 1) : -1;

        if (chartDropdown != null)
        {
            chartDropdown.ClearOptions();
            List<string> opts = hasCharts ? new List<string>(currentDiffNames) : new List<string> { "난이도 없음" };
            chartDropdown.AddOptions(opts);
            chartDropdown.SetValueWithoutNotify(0);
            chartDropdown.interactable = hasCharts;
        }

        RebuildDifficultyButtons();
        UpdateDetailPanel();

        if (playButton != null)
            playButton.interactable = hasCharts;
    }

    private void RebuildDifficultyButtons()
    {
        if (difficultyButtonContainer == null) return;

        foreach (var go in spawnedDiffButtons)
            if (go != null) Destroy(go);
        spawnedDiffButtons.Clear();

        if (currentDiffNames.Count == 0)
        {
            GameObject emptyGo = new GameObject("NoDiff", typeof(RectTransform), typeof(Image), typeof(LayoutElement));
            emptyGo.transform.SetParent(difficultyButtonContainer, false);
            emptyGo.GetComponent<LayoutElement>().flexibleWidth = 1f;
            emptyGo.GetComponent<LayoutElement>().preferredHeight = 44f;
            emptyGo.GetComponent<Image>().color = ColBtnDark;
            TMP_Text txt = CreateText("Label", emptyGo.transform, "채보 없음", 17, FontStyles.Normal, ColTextDim, TextAlignmentOptions.Center);
            StretchFull(txt.rectTransform);
            spawnedDiffButtons.Add(emptyGo);
            return;
        }

        for (int i = 0; i < currentDiffNames.Count; i++)
        {
            int idx = i;
            bool isSel = (i == selectedChartIndex);

            GameObject btnObj = new GameObject($"DiffBtn_{currentDiffNames[i]}", typeof(RectTransform), typeof(Image), typeof(Button), typeof(LayoutElement), typeof(Outline));
            btnObj.transform.SetParent(difficultyButtonContainer, false);

            LayoutElement le = btnObj.GetComponent<LayoutElement>();
            le.flexibleWidth = 1f;
            le.preferredHeight = 44f;

            Image bg = btnObj.GetComponent<Image>();
            bg.color = isSel ? ColAccent : ColBtnDark;

            Outline outline = btnObj.GetComponent<Outline>();
            outline.effectColor = isSel ? ColAccent : ColBorder;
            outline.effectDistance = new Vector2(1.5f, -1.5f);

            Button btn = btnObj.GetComponent<Button>();
            btn.targetGraphic = bg;
            btn.onClick.AddListener(() => OnDifficultySelected(idx));

            TMP_Text label = CreateText("Label", btnObj.transform, currentDiffNames[i].ToUpperInvariant(), 17, FontStyles.Bold, isSel ? ColDarkText : ColTextMuted, TextAlignmentOptions.Center);
            StretchFull(label.rectTransform);

            spawnedDiffButtons.Add(btnObj);
        }
    }

    public void OnDifficultySelected(int chartIndex)
    {
        if (chartIndex < 0 || chartIndex >= currentChartPaths.Count) return;
        selectedChartIndex = chartIndex;

        if (chartDropdown != null)
            chartDropdown.SetValueWithoutNotify(chartIndex);

        RebuildDifficultyButtons();
        UpdateDetailPanel();
    }

    private void UpdateDetailPanel()
    {
        if (selectedSongIndex < 0 || selectedSongIndex >= songEvents.Count) return;
        PlayableSongEntry song = songEvents[selectedSongIndex];

        if (detailTitleText != null)
            detailTitleText.text = song.GetDisplayTitle();

        if (detailArtistText != null)
            detailArtistText.text = string.IsNullOrEmpty(song.artist) ? "" : song.artist;

        if (footerInfoText != null)
            footerInfoText.text = $"4+2K  ·  {song.GetDisplayTitle()}";

        string bestSummary = "BEST  -";
        if (selectedChartIndex >= 0 && selectedChartIndex < currentDiffNames.Count)
        {
            string diff = currentDiffNames[selectedChartIndex].ToUpperInvariant();
            if (GameSession.TryGetRecord(song.songTitle, diff, out int bestScore, out float bestAcc, out string bestRank))
                bestSummary = $"BEST  {bestScore:N0} ({bestRank})  ·  {bestAcc:F2}%";
        }

        if (detailBestText != null)
            detailBestText.text = bestSummary;

        if (detailNotesText != null)
        {
            if (selectedChartIndex >= 0 && selectedChartIndex < currentChartPaths.Count)
            {
                try
                {
                    string json = File.ReadAllText(currentChartPaths[selectedChartIndex]);
                    ChartData data = JsonUtility.FromJson<ChartData>(json);
                    int noteCnt = (data != null && data.notes != null) ? data.notes.Count : 0;
                    int bpmVal = (data != null && data.bpm > 0) ? Mathf.RoundToInt(data.bpm) : song.bpm;
                    string baseLine = $"BPM {bpmVal}   |   NOTES {noteCnt}";
                    detailNotesText.text = (detailBestText == null) ? $"{baseLine}\n{bestSummary}" : baseLine;
                }
                catch
                {
                    detailNotesText.text = "NOTES -";
                }
            }
            else
            {
                detailNotesText.text = "선택 가능한 채보 없음";
            }
        }
    }

    private int CompareDifficultyFiles(string a, string b)
    {
        string nameA = Path.GetFileNameWithoutExtension(a).ToLowerInvariant();
        string nameB = Path.GetFileNameWithoutExtension(b).ToLowerInvariant();
        int idxA = Array.IndexOf(DifficultyOrder, nameA);
        int idxB = Array.IndexOf(DifficultyOrder, nameB);
        if (idxA >= 0 && idxB >= 0) return idxA.CompareTo(idxB);
        if (idxA >= 0) return -1;
        if (idxB >= 0) return 1;
        return string.Compare(nameA, nameB, StringComparison.OrdinalIgnoreCase);
    }

    public void PlaySelectedChart()
    {
        if (songEvents.Count == 0 || currentChartPaths.Count == 0) return;

        int songIdx = (songListContainer != null) ? selectedSongIndex : (songDropdown != null ? songDropdown.value : 0);
        int chartIdx = (difficultyButtonContainer != null) ? selectedChartIndex : (chartDropdown != null ? chartDropdown.value : 0);

        if (songIdx < 0 || songIdx >= songEvents.Count || chartIdx < 0 || chartIdx >= currentChartPaths.Count)
            return;

        StopPreview();

        GameSession.selectedFmodEvent = songEvents[songIdx].fmodEvent;
        GameSession.selectedChartPath = currentChartPaths[chartIdx];
        GameSession.selectedSongKey = songEvents[songIdx].songTitle;
        GameSession.selectedSongTitle = songEvents[songIdx].GetDisplayTitle();
        GameSession.selectedDifficulty = currentDiffNames[chartIdx].ToUpperInvariant();
        GameSession.lastSelectedSongIndex = songIdx;

        SceneManager.LoadScene("PlayScene");
    }

    private TMP_Text CreateText(string name, Transform parent, string text, float fontSize, FontStyles style, Color color, TextAlignmentOptions align)
    {
        GameObject obj = new GameObject(name, typeof(RectTransform), typeof(TextMeshProUGUI));
        obj.transform.SetParent(parent, false);
        TextMeshProUGUI tmp = obj.GetComponent<TextMeshProUGUI>();
        if (uiFont != null) tmp.font = uiFont;
        tmp.text = text;
        tmp.fontSize = fontSize;
        tmp.fontStyle = style;
        tmp.color = color;
        tmp.alignment = align;
        tmp.raycastTarget = false;
        return tmp;
    }

    private static void StretchFull(RectTransform rt)
    {
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
    }
}
