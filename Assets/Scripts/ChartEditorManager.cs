using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;
using FMOD.Studio;
using FMODUnity;

[Serializable]
public class EditorSongEntry
{
    public string songTitle = "NewSong";
    public EventReference fmodEvent; // FMOD Studio 이벤트 선택
    public float bpm = 120f;
    public float offset = 0f;
}

public class ChartEditorManager : MonoBehaviour
{
    [Header("Song List (FMOD)")]
    public List<EditorSongEntry> songList = new List<EditorSongEntry>();

    [Header("Editor Settings")]
    public float noteSpeed = 8f;

    [Header("References")]
    public Transform judgeLine;
    public Transform[] lanes = new Transform[4]; // Lane_0 ~ Lane_3
    public GameObject notePrefab;                // Note_Sample
    public Sprite blueNoteSprite;                // BNote_0
    public Sprite yellowNoteSprite;              // YNote_0

    [Header("UI")]
    public TMP_Dropdown songDropdown;
    public TMP_InputField chartNameInput; // 채보 이름 입력칸 (연결 안 해도 자동 번호로 저장됨)
    public Slider timelineSlider;
    public TMP_Text statusText;

    // osu! 스타일 박자 분할 (1/1, 1/2, 1/4, 1/8, 1/16)
    private readonly int[] snapDivisors = { 1, 2, 4, 8, 16 };
    private int snapIndex = 2; // 기본값: 1/4박

    // 현재 선택된 곡 정보 및 FMOD 인스턴스
    private EditorSongEntry currentSong;
    private EventInstance songInstance;
    private double songLength = 180.0;
    private double currentTime = 0.0;
    private bool isPlaying = false;

    private List<NoteData> placedNotes = new List<NoteData>();
    private List<GameObject> noteObjects = new List<GameObject>();

    private void Start()
    {
        InitSongDropdown();

        if (timelineSlider != null)
            timelineSlider.onValueChanged.AddListener(OnSliderChanged);

        // 등록된 곡이 있으면 첫 번째 곡 자동 로드
        if (songList.Count > 0)
            SelectSong(0);
    }

    private void OnDestroy()
    {
        ReleaseCurrentSong();
    }

    // 드롭다운에 등록된 곡 목록 채우기
    private void InitSongDropdown()
    {
        if (songDropdown == null) return;

        songDropdown.ClearOptions();
        List<string> titles = new List<string>();
        foreach (var song in songList)
            titles.Add(song.songTitle);

        songDropdown.AddOptions(titles);
        songDropdown.onValueChanged.AddListener(SelectSong);
    }

    // 드롭다운에서 곡을 선택했을 때 호출
    public void SelectSong(int index)
    {
        if (index < 0 || index >= songList.Count) return;

        // 기존 곡 정지 및 배치된 노트 초기화
        ReleaseCurrentSong();
        ClearAllNotes();

        currentSong = songList[index];
        currentTime = 0.0;
        isPlaying = false;

        if (!currentSong.fmodEvent.IsNull)
        {
            songInstance = RuntimeManager.CreateInstance(currentSong.fmodEvent);

            // FMOD 이벤트의 전체 길이(ms) 가져오기
            songInstance.getDescription(out EventDescription desc);
            desc.getLength(out int lengthMs);
            songLength = lengthMs > 0 ? lengthMs / 1000.0 : 180.0;

            // 타임라인 이동이 바로 먹히도록 시작 후 즉시 일시정지 상태로 대기
            songInstance.start();
            songInstance.setPaused(true);
            songInstance.setTimelinePosition(0);
        }

        if (timelineSlider != null)
        {
            timelineSlider.minValue = 0f;
            timelineSlider.maxValue = (float)songLength;
            timelineSlider.SetValueWithoutNotify(0f);
        }

        UpdateStatusUI();
    }
    // [메인 메뉴] 버튼: FMOD 음원 정리 후 메뉴 씬으로 이동
    public void ReturnToMenu()
    {
        ReleaseCurrentSong();
        SceneManager.LoadScene("MenuScene");
    }

