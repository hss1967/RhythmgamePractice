using UnityEngine;
using FMODUnity;

public static class GameSession
{
    private const string ScrollSpeedPrefKey = "NoteScrollSpeed";
    public const float MinScrollSpeed = 3.0f;
    public const float MaxScrollSpeed = 20.0f;
    public const float ScrollSpeedStep = 0.5f;

    public static string selectedChartPath;
    public static EventReference selectedFmodEvent;
    public static string selectedSongTitle;
    public static string selectedDifficulty;

    private static bool speedLoaded = false;
    private static float noteScrollSpeed = 8.0f;

    public static float NoteScrollSpeed
    {
        get
        {
            if (!speedLoaded)
            {
                noteScrollSpeed = Mathf.Clamp(PlayerPrefs.GetFloat(ScrollSpeedPrefKey, 8.0f), MinScrollSpeed, MaxScrollSpeed);
                speedLoaded = true;
            }
            return noteScrollSpeed;
        }
        set
        {
            noteScrollSpeed = Mathf.Clamp(Mathf.Round(value * 2f) * 0.5f, MinScrollSpeed, MaxScrollSpeed);
            speedLoaded = true;
            PlayerPrefs.SetFloat(ScrollSpeedPrefKey, noteScrollSpeed);
            PlayerPrefs.Save();
        }
    }

    public static float AdjustScrollSpeed(float delta)
    {
        NoteScrollSpeed = NoteScrollSpeed + delta;
        return NoteScrollSpeed;
    }
}
