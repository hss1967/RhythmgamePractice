using System.IO;
using UnityEngine;
using FMOD.Studio;
using FMODUnity;

public class NoteManager : MonoBehaviour
{
    [Header("Playfield References")]
    public Transform[] lanes = new Transform[4]; // Lane_0 ~ Lane_3
    public Transform judgeLine;
    public GameObject notePrefab;                // Note_Sample
    public Sprite blueNoteSprite;                // BNote_0
    public Sprite yellowNoteSprite;              // YNote_0

    [Header("Gameplay Settings")]
    public float noteSpeed = 10f;
    public float spawnLeadTime = 2.0f; // 판정선 도달 몇 초 전에 노트를 생성할지

    private ChartData currentChart;
    private int nextNoteIndex = 0;
    private EventInstance songInstance;
    private bool isPlaying = false;

    private void Start()
    {
        LoadAndStartChart();
    }

    private void OnDestroy()
    {
        if (songInstance.isValid())
        {
            songInstance.stop(FMOD.Studio.STOP_MODE.IMMEDIATE);
            songInstance.release();
        }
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
        nextNoteIndex = 0;

        if (!GameSession.selectedFmodEvent.IsNull)
        {
            songInstance = RuntimeManager.CreateInstance(GameSession.selectedFmodEvent);
            songInstance.start();
        }

        isPlaying = true;
    }

    private void Update()
    {
        if (!isPlaying || currentChart == null || !songInstance.isValid()) return;

        songInstance.getTimelinePosition(out int posMs);
        double currentTime = posMs / 1000.0;

        // 현재 시간 + 미리 생성할 시간(spawnLeadTime) 안에 들어온 노트 스폰
        while (nextNoteIndex < currentChart.notes.Count &&
               currentChart.notes[nextNoteIndex].time <= currentTime + spawnLeadTime)
        {
            SpawnNote(currentChart.notes[nextNoteIndex], currentTime);
            nextNoteIndex++;
        }
    }

    private void SpawnNote(NoteData data, double currentTime)
    {
        if (data.lane < 0 || data.lane >= lanes.Length) return;

        // 판정선 기준 정확한 높이에 생성
        float spawnY = judgeLine.position.y + (float)(data.time - currentTime) * noteSpeed;
        Vector3 spawnPos = new Vector3(lanes[data.lane].position.x, spawnY, 0f);

        GameObject obj = Instantiate(notePrefab, spawnPos, Quaternion.identity);

        // 레인별 색상 적용 (0, 3: 파랑 / 1, 2: 노랑)
        SpriteRenderer sr = obj.GetComponent<SpriteRenderer>();
        if (sr != null)
        {
            sr.sprite = (data.lane == 0 || data.lane == 3) ? blueNoteSprite : yellowNoteSprite;
            sr.sortingOrder = 1;
        }
    }
}