    private void ReleaseCurrentSong()
    {
        if (songInstance.isValid())
        {
            songInstance.stop(FMOD.Studio.STOP_MODE.IMMEDIATE);
            songInstance.release();
        }
    }

    private void ClearAllNotes()
    {
        foreach (var obj in noteObjects)
        {
            if (obj != null) Destroy(obj);
        }
        noteObjects.Clear();
        placedNotes.Clear();
    }

    private void Update()
    {
        if (currentSong == null) return;

        HandlePlayback();
        HandleTimelineScroll();
        HandleSnapChange();
        HandleMouseEdit();
        UpdateNotePositions();
        UpdateStatusUI();
    }

    // [Space] FMOD 재생 / 일시정지
    private void HandlePlayback()
    {
        if (Input.GetKeyDown(KeyCode.Space) && songInstance.isValid())
        {
            isPlaying = !isPlaying;

            if (isPlaying)
            {
                songInstance.setTimelinePosition((int)(currentTime * 1000.0));
                songInstance.setPaused(false);
            }
            else
            {
                songInstance.setPaused(true);
            }
        }

        if (isPlaying && songInstance.isValid())
        {
            songInstance.getTimelinePosition(out int posMs);
            currentTime = posMs / 1000.0;

            if (timelineSlider != null)
                timelineSlider.SetValueWithoutNotify((float)currentTime);

            // 곡 끝에 도달하면 정지
            if (currentTime >= songLength)
            {
                isPlaying = false;
                songInstance.setPaused(true);
            }
        }
    }

    // [마우스 휠] 박자 스냅 단위로 타임라인 이동
    private void HandleTimelineScroll()
    {
        float scroll = Input.mouseScrollDelta.y;
        if (Mathf.Abs(scroll) > 0.01f)
        {
            if (isPlaying && songInstance.isValid())
            {
                songInstance.setPaused(true);
                isPlaying = false;
            }

            double step = 60.0 / currentSong.bpm / snapDivisors[snapIndex];
            currentTime = Math.Clamp(currentTime + (scroll > 0 ? step : -step), 0.0, songLength);

            if (songInstance.isValid())
                songInstance.setTimelinePosition((int)(currentTime * 1000.0));

            if (timelineSlider != null)
                timelineSlider.SetValueWithoutNotify((float)currentTime);
        }
    }

    // [Q / E] 박자 분할 변경 (1/1 ~ 1/16)
    private void HandleSnapChange()
    {
        if (Input.GetKeyDown(KeyCode.Q))
            snapIndex = Mathf.Max(0, snapIndex - 1);
        else if (Input.GetKeyDown(KeyCode.E))
            snapIndex = Mathf.Min(snapDivisors.Length - 1, snapIndex + 1);
    }

    // [좌클릭] 노트 배치 / [우클릭] 노트 삭제
    private void HandleMouseEdit()
    {
        if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
            return;

        if (!Input.GetMouseButtonDown(0) && !Input.GetMouseButtonDown(1))
            return;

        Vector3 mouseWorld = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        int lane = GetNearestLane(mouseWorld.x);
        if (lane == -1) return;

        double rawTime = currentTime + (mouseWorld.y - judgeLine.position.y) / noteSpeed;
        if (rawTime < 0) return;

        double step = 60.0 / currentSong.bpm / snapDivisors[snapIndex];
        double snappedTime = Math.Round((rawTime - currentSong.offset) / step) * step + currentSong.offset;
        snappedTime = Math.Max(0.0, Math.Round(snappedTime, 4));

        if (Input.GetMouseButtonDown(0))
            AddNote(lane, snappedTime);
        else if (Input.GetMouseButtonDown(1))
            RemoveNote(lane, snappedTime);
    }

