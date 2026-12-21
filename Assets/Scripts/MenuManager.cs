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
    public string songTitle;        // JSON 파일명(확장자 제외)과 동일하게 입력
    public EventReference fmodEvent; // 해당 곡의 FMOD 이벤트
}

public class MenuManager : MonoBehaviour
{
    [Header("UI Panels")]
    public GameObject mainMenuPanel;
    public GameObject songSelectPanel;

    [Header("Song Select UI")]
    public TMP_Dropdown chartDropdown; // SongSelectPanel 안의 드롭다운
    public List<PlayableSongEntry> songEvents = new List<PlayableSongEntry>();

    private List<string> chartFilePaths = new List<string>();

    private void Start()
    {
        ShowMainMenu();
    }

    // [플레이] 버튼: 노래 선택창 열기 + JSON 채보 목록 갱신
    public void OpenSongSelect()
    {
        mainMenuPanel.SetActive(false);
        songSelectPanel.SetActive(true);
        RefreshChartList();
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

    // StreamingAssets/Charts 폴더의 모든 .json 파일 스캔
    public void RefreshChartList()
    {
        chartFilePaths.Clear();
        if (chartDropdown == null) return;
        chartDropdown.ClearOptions();

        string folderPath = Path.Combine(Application.streamingAssetsPath, "Charts");
        if (!Directory.Exists(folderPath))
            Directory.CreateDirectory(folderPath);

        string[] files = Directory.GetFiles(folderPath, "*.json");
        List<string> options = new List<string>();

        foreach (string file in files)
        {
            chartFilePaths.Add(file);
            options.Add(Path.GetFileNameWithoutExtension(file));
        }

        if (options.Count == 0)
            options.Add("저장된 채보 없음");

        chartDropdown.AddOptions(options);
    }

    // [게임 시작] 버튼: 선택한 JSON과 FMOD 이벤트를 넘기고 플레이 씬 로드
    public void PlaySelectedChart()
    {
        if (chartFilePaths.Count == 0 || chartDropdown == null) return;

        int index = chartDropdown.value;
        string selectedPath = chartFilePaths[index];
        string chartName = Path.GetFileNameWithoutExtension(selectedPath);

        GameSession.selectedChartPath = selectedPath;

        // JSON 파일명과 일치하는 FMOD 이벤트 찾기
        PlayableSongEntry match = songEvents.Find(s => s.songTitle == chartName);
        GameSession.selectedFmodEvent = (match != null) ? match.fmodEvent : default;

        SceneManager.LoadScene("SampleScene");
    }
}