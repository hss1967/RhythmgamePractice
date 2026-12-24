using UnityEngine;
using FMODUnity;

public enum UITheme
{
    Starlight = 0,
    MinimalDark = 1,
    IidxClassic = 2
}

public static class GameSession
{
    private const string ScrollSpeedPrefKey = "NoteScrollSpeed";
    private const string OffsetMsPrefKey = "JudgementOffsetMs";
    private const string UIThemePrefKey = "UITheme";

    public const float MinScrollSpeed = 3.0f;
    public const float MaxScrollSpeed = 20.0f;
    public const float ScrollSpeedStep = 0.5f;

    public const int MinOffsetMs = -200;
    public const int MaxOffsetMs = 200;
    public const int OffsetStepMs = 5;

    public static string selectedChartPath;
    public static EventReference selectedFmodEvent;
    public static string selectedSongKey;    // 폴더명 (예: "1번")
    public static string selectedSongTitle;  // 표시명 (예: "Milkyway Fantasia")
    public static string selectedDifficulty; // 예: "EASY", "NORMAL", "HARD"
    public static bool openSongSelectOnLoad = false;
    public static int lastSelectedSongIndex = 0;

    private static bool speedLoaded = false;
    private static float noteScrollSpeed = 8.0f;

    private static bool offsetLoaded = false;
    private static int judgementOffsetMs = 0;

    private static bool themeLoaded = false;
    private static UITheme currentTheme = UITheme.Starlight;

    public static UITheme CurrentTheme
    {
        get
        {
            if (!themeLoaded)
            {
                currentTheme = (UITheme)PlayerPrefs.GetInt(UIThemePrefKey, (int)UITheme.Starlight);
                themeLoaded = true;
            }
            return currentTheme;
        }
        set
        {
            currentTheme = value;
            themeLoaded = true;
            PlayerPrefs.SetInt(UIThemePrefKey, (int)currentTheme);
            PlayerPrefs.Save();
        }
    }

    public static UITheme ToggleTheme()
    {
        int next = ((int)CurrentTheme + 1) % 3;
        CurrentTheme = (UITheme)next;
        return CurrentTheme;
    }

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

    public static int JudgementOffsetMs
    {
        get
        {
            if (!offsetLoaded)
            {
                judgementOffsetMs = Mathf.Clamp(PlayerPrefs.GetInt(OffsetMsPrefKey, 0), MinOffsetMs, MaxOffsetMs);
                offsetLoaded = true;
            }
            return judgementOffsetMs;
        }
        set
        {
            judgementOffsetMs = Mathf.Clamp(value, MinOffsetMs, MaxOffsetMs);
            offsetLoaded = true;
            PlayerPrefs.SetInt(OffsetMsPrefKey, judgementOffsetMs);
            PlayerPrefs.Save();
        }
    }

    public static float AdjustScrollSpeed(float delta)
    {
        NoteScrollSpeed = NoteScrollSpeed + delta;
        return NoteScrollSpeed;
    }

    public static int AdjustOffsetMs(int deltaMs)
    {
        JudgementOffsetMs = JudgementOffsetMs + deltaMs;
        return JudgementOffsetMs;
    }

    public static string CalculateRank(double accuracy)
    {
        if (accuracy >= 95.0) return "S";
        if (accuracy >= 90.0) return "A";
        if (accuracy >= 80.0) return "B";
        if (accuracy >= 70.0) return "C";
        return "D";
    }

    private static string GetRecordPrefix(string songKey, string difficulty)
    {
        string sk = string.IsNullOrEmpty(songKey) ? "unknown" : songKey;
        string df = string.IsNullOrEmpty(difficulty) ? "EASY" : difficulty.ToUpperInvariant();
        return $"Best_{sk}_{df}";
    }

    public static bool TrySaveRecord(string songKey, string difficulty, int score, double accuracy, string rank)
    {
        string prefix = GetRecordPrefix(songKey, difficulty);
        int prevBest = PlayerPrefs.GetInt(prefix + "_Score", -1);
        if (score > prevBest)
        {
            PlayerPrefs.SetInt(prefix + "_Score", score);
            PlayerPrefs.SetFloat(prefix + "_Acc", (float)accuracy);
            PlayerPrefs.SetString(prefix + "_Rank", rank);
            PlayerPrefs.Save();
            return true;
        }
        return false;
    }

    public static bool TryGetRecord(string songKey, string difficulty, out int score, out float accuracy, out string rank)
    {
        string prefix = GetRecordPrefix(songKey, difficulty);
        score = PlayerPrefs.GetInt(prefix + "_Score", -1);
        if (score < 0)
        {
            accuracy = 0f;
            rank = "-";
            return false;
        }
        accuracy = PlayerPrefs.GetFloat(prefix + "_Acc", 0f);
        rank = PlayerPrefs.GetString(prefix + "_Rank", "-");
        return true;
    }
}
