using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using TMPro;

public class NoteManager : MonoBehaviour
{
    public const int TotalLanes = 6; // 0: Left Red, 1~4: Center 4K, 5: Right Blue

    [Header("Playfield References (4+2 Shift)")]
    public GameObject notePrefab;                    // Note_Sample
    public Transform activeGearFrame;                // 좌/우 시프트 시 이동하는 4라인 기어 부모
    public Transform judgeLine;
    public Transform[] lanes = new Transform[6];     // Lane_0(좌 빨강) ~ Lane_5(우 파랑)
    public GameObject[] keyBeams = new GameObject[4]; // KeyBeam_0 ~ KeyBeam_3 (기어와 함께 이동)
    public Sprite blueNoteSprite;                    // BNote.png (중앙 1, 4)
    public Sprite yellowNoteSprite;                  // YNote.png (중앙 2, 3)
    public Sprite redSideNoteSprite;                 // RNote.png (좌측 빨강)
    public Sprite blueSideNoteSprite;                // SideBNote.png (우측 파랑)
    public Sprite sideNoteSprite;                    // 폴백 스프라이트

    [Header("4+2 Shift Settings")]
    public float laneStepWidth = 1.455f;
    public float shiftSmoothSpeed = 24f;
    public KeyCode leftShiftKey = KeyCode.LeftShift;
    public KeyCode leftShiftAltKey = KeyCode.S;
    public KeyCode rightShiftKey = KeyCode.RightShift;
    public KeyCode rightShiftAltKey = KeyCode.L;

    [Header("Minimal Dark Pro HUD (TMP)")]
    public TMP_FontAsset uiFont;
    public TMP_Text hudSongTitleText;
    public TMP_Text hudScoreText;
    public TMP_Text hudAccuracyText;
    public TMP_Text hudDifficultyText;
    public TMP_Text hudTimeText;
    public Image hudProgressFill;
    public TMP_Text hudComboNumberText;
    public TMP_Text hudComboLabelText;
    public TMP_Text hudJudgementText;
    public TMP_Text hudFastSlowText;
    public TMP_Text hudPerfectCountText;
    public TMP_Text hudGreatCountText;
    public TMP_Text hudGoodCountText;
    public TMP_Text hudMissCountText;
    public TMP_Text hudSpeedText;
    public TMP_Text hudShiftStateText;

    [Header("Character Portrait HUD")]
    public Image characterPortraitImage;
    public Sprite mikuNormalSprite;
    public Sprite mikuWeakSprite;
    public Sprite mikuLaughSprite;
    public float weakExpressionDuration = 1.2f;

    [Header("Theme References (Starlight / Minimal Dark / IIDX Classic)")]
    public SpriteRenderer gearBackgroundRenderer;
    public SpriteRenderer leftSideTrackRenderer;
    public SpriteRenderer rightSideTrackRenderer;
    public GameObject starlightBackgroundObj;
    public Image leftDockedCardImage;
    public Image rightCharacterCardImage;
    public Sprite starlightGearSprite;
    public Sprite minimalGearSprite;
    public Sprite iidxGearSprite;
    public Sprite starlightGlassSprite;

    [Header("IIDX Classic Note Sprites")]
    public Sprite iidxWhiteNoteSprite;               // 중앙 1, 4 (하양)
    public Sprite iidxBlueNoteSprite;                // 중앙 2, 3 (파랑)
    public Sprite iidxLeftBlueNoteSprite;            // 왼쪽 추가 레인 (파랑)
    public Sprite iidxRightRedNoteSprite;            // 오른쪽 추가 레인 (빨강)

    [Header("Legacy UI References (Optional)")]
    public Text scoreText;
    public Text comboText;
    public Text judgementText;

    [Header("Gameplay Settings")]
    public float noteSpeed = 8f;
    public float spawnLeadTime = 1.5f;
    public float perfectWindow = 0.05f;
    public float greatWindow = 0.10f;
    public float goodWindow = 0.15f;
    public float holdTickInterval = 0.20f;

    [Header("Key Bindings")]
    public KeyCode[] laneKeys = { KeyCode.D, KeyCode.F, KeyCode.J, KeyCode.K };

    private static readonly Color ColBgDim     = new Color(0.030f, 0.035f, 0.050f, 0.82f);
    private static readonly Color ColCard      = new Color(0.090f, 0.102f, 0.129f, 0.98f); // #171A21
    private static readonly Color ColBtnDark   = new Color(0.067f, 0.075f, 0.094f, 1f);    // #111318
    private static readonly Color ColBorder    = new Color(0.149f, 0.169f, 0.212f, 1f);    // #262B36
    private static readonly Color ColWhite     = new Color(0.973f, 0.980f, 0.988f, 1f);    // #F8FAFC
    private static readonly Color ColDarkText  = new Color(0.059f, 0.090f, 0.165f, 1f);    // #0F172A
    private static readonly Color ColMuted     = new Color(0.580f, 0.639f, 0.722f, 1f);    // #94A3B8
    private static readonly Color ColPerfect   = new Color(0.220f, 0.741f, 0.973f, 1f);    // #38BDF8
    private static readonly Color ColGreat     = new Color(0.290f, 0.871f, 0.502f, 1f);    // #4ADE80
    private static readonly Color ColGood      = new Color(0.980f, 0.800f, 0.082f, 1f);    // #FACC15
    private static readonly Color ColMiss      = new Color(0.973f, 0.443f, 0.443f, 1f);    // #F87171
    private static readonly Color ColFast      = new Color(0.220f, 0.741f, 0.973f, 1f);    // #38BDF8
    private static readonly Color ColSlow      = new Color(0.984f, 0.573f, 0.235f, 1f);    // #FB923C
    private static readonly Color ColSideRed   = new Color(0.937f, 0.267f, 0.267f, 1f);    // #EF4444
    private static readonly Color ColSideBlue  = new Color(0.231f, 0.510f, 0.965f, 1f);    // #3B82F6
    private static readonly Color ColLaneWhite = new Color(0.945f, 0.961f, 0.976f, 1f);    // #F1F5F9
    private static readonly Color ColLaneMint  = new Color(0.204f, 0.827f, 0.600f, 1f);    // #34D399
    private static readonly Color ColBeamCyan  = new Color(0.300f, 0.800f, 1.000f, 0.157f);
    private static readonly Color ColBeamRed   = new Color(0.937f, 0.267f, 0.267f, 0.24f);
    private static readonly Color ColBeamBlue  = new Color(0.231f, 0.510f, 0.965f, 0.24f);

