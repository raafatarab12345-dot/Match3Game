using UnityEngine;
using System.Collections.Generic;

public static class SaveManager
{
    const string KEY_CURRENT_LEVEL = "match3_current_level";
    const string KEY_LEVEL_DATA = "match3_level_{0}";
    const string KEY_SETTINGS = "match3_settings";
    const string KEY_TOTAL_STARS = "match3_total_stars";

    [System.Serializable]
    public class LevelSaveData
    {
        public int stars;
        public int bestScore;
        public bool unlocked;
    }

    [System.Serializable]
    public class SettingsData
    {
        public float musicVolume = 0.5f;
        public float sfxVolume = 0.7f;
        public bool vibration = true;
        public string language = "ar";
    }

    public static int GetCurrentLevel() => PlayerPrefs.GetInt(KEY_CURRENT_LEVEL, 0);
    public static void SetCurrentLevel(int level) => PlayerPrefs.SetInt(KEY_CURRENT_LEVEL, level);

    public static LevelSaveData GetLevelData(int levelIndex)
    {
        string json = PlayerPrefs.GetString(string.Format(KEY_LEVEL_DATA, levelIndex), "{}");
        return JsonUtility.FromJson<LevelSaveData>(json);
    }

    public static void SaveLevelResult(int levelIndex, int stars, int score)
    {
        var data = GetLevelData(levelIndex);
        data.unlocked = true;
        data.stars = Mathf.Max(data.stars, stars);
        data.bestScore = Mathf.Max(data.bestScore, score);

        PlayerPrefs.SetString(string.Format(KEY_LEVEL_DATA, levelIndex), JsonUtility.ToJson(data));

        if (levelIndex + 1 > GetCurrentLevel())
            SetCurrentLevel(levelIndex + 1);

        int totalStars = PlayerPrefs.GetInt(KEY_TOTAL_STARS, 0);
        PlayerPrefs.SetInt(KEY_TOTAL_STARS, totalStars + stars);

        PlayerPrefs.Save();
    }

    public static bool IsLevelUnlocked(int levelIndex)
    {
        if (levelIndex == 0) return true;
        return GetLevelData(levelIndex).unlocked;
    }

    public static int GetLevelStars(int levelIndex) => GetLevelData(levelIndex).stars;
    public static int GetTotalStars() => PlayerPrefs.GetInt(KEY_TOTAL_STARS, 0);

    public static SettingsData GetSettings()
    {
        string json = PlayerPrefs.GetString(KEY_SETTINGS, "{}");
        return JsonUtility.FromJson<SettingsData>(json);
    }

    public static void SaveSettings(SettingsData settings)
    {
        PlayerPrefs.SetString(KEY_SETTINGS, JsonUtility.ToJson(settings));
        PlayerPrefs.Save();
        AudioListener.volume = settings.musicVolume;
    }
}