using UnityEngine;
using FMODUnity;
using FMOD.Studio;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [Header("FMOD Settings")]
    public EventReference songEvent; // 인스펙터에서 FMOD 음악 이벤트 선택

    public double SongTime { get; private set; }
    public double EffectiveSongTime => SongTime + (GameSession.JudgementOffsetMs / 1000.0);
    public bool IsPlaying { get; private set; }
    public bool IsPaused { get; private set; }

    private EventInstance songInstance;

    private void Awake()
    {
        Instance = this;
    }

    public void StartSong()
    {
        if (songEvent.IsNull)
        {
            Debug.LogError("FMOD songEvent가 할당되지 않았습니다.");
            return;
        }

        if (songInstance.isValid())
        {
            songInstance.stop(FMOD.Studio.STOP_MODE.IMMEDIATE);
            songInstance.release();
        }

        SongTime = 0.0;
        IsPaused = false;
        songInstance = RuntimeManager.CreateInstance(songEvent);
        songInstance.start();
        IsPlaying = true;
    }

    public void SetPaused(bool paused)
    {
        if (!IsPlaying || !songInstance.isValid()) return;
        IsPaused = paused;
        songInstance.setPaused(paused);
    }

    private void Update()
    {
        if (!IsPlaying || IsPaused || !songInstance.isValid()) return;

        // FMOD 타임라인 위치(ms)를 초(sec) 단위로 변환
        songInstance.getTimelinePosition(out int timelineMs);
        SongTime = timelineMs / 1000.0;
    }

    public void StopSong()
    {
        if (songInstance.isValid())
        {
            songInstance.stop(FMOD.Studio.STOP_MODE.IMMEDIATE);
            songInstance.release();
        }
        IsPlaying = false;
        IsPaused = false;
    }

    private void OnDestroy()
    {
        StopSong();
    }
}