    private RhythmEffects effects;
    private readonly float[] keyBeamAlpha = new float[4];
    private readonly Color[] keyBeamBaseColor = new Color[4];
    private float comboPunchScale = 1f;
    private float judgePunchScale = 1f;
    private float portraitPunchScale = 1f;
    private float weakExpressionTimer = 0f;
    private Sprite currentPortraitSprite;

    private ChartData currentChart;
    private int nextNoteIndex = 0;
    private bool isPlaying = false;
    private bool isPaused = false;
    private bool isFinished = false;
    private double songDuration = 1.0;

    private readonly Queue<Note>[] activeNotes = new Queue<Note>[TotalLanes];
    private readonly Note[] holdingNotes = new Note[TotalLanes];
    private readonly int[] holdingKeyIndex = new int[TotalLanes];
    private readonly double[] nextHoldTickTime = new double[TotalLanes];

    private int shiftOffset = 0;
    private float gearBaseX = 0f;

    private int score = 0;
    private int combo = 0;
    private int maxCombo = 0;
    private int perfectCount = 0;
    private int greatCount = 0;
    private int goodCount = 0;
    private int missCount = 0;
    private int fastCount = 0;
    private int slowCount = 0;
    private int judgedCount = 0;
    private double accuracyWeightedSum = 0.0;
    private float judgementTimer = 0f;

    private GameObject pausePanel;
    private GameObject resultPanel;
    private TMP_FontAsset runtimeFont;

    private void Awake()
    {
        for (int i = 0; i < TotalLanes; i++)
        {
            activeNotes[i] = new Queue<Note>();
            holdingKeyIndex[i] = -1;
        }
    }

    private void Start()
    {
        effects = GetComponent<RhythmEffects>();
        if (effects == null)
            effects = gameObject.AddComponent<RhythmEffects>();

        if (uiFont != null)
            runtimeFont = uiFont;
        else if (hudJudgementText != null && hudJudgementText.font != null)
            runtimeFont = hudJudgementText.font;
        else if (hudScoreText != null && hudScoreText.font != null)
            runtimeFont = hudScoreText.font;
        else
        {
            var anyTmp = FindObjectOfType<TMP_Text>();
            if (anyTmp != null) runtimeFont = anyTmp.font;
        }

        EnsureEventSystem();
        EnsureFastSlowText();
        ApplyPlaySceneTheme();

        if (activeGearFrame != null)
            gearBaseX = activeGearFrame.position.x;

        for (int i = 0; i < keyBeams.Length; i++)
        {
            keyBeamAlpha[i] = 0f;
            keyBeamBaseColor[i] = ColBeamCyan;
            if (keyBeams[i] != null)
                keyBeams[i].SetActive(false);
        }

        // 사용자가 지정한 BPM 무관 고정 스크롤 속도 적용
        noteSpeed = GameSession.NoteScrollSpeed;
        UpdateSpawnLeadTime();

        if (hudSongTitleText != null)
            hudSongTitleText.text = string.IsNullOrEmpty(GameSession.selectedSongTitle) ? "TRACK" : GameSession.selectedSongTitle;
        if (hudDifficultyText != null)
            hudDifficultyText.text = $"4+2K {(string.IsNullOrEmpty(GameSession.selectedDifficulty) ? "EASY" : GameSession.selectedDifficulty)}";
        if (hudSpeedText != null)
            hudSpeedText.text = (GameSession.CurrentTheme == UITheme.IidxClassic) ? $"HI-SPEED {noteSpeed:F1}" : $"SPEED {noteSpeed:F1}";

        UpdateShiftUI();
        UpdateUI("", Color.white, "", Color.clear);
        UpdateCharacterPortrait(true);
        LoadAndStartChart();
    }

    private void OnDestroy()
    {
        if (AudioManager.Instance != null)
            AudioManager.Instance.StopSong();
    }

    private void ApplyPlaySceneTheme()
    {
        UITheme theme = GameSession.CurrentTheme;
        bool isStarlight = (theme == UITheme.Starlight);
        bool isIidx = (theme == UITheme.IidxClassic);

        if (starlightBackgroundObj != null)
            starlightBackgroundObj.SetActive(isStarlight);

        if (Camera.main != null)
            Camera.main.backgroundColor = isIidx ? new Color(0.03f, 0.03f, 0.04f, 1f) : new Color(0.051f, 0.059f, 0.078f, 1f);

        if (gearBackgroundRenderer != null)
        {
            Sprite targetGear = isStarlight ? starlightGearSprite : (isIidx ? iidxGearSprite : minimalGearSprite);
            if (targetGear != null)
            {
                gearBackgroundRenderer.sprite = targetGear;
                gearBackgroundRenderer.color = Color.white;
            }
        }

        // IIDX 테마: 좌측 파랑 / 우측 빨강, 그 외 테마: 좌측 빨강 / 우측 파랑
        if (leftSideTrackRenderer != null)
            leftSideTrackRenderer.color = isIidx ? new Color(0.231f, 0.510f, 0.965f, 0.16f) : new Color(0.937f, 0.267f, 0.267f, 0.18f);
        if (rightSideTrackRenderer != null)
            rightSideTrackRenderer.color = isIidx ? new Color(0.937f, 0.267f, 0.267f, 0.16f) : new Color(0.231f, 0.510f, 0.965f, 0.18f);

        ApplyCardTheme(leftDockedCardImage, isStarlight);

        if (rightCharacterCardImage != null)
        {
            rightCharacterCardImage.gameObject.SetActive(!isIidx);
            if (!isIidx)
                ApplyCardTheme(rightCharacterCardImage, isStarlight);
        }
    }

