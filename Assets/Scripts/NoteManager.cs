using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.UI;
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
    public float laneStepWidth = 1.455f;             // 1레인 이동 거리 (월드 단위)
    public float shiftSmoothSpeed = 24f;             // 기어 슬라이드 속도
    public KeyCode leftShiftKey = KeyCode.LeftShift;
    public KeyCode leftShiftAltKey = KeyCode.S;
    public KeyCode rightShiftKey = KeyCode.RightShift;
    public KeyCode rightShiftAltKey = KeyCode.L;

    [Header("Minimal Dark Pro HUD (TMP)")]
    public TMP_Text hudSongTitleText;
    public TMP_Text hudScoreText;
    public TMP_Text hudAccuracyText;
    public TMP_Text hudDifficultyText;
    public TMP_Text hudTimeText;
    public Image hudProgressFill;
    public TMP_Text hudComboNumberText;
    public TMP_Text hudComboLabelText;
    public TMP_Text hudJudgementText;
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

    private static readonly Color ColPerfect   = new Color(0.220f, 0.741f, 0.973f, 1f); // #38BDF8
    private static readonly Color ColGreat     = new Color(0.290f, 0.871f, 0.502f, 1f); // #4ADE80
    private static readonly Color ColGood      = new Color(0.980f, 0.800f, 0.082f, 1f); // #FACC15
    private static readonly Color ColMiss      = new Color(0.973f, 0.443f, 0.443f, 1f); // #F87171
    private static readonly Color ColSideRed   = new Color(0.937f, 0.267f, 0.267f, 1f); // #EF4444
    private static readonly Color ColSideBlue  = new Color(0.231f, 0.510f, 0.965f, 1f); // #3B82F6
    private static readonly Color ColLaneWhite = new Color(0.945f, 0.961f, 0.976f, 1f); // #F1F5F9
    private static readonly Color ColLaneMint  = new Color(0.204f, 0.827f, 0.600f, 1f); // #34D399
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
    private double songDuration = 1.0;

    private readonly Queue<Note>[] activeNotes = new Queue<Note>[TotalLanes];
    private readonly Note[] holdingNotes = new Note[TotalLanes];
    private readonly int[] holdingKeyIndex = new int[TotalLanes];
    private readonly double[] nextHoldTickTime = new double[TotalLanes];

    private int shiftOffset = 0; // -1: 왼쪽 이동, 0: 중앙, +1: 오른쪽 이동
    private float gearBaseX = 0f;

    private int score = 0;
    private int combo = 0;
    private int perfectCount = 0;
    private int greatCount = 0;
    private int goodCount = 0;
    private int missCount = 0;
    private int judgedCount = 0;
    private double accuracyWeightedSum = 0.0;
    private float judgementTimer = 0f;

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
            hudSpeedText.text = $"SPEED {noteSpeed:F1}";

        UpdateShiftUI();
        UpdateUI("", Color.white);
        UpdateCharacterPortrait(true);
        LoadAndStartChart();
    }

    private void OnDestroy()
    {
        if (AudioManager.Instance != null)
            AudioManager.Instance.StopSong();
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
            maxEnd += 3.0;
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
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            SceneManager.LoadScene("MenuScene");
            return;
        }

        UpdateSpeedInput();
        UpdateShiftInput();
        HandleKeyInput();
        UpdateJudgementFade();

        if (!isPlaying || currentChart == null || AudioManager.Instance == null || !AudioManager.Instance.IsPlaying)
            return;

        double currentTime = AudioManager.Instance.SongTime;
        UpdateTimeHUD(currentTime);

        while (nextNoteIndex < currentChart.notes.Count &&
               currentChart.notes[nextNoteIndex].time <= currentTime + spawnLeadTime)
        {
            SpawnNote(currentChart.notes[nextNoteIndex], currentTime);
            nextNoteIndex++;
        }

        UpdateHoldingNotes(currentTime);
        CheckMissedNotes(currentTime);
    }

    private void UpdateSpawnLeadTime()
    {
        // 느린 속도에서도 노트가 화면 중간에 갑자기 뜨지 않고, 빠른 속도에서도 위쪽에서 자연스럽게 내려오도록 계산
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

        // 이미 화면에 내려오고 있는 노트들에도 즉시 새 속도 반영
        for (int lane = 0; lane < TotalLanes; lane++)
        {
            foreach (var n in activeNotes[lane])
                if (n != null) n.SetSpeed(noteSpeed);
            if (holdingNotes[lane] != null)
                holdingNotes[lane].SetSpeed(noteSpeed);
        }

        if (hudSpeedText != null)
            hudSpeedText.text = $"SPEED {noteSpeed:F1}";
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
        double currentTime = (AudioManager.Instance != null) ? AudioManager.Instance.SongTime : 0.0;

        for (int k = 0; k < count; k++)
        {
            int actualLane = 1 + shiftOffset + k; // 시프트에 따라 담당 레인 변경!

            if (k < keyBeams.Length && keyBeams[k] != null)
            {
                bool keyDown = Input.GetKey(laneKeys[k]);
                if (keyDown)
                {
                    keyBeamAlpha[k] = 1f;
                    keyBeamBaseColor[k] = (actualLane == 0) ? ColBeamRed : (actualLane == 5 ? ColBeamBlue : ColBeamCyan);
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
        double diff = Math.Abs(frontNote.targetTime - currentTime);
        float missWindow = goodWindow + 0.08f;

        if (diff > missWindow) return;

        queue.Dequeue();

        if (diff <= goodWindow)
        {
            ApplyHitJudgement(diff);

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

            // 키를 떼었거나 기어가 해당 레인에서 벗어난 경우 홀드 종료 (끝점 판정 없음)
            if (!keyStillHeld || !laneStillInGear)
            {
                holdingNotes[lane] = null;
                holdingKeyIndex[lane] = -1;
                Destroy(holdNote.gameObject);
                if (effects != null) effects.UpdateHoldGlow(lane, false, Vector3.zero, Color.white);
                continue;
            }

            // 롱노트 종료 시 깔끔하게 제거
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

            // 유지 중 틱 콤보/보너스 점수
            if (currentTime >= nextHoldTickTime[lane])
            {
                nextHoldTickTime[lane] += holdTickInterval;
                score += 50;
                combo++;
                UpdateUI("PERFECT", ColPerfect);
            }
        }

        // 홀드 중이 아닌 레인의 홀드 글로우 끄기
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
        if (lane == 0) return ColSideRed;
        if (lane == 5) return ColSideBlue;
        if (lane == 1 || lane == 4) return ColLaneWhite;
        return ColLaneMint;
    }

    private void ApplyHitJudgement(double diff)
    {
        judgedCount++;
        if (diff <= perfectWindow)
        {
            score += 300;
            combo++;
            perfectCount++;
            accuracyWeightedSum += 1.0;
            UpdateUI("PERFECT", ColPerfect);
        }
        else if (diff <= greatWindow)
        {
            score += 200;
            combo++;
            greatCount++;
            accuracyWeightedSum += 0.75;
            UpdateUI("GREAT", ColGreat);
        }
        else
        {
            score += 100;
            combo++;
            goodCount++;
            accuracyWeightedSum += 0.5;
            UpdateUI("GOOD", ColGood);
        }
    }

    private void RegisterMiss()
    {
        judgedCount++;
        missCount++;
        combo = 0;
        weakExpressionTimer = weakExpressionDuration;
        UpdateCharacterPortrait();
        UpdateUI("MISS", ColMiss);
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
        if (data.lane == 0 || data.lane == 5)
        {
            // 좌(0): 빨강(RNote) / 우(5): 파랑(SideBNote)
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
            // 중앙 4레인(1~4): 1,4 파랑 / 2,3 노랑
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

    private void UpdateUI(string judgement, Color judgeColor)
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

        UpdateCharacterPortrait();

        if (scoreText != null)
            scoreText.text = $"SCORE: {score}";
        if (comboText != null)
            comboText.text = $"{combo} COMBO";
        if (judgementText != null)
            judgementText.text = judgement;
    }
}
