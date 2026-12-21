using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuManager : MonoBehaviour
{
    [Header("UI Panels")]
    public GameObject mainMenuPanel;
    public GameObject songSelectPanel;

    private void Start()
    {
        // 시작 시 메인 메뉴만 표시
        ShowMainMenu();
    }

    // [플레이] 버튼: 노래 선택창 열기
    public void OpenSongSelect()
    {
        mainMenuPanel.SetActive(false);
        songSelectPanel.SetActive(true);
    }

    // [뒤로가기] 버튼: 메인 메뉴로 복귀
    public void ShowMainMenu()
    {
        mainMenuPanel.SetActive(true);
        songSelectPanel.SetActive(false);
    }

    // [채보 만들기] 버튼: 채보 에디터 씬으로 이동
    public void OpenChartEditor()
    {
        SceneManager.LoadScene("ChartEditorScene");
    }

    // [노래 선택] 버튼: 게임 플레이 씬으로 이동
    public void PlaySong()
    {
        SceneManager.LoadScene("SampleScene");
    }
}