    private void ApplyCardTheme(Image cardImg, bool isStarlight)
    {
        if (cardImg == null) return;
        if (isStarlight && starlightGlassSprite != null)
        {
            cardImg.sprite = starlightGlassSprite;
            cardImg.type = Image.Type.Sliced;
            cardImg.color = Color.white;
            var ol = cardImg.GetComponent<Outline>();
            if (ol != null) ol.enabled = false;
        }
        else
        {
            cardImg.sprite = null;
            cardImg.type = Image.Type.Simple;
            cardImg.color = new Color(0.078f, 0.090f, 0.122f, 0.92f); // #14171F
            var ol = cardImg.GetComponent<Outline>();
            if (ol == null)
            {
                ol = cardImg.gameObject.AddComponent<Outline>();
                ol.effectColor = ColBorder;
                ol.effectDistance = new Vector2(1.5f, -1.5f);
            }
            ol.enabled = true;
        }
    }

    private void EnsureFastSlowText()
    {
        if (hudFastSlowText != null || hudJudgementText == null) return;

        var go = new GameObject("HudFastSlow", typeof(RectTransform), typeof(TextMeshProUGUI));
        go.transform.SetParent(hudJudgementText.transform.parent, false);
        var tmp = go.GetComponent<TextMeshProUGUI>();
        if (runtimeFont != null) tmp.font = runtimeFont;
        tmp.text = "";
        tmp.fontSize = 18f;
        tmp.fontStyle = FontStyles.Bold;
        tmp.characterSpacing = 3f;
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.raycastTarget = false;

        var rt = tmp.rectTransform;
        rt.anchorMin = new Vector2(0.5f, 0.5f);
        rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = hudJudgementText.rectTransform.anchoredPosition + new Vector2(0f, -34f);
        rt.sizeDelta = new Vector2(260f, 30f);

        hudFastSlowText = tmp;
    }

    private void LoadAndStartChart()
    {
        if (string.IsNullOrEmpty(GameSession.selectedChartPath) || !File.Exists(GameSession.selectedChartPath))
        {
            Debug.LogWarning("선택된 JSON 채보 파일이 없습니다.");
            return;
        }

        string json = File.ReadAllText(GameSession.selectedChartPath);
        currentChart = JsonUtility.FromJson<ChartData>(json);
        if (currentChart == null || currentChart.notes == null)
        {
            Debug.LogError("채보 JSON 파싱에 실패했습니다.");
            return;
        }

        currentChart.notes.Sort((a, b) => a.time.CompareTo(b.time));
        double maxEnd = 120.0;
        if (currentChart.notes.Count > 0)
        {
            maxEnd = 0.0;
            foreach (var n in currentChart.notes)
            {
                double endT = n.time + Math.Max(0.0, n.duration);
                if (endT > maxEnd) maxEnd = endT;
            }
            maxEnd += 2.2;
        }
        songDuration = maxEnd;
        nextNoteIndex = 0;

        if (AudioManager.Instance != null && !GameSession.selectedFmodEvent.IsNull)
        {
            AudioManager.Instance.songEvent = GameSession.selectedFmodEvent;
            AudioManager.Instance.StartSong();
            isPlaying = true;
        }
        else
        {
            Debug.LogError("AudioManager가 없거나 선택된 FMOD 이벤트가 비어 있습니다.");
        }
    }

    private void Update()
    {
        if (isFinished) return;

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            TogglePause();
            return;
        }

        if (isPaused) return;

        UpdateSpeedInput();
        UpdateShiftInput();
        HandleKeyInput();
        UpdateJudgementFade();

        if (!isPlaying || currentChart == null || AudioManager.Instance == null || !AudioManager.Instance.IsPlaying)
            return;

        double currentTime = AudioManager.Instance.EffectiveSongTime;
        UpdateTimeHUD(currentTime);

        while (nextNoteIndex < currentChart.notes.Count &&
               currentChart.notes[nextNoteIndex].time <= currentTime + spawnLeadTime)
        {
            SpawnNote(currentChart.notes[nextNoteIndex], currentTime);
            nextNoteIndex++;
        }

        UpdateHoldingNotes(currentTime);
        CheckMissedNotes(currentTime);