    private int GetNearestLane(float worldX)
    {
        int bestLane = -1;
        float minDist = 0.7f;

        for (int i = 0; i < lanes.Length; i++)
        {
            float dist = Mathf.Abs(worldX - lanes[i].position.x);
            if (dist < minDist)
            {
                minDist = dist;
                bestLane = i;
            }
        }
        return bestLane;
    }

    private void AddNote(int lane, double time)
    {
        if (placedNotes.Exists(n => n.lane == lane && Math.Abs(n.time - time) < 0.005))
            return;

        placedNotes.Add(new NoteData { lane = lane, time = time });

        GameObject obj = Instantiate(notePrefab);
        Note noteScript = obj.GetComponent<Note>();
        if (noteScript != null) noteScript.enabled = false;

        SpriteRenderer sr = obj.GetComponent<SpriteRenderer>();
        if (sr != null)
        {
            sr.sprite = (lane == 0 || lane == 3) ? blueNoteSprite : yellowNoteSprite;
            sr.sortingOrder = 1;
        }

        noteObjects.Add(obj);
    }

    private void RemoveNote(int lane, double time)
    {
        int idx = placedNotes.FindIndex(n => n.lane == lane && Math.Abs(n.time - time) < 0.02);
        if (idx != -1)
        {
            Destroy(noteObjects[idx]);
            noteObjects.RemoveAt(idx);
            placedNotes.RemoveAt(idx);
        }
    }

    private void UpdateNotePositions()
    {
        for (int i = 0; i < placedNotes.Count; i++)
        {
            float y = judgeLine.position.y + (float)(placedNotes[i].time - currentTime) * noteSpeed;
            noteObjects[i].transform.position = new Vector3(lanes[placedNotes[i].lane].position.x, y, 0f);
        }
    }

    private void OnSliderChanged(float value)
    {
        currentTime = value;
        if (songInstance.isValid())
            songInstance.setTimelinePosition((int)(currentTime * 1000.0));
    }

    private void UpdateStatusUI()
    {
        if (statusText != null && currentSong != null)
        {
            statusText.text = $"[{currentSong.songTitle}] {currentTime:F2}s / {songLength:F1}s | BPM: {currentSong.bpm} | Snap: 1/{snapDivisors[snapIndex]} | Notes: {placedNotes.Count}";
        }
    }

    // [저장 버튼] JSON 파일로 출력
    // [저장 버튼] 노래별 폴더에 JSON 파일로 출력
    public void SaveChartToJson()
    {
        if (currentSong == null) return;

        placedNotes.Sort((a, b) => a.time.CompareTo(b.time));

        ChartData chart = new ChartData
        {
            songTitle = currentSong.songTitle,
            bpm = currentSong.bpm,
            offset = currentSong.offset,
            notes = placedNotes
        };

        string json = JsonUtility.ToJson(chart, true);

        // Assets/StreamingAssets/Charts/[노래이름]/ 폴더 생성
        string songFolderPath = Path.Combine(Application.streamingAssetsPath, "Charts", currentSong.songTitle);
        if (!Directory.Exists(songFolderPath))
            Directory.CreateDirectory(songFolderPath);

        // 채보 이름 결정 (입력칸이 비어 있으면 Chart_1, Chart_2... 자동 생성)
        string chartName = (chartNameInput != null && !string.IsNullOrWhiteSpace(chartNameInput.text))
            ? chartNameInput.text.Trim()
            : GetNextAutoChartName(songFolderPath);

        string filePath = Path.Combine(songFolderPath, $"{chartName}.json");
        File.WriteAllText(filePath, json);

        Debug.Log($"채보 저장 완료: {filePath}");
    }

    private string GetNextAutoChartName(string folderPath)
    {
        int num = 1;
        while (File.Exists(Path.Combine(folderPath, $"Chart_{num}.json")))
            num++;
        return $"Chart_{num}";
    }
}
    