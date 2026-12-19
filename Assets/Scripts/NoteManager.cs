using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class NoteManager : MonoBehaviour
{
    [Header("Prefabs & References")]
    public GameObject notePrefab;
    public Transform judgeLine;
    public Transform[] lanes = new Transform[4];      // Lane_0 ~ Lane_3
    public GameObject[] keyBeams = new GameObject[4]; // KeyBeam_0 ~ KeyBeam_3

    // [추가 1] 레인별 노트 스프라이트 변수
    [Header("Note Sprites")]
    public Sprite blueNoteSprite;   // 외곽 레인 (0, 3번 / D, K)
    public Sprite yellowNoteSprite; // 중앙 레인 (1, 2번 / F, J)

    [Header("UI")]
    public Text scoreText;
    public Text comboText;
    public Text judgementText;

    [Header("Gameplay Settings")]
    public float noteSpeed = 8f;       // 노트 낙하 속도
    public float spawnLeadTime = 1.5f; // 판정 몇 초 전에 화면 위에서 생성할지

    [Header("Judgement Windows (Seconds)")]
    public float perfectWindow = 0.05f;
    public float greatWindow = 0.10f;
    public float goodWindow = 0.15f;

    private KeyCode[] keys = { KeyCode.D, KeyCode.F, KeyCode.J, KeyCode.K };

    private struct NoteData
    {
        public int lane;
        public double time;
    }

    private Queue<NoteData> chartQueue = new Queue<NoteData>();
    private List<Note>[] activeNotes = new List<Note>[4];

    private int score = 0;
    private int combo = 0;

    private void Awake()
    {
        for (int i = 0; i < 4; i++)
        {
            activeNotes[i] = new List<Note>();
        }
    }

    private void Start()
    {
        GenerateTestChart(120f, 32); // 120 BPM, 32개 테스트 노트 생성
        UpdateUI("READY");
        AudioManager.Instance.StartSong();
    }

    private void Update()
    {
        if (!AudioManager.Instance.IsPlaying) return;

        double songTime = AudioManager.Instance.SongTime;

        SpawnNotes(songTime);
        HandleInput(songTime);
        CheckMissedNotes(songTime);
    }

    // 테스트용 120 BPM 계단/랜덤 패턴 생성
    private void GenerateTestChart(float bpm, int noteCount)
    {
        double beatInterval = 60.0 / bpm;
        for (int i = 0; i < noteCount; i++)
        {
            chartQueue.Enqueue(new NoteData
            {
                lane = i % 4, // 0, 1, 2, 3 반복 계단
                time = 1.0 + i * beatInterval
            });
        }
    }

    private void SpawnNotes(double songTime)
    {
        while (chartQueue.Count > 0 && chartQueue.Peek().time <= songTime + spawnLeadTime)
        {
            NoteData data = chartQueue.Dequeue();
            Vector3 spawnPos = new Vector3(lanes[data.lane].position.x, 10f, 0f);
            GameObject obj = Instantiate(notePrefab, spawnPos, Quaternion.identity);

            // [추가 2] 레인 번호에 따라 노트 스프라이트 및 레이어 순서 지정
            SpriteRenderer sr = obj.GetComponent<SpriteRenderer>();
            if (sr != null)
            {
                //0, 3번 레인: 파랑 / 1, 2번 레인: 노랑
                sr.sprite = (data.lane == 0 || data.lane == 3) ? blueNoteSprite : yellowNoteSprite;
                sr.sortingOrder = 1; // 기어(-1)보다 앞에 표시
            }

            Note note = obj.GetComponent<Note>();
            note.Init(data.lane, data.time, judgeLine.position.y, noteSpeed);
            activeNotes[data.lane].Add(note);
        }
    }

    private void HandleInput(double songTime)
    {
        for (int i = 0; i < 4; i++)
        {
            // 키빔 표시
            if (keyBeams[i] != null)
            {
                keyBeams[i].SetActive(Input.GetKey(keys[i]));
            }

            // 키를 누른 순간 판정
            if (Input.GetKeyDown(keys[i]))
            {
                JudgeLane(i, songTime);
            }
        }
    }

    private void JudgeLane(int lane, double songTime)
    {
        if (activeNotes[lane].Count == 0) return;

        Note targetNote = activeNotes[lane][0];
        double diff = System.Math.Abs(targetNote.targetTime - songTime);

        if (diff <= perfectWindow)
        {
            ApplyJudgement(lane, targetNote, "PERFECT", 300, true);
        }
        else if (diff <= greatWindow)
        {
            ApplyJudgement(lane, targetNote, "GREAT", 200, true);
        }
        else if (diff <= goodWindow)
        {
            ApplyJudgement(lane, targetNote, "GOOD", 100, true);
        }
        // goodWindow보다 멀리 있는 노트는 무시 (헛입력 방지)
    }

    private void CheckMissedNotes(double songTime)
    {
        for (int i = 0; i < 4; i++)
        {
            while (activeNotes[i].Count > 0 && songTime - activeNotes[i][0].targetTime > goodWindow)
            {
                Note missedNote = activeNotes[i][0];
                ApplyJudgement(i, missedNote, "MISS", 0, false);
            }
        }
    }

    private void ApplyJudgement(int lane, Note note, string judgeText, int addScore, bool keepCombo)
    {
        activeNotes[lane].Remove(note);
        Destroy(note.gameObject);

        score += addScore;
        combo = keepCombo ? combo + 1 : 0;
        UpdateUI(judgeText);
    }

    private void UpdateUI(string judgeText)
    {
        if (scoreText != null) scoreText.text = $"SCORE: {score}";
        if (comboText != null) comboText.text = $"{combo} COMBO";
        if (judgementText != null) judgementText.text = judgeText;
    }
}