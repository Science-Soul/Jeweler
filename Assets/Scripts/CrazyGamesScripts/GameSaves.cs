using UnityEngine;
using CrazyGames;

public static class GameSaves
{
    private const string KEY_HIGHEST_LEVEL = "highestUnlockedLevelIndex";
    private const string KEY_HIGHEST_EXTRA_LEVEL = "highestUnlockedExtraLevelIndexDelta";
    private const string KEY_FIRST_LEVEL_COMPLETED = "isFirstLevelCompleted";

    public static int highestUnlockedLevelIndex = 1;
    public static int highestUnlockedExtraLevelIndexDelta = 1;
    public static bool isFirstLevelCompleted = false;

    public static void Load()
    {
        if (CrazySDK.IsAvailable)
        {
            highestUnlockedLevelIndex = CrazySDK.Data.GetInt(KEY_HIGHEST_LEVEL, 1);
            highestUnlockedExtraLevelIndexDelta = CrazySDK.Data.GetInt(KEY_HIGHEST_EXTRA_LEVEL, 1);
            isFirstLevelCompleted = CrazySDK.Data.GetInt(KEY_FIRST_LEVEL_COMPLETED, 0) == 1;
        }
        else
        {
            highestUnlockedLevelIndex = PlayerPrefs.GetInt(KEY_HIGHEST_LEVEL, 1);
            highestUnlockedExtraLevelIndexDelta = PlayerPrefs.GetInt(KEY_HIGHEST_EXTRA_LEVEL, 1);
            isFirstLevelCompleted = PlayerPrefs.GetInt(KEY_FIRST_LEVEL_COMPLETED, 0) == 1;
        }

        Debug.Log($"[GameSaves] Загружено: isFirstLevelCompleted = {isFirstLevelCompleted}, level = {highestUnlockedLevelIndex}");
    }

    public static void Save()
    {
        if (CrazySDK.IsAvailable)
        {
            CrazySDK.Data.SetInt(KEY_HIGHEST_LEVEL, highestUnlockedLevelIndex);
            CrazySDK.Data.SetInt(KEY_HIGHEST_EXTRA_LEVEL, highestUnlockedExtraLevelIndexDelta);
            CrazySDK.Data.SetInt(KEY_FIRST_LEVEL_COMPLETED, isFirstLevelCompleted ? 1 : 0);
        }
        else
        {
            PlayerPrefs.SetInt(KEY_HIGHEST_LEVEL, highestUnlockedLevelIndex);
            PlayerPrefs.SetInt(KEY_HIGHEST_EXTRA_LEVEL, highestUnlockedExtraLevelIndexDelta);
            PlayerPrefs.SetInt(KEY_FIRST_LEVEL_COMPLETED, isFirstLevelCompleted ? 1 : 0);
            PlayerPrefs.Save();
        }

        Debug.Log($"[GameSaves] Сохранено: isFirstLevelCompleted = {isFirstLevelCompleted}, level = {highestUnlockedLevelIndex}");
    }
}
