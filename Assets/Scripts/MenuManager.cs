using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using FMODUnity;

[Serializable]
public class PlayableSongEntry
{
    public string songTitle;         // 에디터에 등록한 Song Title과 동일하게 입력
    public EventReference fmodEvent; // 해당 곡의 FMOD 이벤트
}

public class MenuManager : MonoBehaviour
{
    [Header("UI Panels")]
    public GameObject mainMenuPanel;
    public GameObject songSelectPanel;

    [Header("Song Select UI")]
    public TMP_Dropdown songDropdown;  // 1단계: 노래 선택 드롭다운
    public TMP_Dropdown chartDropdown; // 2단계: 선택한 노래의 채보 드롭다운
    public List<PlayableSongEntry> songEvents = new List<PlayableSongEntry>();

    private List<string> currentChartPaths = new List<string>();

    private void Start()
    {
        if (songDropdown != null)
            songDropdown.onValueChanged.AddListener(OnSongSelected);

        ShowMainMenu();
    }

    // [플레이] 버튼: 노래 선택창 열기
    public void OpenSongSelect()
    {
        mainMenuPanel.SetActive(false);
        songSelectPanel.SetActive(true);
        RefreshSongList();
    }

    // [뒤로가기] 버튼
    public void ShowMainMenu()
    {
        mainMenuPanel.SetActive(true);
        songSelectPanel.SetActive(false);
    }

    // [채보 만들기] 버튼
    public void OpenChartEditor()
    {
        SceneManager.LoadScene("ChartEditorScene");
    }

    // 1단계: 등록된 노래 목록 채우기
    private void RefreshSongList()
    {
        if (songDropdown == null) return;

        songDropdown.ClearOptions();
        List<string> songTitles = new List<string>();

        foreach (var song in songEvents)
            songTitles.Add(song.songTitle);

        if (songTitles.Count == 0)
        {
            songTitles.Add("등록된 노래 없음");
            songDropdown.AddOptions(songTitles);
            RefreshChartList("");
            return;
        }

        songDropdown.AddOptions(songTitles);
        songDropdown.SetValueWithoutNotify(0);

        // 첫 번째 노래의 채보 목록 즉시 로드
        OnSongSelected(0);
    }

    // 노래 드롭다운 값이 바뀔 때 호출
    public void OnSongSelected(int songIndex)
    {
        if (songIndex < 0 || songIndex >= songEvents.Count) return;
        RefreshChartList(songEvents[songIndex].songTitle);
    }

    // 2단계: 선택한 노래 폴더의 .json 파일만 불러오기
    private void RefreshChartList(string songTitle)
    {
        currentChartPaths.Clear();
        if (chartDropdown == null) return;
        chartDropdown.ClearOptions();

        List<string> options = new List<string>();

        if (!string.IsNullOrEmpty(songTitle))
        {
            string songFolderPath = Path.Combine(Application.streamingAssetsPath, "Charts", songTitle);
            if (Directory.Exists(songFolderPath))
            {
                string[] files = Directory.GetFiles(songFolderPath, "*.json");
                foreach (string file in files)
                {
                    currentChartPaths.Add(file);
                    options.Add(Path.GetFileNameWithoutExtension(file));
                }
            }
        }

        if (options.Count == 0)
            options.Add("저장된 채보 없음");

        chartDropdown.AddOptions(options);
        chartDropdown.SetValueWithoutNotify(0);
    }

    // [게임 시작] 버튼: 선택한 노래 + 채보로 플레이 씬 로드
    public void PlaySelectedChart()
    {
        if (songEvents.Count == 0 || currentChartPaths.Count == 0) return;

        int songIdx = songDropdown.value;
        int chartIdx = chartDropdown.value;

        GameSession.selectedFmodEvent = songEvents[songIdx].fmodEvent;
        GameSession.selectedChartPath = currentChartPaths[chartIdx];

        SceneManager.LoadScene("SampleScene");
    }
}