        // 곡 종료 판정 -> 결과 화면 표시
        if (nextNoteIndex >= currentChart.notes.Count && currentTime >= songDuration && !HasAnyRemainingNotes())
        {
            FinishSong();
        }
    }

    private bool HasAnyRemainingNotes()
    {
        for (int i = 0; i < TotalLanes; i++)
        {
            if (holdingNotes[i] != null) return true;
            while (activeNotes[i].Count > 0 && activeNotes[i].Peek() == null)
                activeNotes[i].Dequeue();
            if (activeNotes[i].Count > 0) return true;
        }
        return false;
    }

    public void TogglePause()
    {
        if (isFinished) return;
        SetPaused(!isPaused);
    }

    public void SetPaused(bool pause)
    {
        isPaused = pause;
        if (AudioManager.Instance != null)
            AudioManager.Instance.SetPaused(pause);

        if (pause)
        {
            if (pausePanel == null)
                BuildPausePanel();
            if (pausePanel != null)
                pausePanel.SetActive(true);
        }
        else
        {
            if (pausePanel != null)
                pausePanel.SetActive(false);
        }
    }

    public void RestartSong()
    {
        if (AudioManager.Instance != null)
            AudioManager.Instance.StopSong();
        SceneManager.LoadScene("PlayScene");
    }

    public void ReturnToMenu()
    {
        if (AudioManager.Instance != null)
            AudioManager.Instance.StopSong();
        GameSession.openSongSelectOnLoad = true;
        SceneManager.LoadScene("MenuScene");
    }

    private void FinishSong()
    {
        isFinished = true;
        isPlaying = false;

        if (AudioManager.Instance != null)
            AudioManager.Instance.StopSong();

        double acc = (judgedCount > 0) ? (accuracyWeightedSum / judgedCount) * 100.0 : 100.0;
        string rank = GameSession.CalculateRank(acc);
        string songKey = !string.IsNullOrEmpty(GameSession.selectedSongKey)
            ? GameSession.selectedSongKey
            : (currentChart != null ? currentChart.songTitle : "unknown");
        string diff = string.IsNullOrEmpty(GameSession.selectedDifficulty) ? "EASY" : GameSession.selectedDifficulty;
        bool isNewBest = GameSession.TrySaveRecord(songKey, diff, score, acc, rank);

        BuildAndShowResultPanel(acc, rank, isNewBest);
    }

    private void UpdateSpawnLeadTime()
    {
        spawnLeadTime = Mathf.Max(1.0f, 12.0f / Mathf.Max(1.0f, noteSpeed));
    }

    private void UpdateSpeedInput()
    {
        float delta = 0f;
        if (Input.GetKeyDown(KeyCode.Alpha1) || Input.GetKeyDown(KeyCode.Minus) || Input.GetKeyDown(KeyCode.DownArrow))
            delta = -GameSession.ScrollSpeedStep;
        else if (Input.GetKeyDown(KeyCode.Alpha2) || Input.GetKeyDown(KeyCode.Equals) || Input.GetKeyDown(KeyCode.UpArrow))
            delta = GameSession.ScrollSpeedStep;

        if (Mathf.Abs(delta) < 0.001f) return;

        noteSpeed = GameSession.AdjustScrollSpeed(delta);
        UpdateSpawnLeadTime();

        for (int lane = 0; lane < TotalLanes; lane++)
        {
            foreach (var n in activeNotes[lane])
                if (n != null) n.SetSpeed(noteSpeed);
            if (holdingNotes[lane] != null)
                holdingNotes[lane].SetSpeed(noteSpeed);
        }

        if (hudSpeedText != null)
            hudSpeedText.text = (GameSession.CurrentTheme == UITheme.IidxClassic) ? $"HI-SPEED {noteSpeed:F1}" : $"SPEED {noteSpeed:F1}";
    }

    private void UpdateShiftInput()
    {
        bool leftHeld = Input.GetKey(leftShiftKey) || Input.GetKey(leftShiftAltKey) || Input.GetKey(KeyCode.LeftArrow);
        bool rightHeld = Input.GetKey(rightShiftKey) || Input.GetKey(rightShiftAltKey) || Input.GetKey(KeyCode.RightArrow);

        int newShift = 0;
        if (leftHeld && !rightHeld) newShift = -1;
        else if (rightHeld && !leftHeld) newShift = 1;

        if (newShift != shiftOffset)
        {
            shiftOffset = newShift;
            UpdateShiftUI();
        }

        if (activeGearFrame != null)
        {
            Vector3 pos = activeGearFrame.position;
            float targetX = gearBaseX + shiftOffset * laneStepWidth;
            pos.x = Mathf.Lerp(pos.x, targetX, 1f - Mathf.Exp(-shiftSmoothSpeed * Time.deltaTime));
            activeGearFrame.position = pos;
        }
    }

    private void UpdateShiftUI()
    {
        if (hudShiftStateText == null) return;
        if (shiftOffset < 0)
        {
            hudShiftStateText.text = "◀ LEFT SHIFT";
            hudShiftStateText.color = ColSideRed;
        }
        else if (shiftOffset > 0)
        {
            hudShiftStateText.text = "RIGHT SHIFT ▶";
            hudShiftStateText.color = ColSideBlue;
        }
        else
        {
            hudShiftStateText.text = "CENTER (4K)";
            hudShiftStateText.color = ColPerfect;
        }
    }

    private void UpdateTimeHUD(double currentTime)
    {
        if (hudTimeText != null)
        {
            TimeSpan cur = TimeSpan.FromSeconds(Math.Max(0, currentTime));
            TimeSpan tot = TimeSpan.FromSeconds(Math.Max(1, songDuration));
            hudTimeText.text = $"{cur.Minutes:00}:{cur.Seconds:00} / {tot.Minutes:00}:{tot.Seconds:00}";
        }

        if (hudProgressFill != null)
        {
            hudProgressFill.fillAmount = Mathf.Clamp01((float)(currentTime / Math.Max(1.0, songDuration)));
        }
    }

    private void UpdateJudgementFade()
    {
        float dt = Time.deltaTime;
        float ease = 1f - Mathf.Exp(-18f * dt);

        if (hudComboNumberText != null)
        {
            comboPunchScale = Mathf.Lerp(comboPunchScale, 1f, ease);
            hudComboNumberText.rectTransform.localScale = Vector3.one * comboPunchScale;
        }

        if (hudJudgementText != null)
        {
            judgePunchScale = Mathf.Lerp(judgePunchScale, 1f, ease);
            hudJudgementText.rectTransform.localScale = Vector3.one * judgePunchScale;

            if (judgementTimer > 0f)
            {
                judgementTimer -= dt;
                float alpha = Mathf.Clamp01(judgementTimer / 0.35f);
                Color c = hudJudgementText.color;
                c.a = alpha;
                hudJudgementText.color = c;

                if (hudFastSlowText != null)
                {
                    Color fc = hudFastSlowText.color;
                    fc.a = alpha;
                    hudFastSlowText.color = fc;
                }
            }
        }

        if (characterPortraitImage != null)
        {
            portraitPunchScale = Mathf.Lerp(portraitPunchScale, 1f, ease);
            characterPortraitImage.rectTransform.localScale = Vector3.one * portraitPunchScale;

            if (weakExpressionTimer > 0f)
            {
                weakExpressionTimer -= dt;
                if (weakExpressionTimer <= 0f)
                    UpdateCharacterPortrait();
            }
        }
    }

    private void UpdateCharacterPortrait(bool forceImmediate = false)
    {
        if (characterPortraitImage == null) return;

        Sprite target;
        if (weakExpressionTimer > 0f && mikuWeakSprite != null)
            target = mikuWeakSprite;
        else if (combo >= 100 && mikuLaughSprite != null)
            target = mikuLaughSprite;
        else
            target = mikuNormalSprite;

        if (target != null && (forceImmediate || target != currentPortraitSprite))
        {
            currentPortraitSprite = target;
            characterPortraitImage.sprite = target;
            if (!forceImmediate)
                portraitPunchScale = 1.08f;
        }
    }

    private void HandleKeyInput()
    {
        int count = Mathf.Min(4, laneKeys.Length);
        double currentTime = (AudioManager.Instance != null) ? AudioManager.Instance.EffectiveSongTime : 0.0;

        for (int k = 0; k < count; k++)
        {
            int actualLane = 1 + shiftOffset + k;

            if (k < keyBeams.Length && keyBeams[k] != null)
            {
                bool keyDown = Input.GetKey(laneKeys[k]);
                if (keyDown)
                {
                    keyBeamAlpha[k] = 1f;
                    bool isIidx = (GameSession.CurrentTheme == UITheme.IidxClassic);
                    if (actualLane == 0) keyBeamBaseColor[k] = isIidx ? ColBeamBlue : ColBeamRed;
                    else if (actualLane == 5) keyBeamBaseColor[k] = isIidx ? ColBeamRed : ColBeamBlue;
                    else keyBeamBaseColor[k] = ColBeamCyan;
                }
                else if (keyBeamAlpha[k] > 0f)
                {
                    keyBeamAlpha[k] = Mathf.MoveTowards(keyBeamAlpha[k], 0f, Time.deltaTime / 0.10f);
                }

                bool visible = keyBeamAlpha[k] > 0.001f;
                if (keyBeams[k].activeSelf != visible)
                    keyBeams[k].SetActive(visible);

                if (visible)
                {
                    SpriteRenderer bsr = keyBeams[k].GetComponent<SpriteRenderer>();
                    if (bsr != null)
                    {
                        Color c = keyBeamBaseColor[k];
                        c.a = keyBeamBaseColor[k].a * keyBeamAlpha[k];
                        bsr.color = c;
                    }
                }
            }

            if (!isPlaying) continue;

            if (Input.GetKeyDown(laneKeys[k]))
                JudgeLanePress(actualLane, k, currentTime);

            if (Input.GetKeyUp(laneKeys[k]))
                ReleaseHoldsForKey(k);
        }
    }

    private void JudgeLanePress(int lane, int keyIdx, double currentTime)
    {
        if (lane < 0 || lane >= TotalLanes) return;

        Queue<Note> queue = activeNotes[lane];
        while (queue.Count > 0 && queue.Peek() == null)
            queue.Dequeue();

        if (queue.Count == 0) return;

        Note frontNote = queue.Peek();
        double signedDiff = frontNote.targetTime - currentTime; // > 0: FAST(빨리 누름), < 0: SLOW(늦게 누름)
        double diff = Math.Abs(signedDiff);
        float missWindow = goodWindow + 0.08f;

        if (diff > missWindow) return;

        queue.Dequeue();

        if (diff <= goodWindow)
        {
            ApplyHitJudgement(signedDiff);

            if (effects != null && lane < lanes.Length && lanes[lane] != null && judgeLine != null)
            {
                Vector3 hitPos = new Vector3(lanes[lane].position.x, judgeLine.position.y, 0f);
                effects.SpawnHitEffect(hitPos, GetLaneEffectColor(lane), diff <= perfectWindow);
            }

            if (frontNote.IsLongNote)
            {
                frontNote.StartHold();
                holdingNotes[lane] = frontNote;
                holdingKeyIndex[lane] = keyIdx;
                nextHoldTickTime[lane] = currentTime + holdTickInterval;
            }
            else
            {
                Destroy(frontNote.gameObject);
            }
        }
        else
        {
            Destroy(frontNote.gameObject);
            RegisterMiss();
        }
    }

    private void ReleaseHoldsForKey(int keyIdx)
    {
        for (int lane = 0; lane < TotalLanes; lane++)
        {
            if (holdingNotes[lane] != null && holdingKeyIndex[lane] == keyIdx)
            {
                Destroy(holdingNotes[lane].gameObject);
                holdingNotes[lane] = null;
                holdingKeyIndex[lane] = -1;
            }
        }
    }

    private void UpdateHoldingNotes(double currentTime)
    {
        int minActiveLane = 1 + shiftOffset;
        int maxActiveLane = 4 + shiftOffset;

        for (int lane = 0; lane < TotalLanes; lane++)
        {
            Note holdNote = holdingNotes[lane];
            if (holdNote == null) continue;

            int k = holdingKeyIndex[lane];
            bool keyStillHeld = (k >= 0 && k < laneKeys.Length && Input.GetKey(laneKeys[k]));
            bool laneStillInGear = (lane >= minActiveLane && lane <= maxActiveLane);

            if (!keyStillHeld || !laneStillInGear)
            {
                holdingNotes[lane] = null;
                holdingKeyIndex[lane] = -1;
                Destroy(holdNote.gameObject);
                if (effects != null) effects.UpdateHoldGlow(lane, false, Vector3.zero, Color.white);
                continue;
            }

            if (currentTime >= holdNote.EndTime)
            {
                holdingNotes[lane] = null;
                holdingKeyIndex[lane] = -1;
                Destroy(holdNote.gameObject);
                if (effects != null) effects.UpdateHoldGlow(lane, false, Vector3.zero, Color.white);
                continue;
            }

            if (effects != null && lane < lanes.Length && lanes[lane] != null && judgeLine != null)
            {
                Vector3 holdPos = new Vector3(lanes[lane].position.x, judgeLine.position.y, 0f);
                effects.UpdateHoldGlow(lane, true, holdPos, GetLaneEffectColor(lane));
            }

            if (currentTime >= nextHoldTickTime[lane])
            {
                nextHoldTickTime[lane] += holdTickInterval;
                score += 50;
                combo++;
                if (combo > maxCombo) maxCombo = combo;
                UpdateUI("PERFECT", ColPerfect, "", Color.clear);
            }
        }

        if (effects != null)
        {
            for (int lane = 0; lane < TotalLanes; lane++)
            {
                if (holdingNotes[lane] == null)
                    effects.UpdateHoldGlow(lane, false, Vector3.zero, Color.white);
            }
        }
    }

    private Color GetLaneEffectColor(int lane)
    {
        bool isIidx = (GameSession.CurrentTheme == UITheme.IidxClassic);
        if (lane == 0) return isIidx ? ColSideBlue : ColSideRed;
        if (lane == 5) return isIidx ? ColSideRed : ColSideBlue;
        if (lane == 1 || lane == 4) return ColLaneWhite;
        return isIidx ? ColSideBlue : ColLaneMint;
    }

    private void ApplyHitJudgement(double signedDiff)
    {
        double diff = Math.Abs(signedDiff);
        judgedCount++;

        if (diff <= perfectWindow)
        {
            score += 300;
            combo++;
            if (combo > maxCombo) maxCombo = combo;
            perfectCount++;
            accuracyWeightedSum += 1.0;
            UpdateUI("PERFECT", ColPerfect, "", Color.clear);
        }
        else
        {
            bool isFast = signedDiff > 0.0;
            if (isFast) fastCount++; else slowCount++;
            string fsText = isFast ? "FAST" : "SLOW";
            Color fsCol = isFast ? ColFast : ColSlow;

            if (diff <= greatWindow)
            {
                score += 200;
                combo++;
                if (combo > maxCombo) maxCombo = combo;
                greatCount++;
                accuracyWeightedSum += 0.75;
                UpdateUI("GREAT", ColGreat, fsText, fsCol);
            }
            else
            {
                score += 100;
                combo++;
                if (combo > maxCombo) maxCombo = combo;
                goodCount++;
                accuracyWeightedSum += 0.5;
                UpdateUI("GOOD", ColGood, fsText, fsCol);
            }
        }
    }

    private void RegisterMiss()
    {
        judgedCount++;
        missCount++;
        combo = 0;
        weakExpressionTimer = weakExpressionDuration;
        UpdateCharacterPortrait();
        UpdateUI("MISS", ColMiss, "", Color.clear);
    }

    private void CheckMissedNotes(double currentTime)
    {
        for (int lane = 0; lane < TotalLanes; lane++)
        {
            Queue<Note> queue = activeNotes[lane];
            while (queue.Count > 0)
            {
                Note frontNote = queue.Peek();
                if (frontNote == null)
                {
                    queue.Dequeue();
                    continue;
                }

                if (currentTime - frontNote.targetTime > goodWindow)
                {
                    queue.Dequeue();
                    Destroy(frontNote.gameObject);
                    RegisterMiss();
                }
                else
                {
                    break;
                }
            }
        }
    }

    private void SpawnNote(NoteData data, double currentTime)
    {
        if (data.lane < 0 || data.lane >= lanes.Length || lanes[data.lane] == null || judgeLine == null || notePrefab == null)
            return;

        float spawnY = judgeLine.position.y + (float)(data.time - currentTime) * noteSpeed;
        Vector3 spawnPos = new Vector3(lanes[data.lane].position.x, spawnY, 0f);

        GameObject obj = Instantiate(notePrefab, spawnPos, Quaternion.identity);
        SpriteRenderer sr = obj.GetComponent<SpriteRenderer>();

        Color? customAccent = null;
        bool isIidxTheme = (GameSession.CurrentTheme == UITheme.IidxClassic);

        if (isIidxTheme)
        {
            // IIDX 클래식: 0=파랑, 1&4=하양, 2&3=파랑, 5=빨강
            if (data.lane == 0)
            {
                customAccent = ColSideBlue;
                if (sr != null) { sr.sprite = iidxLeftBlueNoteSprite != null ? iidxLeftBlueNoteSprite : blueSideNoteSprite; sr.color = Color.white; sr.sortingOrder = 3; }
            }
            else if (data.lane == 5)
            {
                customAccent = ColSideRed;
                if (sr != null) { sr.sprite = iidxRightRedNoteSprite != null ? iidxRightRedNoteSprite : redSideNoteSprite; sr.color = Color.white; sr.sortingOrder = 3; }
            }
            else if (data.lane == 1 || data.lane == 4)
            {
                customAccent = ColLaneWhite;
                if (sr != null) { sr.sprite = iidxWhiteNoteSprite != null ? iidxWhiteNoteSprite : blueNoteSprite; sr.color = Color.white; sr.sortingOrder = 3; }
            }
            else
            {
                customAccent = ColSideBlue;
                if (sr != null) { sr.sprite = iidxBlueNoteSprite != null ? iidxBlueNoteSprite : blueSideNoteSprite; sr.color = Color.white; sr.sortingOrder = 3; }
            }
        }
        else if (data.lane == 0 || data.lane == 5)
        {
            Color sideCol = (data.lane == 0) ? ColSideRed : ColSideBlue;
            Sprite dedicatedSide = (data.lane == 0) ? redSideNoteSprite : blueSideNoteSprite;
            customAccent = sideCol;
            if (sr != null)
            {
                if (dedicatedSide != null)
                {
                    sr.sprite = dedicatedSide;
                    sr.color = Color.white;
                }
                else
                {
                    if (sideNoteSprite != null)
                    {
                        sr.sprite = sideNoteSprite;
                        obj.transform.localScale = new Vector3(0.54f, 0.14f, 1f);
                    }
                    sr.color = sideCol;
                }
                sr.sortingOrder = 3;
            }
        }
        else if (sr != null)
        {
            sr.sprite = (data.lane == 1 || data.lane == 4) ? blueNoteSprite : yellowNoteSprite;
            sr.color = Color.white;
            sr.sortingOrder = 3;
        }

        Note note = obj.GetComponent<Note>();
        if (note == null)
            note = obj.AddComponent<Note>();

        note.Init(data.lane, data.time, judgeLine.position.y, noteSpeed, data.duration, customAccent);
        activeNotes[data.lane].Enqueue(note);
    }

    private void UpdateUI(string judgement, Color judgeColor, string fastSlow, Color fastSlowColor)
    {
        double acc = (judgedCount > 0) ? (accuracyWeightedSum / judgedCount) * 100.0 : 100.0;

        if (hudScoreText != null)
            hudScoreText.text = $"{score:N0}";
        if (hudAccuracyText != null)
            hudAccuracyText.text = $"{acc:F2}%";
        if (hudPerfectCountText != null)
            hudPerfectCountText.text = perfectCount.ToString();
        if (hudGreatCountText != null)
            hudGreatCountText.text = greatCount.ToString();
        if (hudGoodCountText != null)
            hudGoodCountText.text = goodCount.ToString();
        if (hudMissCountText != null)
            hudMissCountText.text = missCount.ToString();

        bool showCombo = combo > 0;
        if (hudComboNumberText != null)
        {
            hudComboNumberText.gameObject.SetActive(showCombo);
            hudComboNumberText.text = combo.ToString();
        }
        if (hudComboLabelText != null)
        {
            hudComboLabelText.gameObject.SetActive(showCombo);
        }

        if (hudJudgementText != null)
        {
            hudJudgementText.text = judgement;
            hudJudgementText.color = judgeColor;
            judgementTimer = string.IsNullOrEmpty(judgement) ? 0f : 0.7f;
            if (!string.IsNullOrEmpty(judgement))
            {
                judgePunchScale = 1.22f;
                if (combo > 0) comboPunchScale = 1.20f;
            }
        }

        if (hudFastSlowText != null)
        {
            hudFastSlowText.text = fastSlow;
            hudFastSlowText.color = fastSlowColor;
        }

        UpdateCharacterPortrait();

        if (scoreText != null)
            scoreText.text = $"SCORE: {score}";
        if (comboText != null)
            comboText.text = $"{combo} COMBO";
        if (judgementText != null)
            judgementText.text = judgement;
    }

    // ==================== RUNTIME PAUSE & RESULT OVERLAYS ====================

    private Canvas FindUICanvas()
    {
        Canvas canvas = FindObjectOfType<Canvas>();
        if (canvas != null && canvas.GetComponent<GraphicRaycaster>() == null)
            canvas.gameObject.AddComponent<GraphicRaycaster>();
        return canvas;
    }

    private void EnsureEventSystem()
    {
        if (EventSystem.current == null && FindObjectOfType<EventSystem>() == null)
        {
            var es = new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
            es.transform.SetParent(null);
        }
    }

    private void BuildPausePanel()
    {
        EnsureEventSystem();
        Canvas canvas = FindUICanvas();
        if (canvas == null) return;

        pausePanel = MakeOverlay(canvas.transform, "PausePanel");
        pausePanel.transform.SetAsLastSibling();

        var card = MakeCard(pausePanel.transform, "PauseCard", new Vector2(400, 340));
        var inner = MakeVerticalGroup(card.transform, 32, 28, 16f);

        var title = MakeOverlayText("Title", inner.transform, "PAUSED", 34, FontStyles.Bold, ColWhite, TextAlignmentOptions.Center);
        title.characterSpacing = 6f;
        title.gameObject.AddComponent<LayoutElement>().preferredHeight = 52f;

        MakeOverlayButton(inner.transform, "계속하기", ColWhite, ColDarkText, false, () => SetPaused(false));
        MakeOverlayButton(inner.transform, "다시 시작", ColBtnDark, ColWhite, true, RestartSong);
        MakeOverlayButton(inner.transform, "곡 선택으로", ColBtnDark, ColMuted, true, ReturnToMenu);
    }

    private void BuildAndShowResultPanel(double accuracy, string rank, bool isNewBest)
    {
        EnsureEventSystem();
        Canvas canvas = FindUICanvas();
        if (canvas == null) return;

        if (resultPanel != null) Destroy(resultPanel);
        resultPanel = MakeOverlay(canvas.transform, "ResultPanel");
        resultPanel.transform.SetAsLastSibling();

        var card = MakeCard(resultPanel.transform, "ResultCard", new Vector2(760, 520));
        var inner = MakeVerticalGroup(card.transform, 40, 32, 16f);

        // Header: Song Title + Difficulty + NEW BEST
        string songTitle = string.IsNullOrEmpty(GameSession.selectedSongTitle) ? "TRACK" : GameSession.selectedSongTitle;
        string diff = string.IsNullOrEmpty(GameSession.selectedDifficulty) ? "EASY" : GameSession.selectedDifficulty;
        var header = MakeOverlayText("Header", inner.transform, $"{songTitle}   ·   4+2K {diff}", 22, FontStyles.Bold, ColMuted, TextAlignmentOptions.MidlineLeft);
        header.gameObject.AddComponent<LayoutElement>().preferredHeight = 32f;

        // Divider
        var div1 = new GameObject("Div1", typeof(RectTransform), typeof(Image), typeof(LayoutElement));
        div1.transform.SetParent(inner.transform, false);
        div1.GetComponent<Image>().color = ColBorder;
        div1.GetComponent<LayoutElement>().preferredHeight = 1.5f;

        // Middle 2-column row: Left Rank+Portrait, Right Detailed Stats
        var mid = new GameObject("MiddleRow", typeof(RectTransform), typeof(HorizontalLayoutGroup), typeof(LayoutElement));
        mid.transform.SetParent(inner.transform, false);
        mid.GetComponent<LayoutElement>().flexibleHeight = 1f;
        var hlg = mid.GetComponent<HorizontalLayoutGroup>();
        hlg.childControlWidth = true; hlg.childControlHeight = true;
        hlg.childForceExpandWidth = false; hlg.childForceExpandHeight = true;
        hlg.spacing = 28f;

        // Left column (Rank + Miku Portrait)
        var leftCol = new GameObject("LeftCol", typeof(RectTransform), typeof(VerticalLayoutGroup), typeof(LayoutElement));
        leftCol.transform.SetParent(mid.transform, false);
        leftCol.GetComponent<LayoutElement>().preferredWidth = 230f;
        var lVlg = leftCol.GetComponent<VerticalLayoutGroup>();
        lVlg.childControlWidth = true; lVlg.childControlHeight = true;
        lVlg.childForceExpandWidth = true; lVlg.childForceExpandHeight = false;
        lVlg.spacing = 8f;

        Color rankCol = rank == "S" ? ColPerfect : (rank == "A" ? ColGreat : (rank == "B" ? ColGood : ColMiss));
        var rankTxt = MakeOverlayText("Rank", leftCol.transform, rank, 88, FontStyles.Bold, rankCol, TextAlignmentOptions.Center);
        rankTxt.gameObject.AddComponent<LayoutElement>().preferredHeight = 96f;

        if (isNewBest)
        {
            var nb = MakeOverlayText("NewBest", leftCol.transform, "★ NEW BEST", 16, FontStyles.Bold, ColGood, TextAlignmentOptions.Center);
            nb.gameObject.AddComponent<LayoutElement>().preferredHeight = 24f;
        }

        Sprite reaction = (rank == "S" || rank == "A") ? mikuLaughSprite : (rank == "D" ? mikuWeakSprite : mikuNormalSprite);
        if (reaction != null)
        {
            var imgGo = new GameObject("ResultMiku", typeof(RectTransform), typeof(Image), typeof(LayoutElement));
            imgGo.transform.SetParent(leftCol.transform, false);
            imgGo.GetComponent<LayoutElement>().preferredHeight = 150f;
            var img = imgGo.GetComponent<Image>();
            img.sprite = reaction;
            img.preserveAspect = true;
            img.raycastTarget = false;
        }

        // Right column (Score, Acc, Max Combo, Judgements, Fast/Slow)
        var rightCol = new GameObject("RightCol", typeof(RectTransform), typeof(VerticalLayoutGroup), typeof(LayoutElement));
        rightCol.transform.SetParent(mid.transform, false);
        rightCol.GetComponent<LayoutElement>().flexibleWidth = 1f;
        var rVlg = rightCol.GetComponent<VerticalLayoutGroup>();
        rVlg.childControlWidth = true; rVlg.childControlHeight = true;
        rVlg.childForceExpandWidth = true; rVlg.childForceExpandHeight = false;
        rVlg.spacing = 8f;

        AddResultRow(rightCol.transform, "SCORE", $"{score:N0}", ColWhite, 28);
        AddResultRow(rightCol.transform, "ACCURACY", $"{accuracy:F2}%", ColPerfect, 22);
        AddResultRow(rightCol.transform, "MAX COMBO", maxCombo.ToString(), ColWhite, 20);
        AddResultRow(rightCol.transform, "PERFECT", perfectCount.ToString(), ColPerfect, 18);
        AddResultRow(rightCol.transform, "GREAT", greatCount.ToString(), ColGreat, 18);
        AddResultRow(rightCol.transform, "GOOD", goodCount.ToString(), ColGood, 18);
        AddResultRow(rightCol.transform, "MISS", missCount.ToString(), ColMiss, 18);
        AddResultRow(rightCol.transform, "FAST / SLOW", $"{fastCount} / {slowCount}", ColMuted, 16);

        // Bottom Buttons Row
        var btnRow = new GameObject("ButtonsRow", typeof(RectTransform), typeof(HorizontalLayoutGroup), typeof(LayoutElement));
        btnRow.transform.SetParent(inner.transform, false);
        btnRow.GetComponent<LayoutElement>().preferredHeight = 56f;
        var bHlg = btnRow.GetComponent<HorizontalLayoutGroup>();
        bHlg.childControlWidth = true; bHlg.childControlHeight = true;
        bHlg.childForceExpandWidth = true; bHlg.childForceExpandHeight = true;
        bHlg.spacing = 16f;

        MakeOverlayButton(btnRow.transform, "다시하기", ColWhite, ColDarkText, false, RestartSong);
        MakeOverlayButton(btnRow.transform, "곡 선택", ColBtnDark, ColWhite, true, ReturnToMenu);
    }

    private void AddResultRow(Transform parent, string label, string value, Color valColor, float size)
    {
        var row = new GameObject("Row_" + label, typeof(RectTransform), typeof(LayoutElement));
        row.transform.SetParent(parent, false);
        row.GetComponent<LayoutElement>().preferredHeight = size + 10f;

        var l = MakeOverlayText("L", row.transform, label, 16, FontStyles.Bold, ColMuted, TextAlignmentOptions.MidlineLeft);
        l.rectTransform.anchorMin = Vector2.zero; l.rectTransform.anchorMax = new Vector2(0.5f, 1f);
        l.rectTransform.offsetMin = Vector2.zero; l.rectTransform.offsetMax = Vector2.zero;

        var v = MakeOverlayText("V", row.transform, value, size, FontStyles.Bold, valColor, TextAlignmentOptions.MidlineRight);
        v.rectTransform.anchorMin = new Vector2(0.5f, 0f); v.rectTransform.anchorMax = Vector2.one;
        v.rectTransform.offsetMin = Vector2.zero; v.rectTransform.offsetMax = Vector2.zero;
    }

    private GameObject MakeOverlay(Transform parent, string name)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(Image));
        go.transform.SetParent(parent, false);
        var rt = go.GetComponent<RectTransform>();
        rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero; rt.offsetMax = Vector2.zero;
        go.GetComponent<Image>().color = ColBgDim;
        return go;
    }

    private GameObject MakeCard(Transform parent, string name, Vector2 size)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Outline));
        go.transform.SetParent(parent, false);
        var rt = go.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0.5f, 0.5f); rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.sizeDelta = size;
        go.GetComponent<Image>().color = ColCard;
        var ol = go.GetComponent<Outline>();
        ol.effectColor = ColBorder;
        ol.effectDistance = new Vector2(2f, -2f);
        return go;
    }

    private GameObject MakeVerticalGroup(Transform parent, float padX, float padY, float spacing)
    {
        var go = new GameObject("Inner", typeof(RectTransform), typeof(VerticalLayoutGroup));
        go.transform.SetParent(parent, false);
        var rt = go.GetComponent<RectTransform>();
        rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one;
        rt.offsetMin = new Vector2(padX, padY); rt.offsetMax = new Vector2(-padX, -padY);
        var vlg = go.GetComponent<VerticalLayoutGroup>();
        vlg.childControlWidth = true; vlg.childControlHeight = true;
        vlg.childForceExpandWidth = true; vlg.childForceExpandHeight = false;
        vlg.spacing = spacing;
        return go;
    }

    private TextMeshProUGUI MakeOverlayText(string name, Transform parent, string txt, float size, FontStyles style, Color color, TextAlignmentOptions align)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(TextMeshProUGUI));
        go.transform.SetParent(parent, false);
        var tmp = go.GetComponent<TextMeshProUGUI>();
        if (runtimeFont != null) tmp.font = runtimeFont;
        tmp.text = txt;
        tmp.fontSize = size;
        tmp.fontStyle = style;
        tmp.color = color;
        tmp.alignment = align;
        tmp.raycastTarget = false;
        return tmp;
    }

    private void MakeOverlayButton(Transform parent, string label, Color bgCol, Color textCol, bool outline, UnityEngine.Events.UnityAction onClick)
    {
        var go = new GameObject("Btn_" + label, typeof(RectTransform), typeof(Image), typeof(Button), typeof(LayoutElement));
        go.transform.SetParent(parent, false);
        go.GetComponent<LayoutElement>().preferredHeight = 52f;
        go.GetComponent<Image>().color = bgCol;

        if (outline)
        {
            var ol = go.AddComponent<Outline>();
            ol.effectColor = ColBorder;
            ol.effectDistance = new Vector2(1.5f, -1.5f);
        }

        var btn = go.GetComponent<Button>();
        btn.targetGraphic = go.GetComponent<Image>();
        btn.onClick.AddListener(onClick);

        var t = MakeOverlayText("Label", go.transform, label, 20, FontStyles.Bold, textCol, TextAlignmentOptions.Center);
        t.rectTransform.anchorMin = Vector2.zero; t.rectTransform.anchorMax = Vector2.one;
        t.rectTransform.offsetMin = Vector2.zero; t.rectTransform.offsetMax = Vector2.zero;
    }
}
