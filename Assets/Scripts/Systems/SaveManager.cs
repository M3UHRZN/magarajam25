using UnityEngine;

public static class SaveManager
{
    private const string KeyHasSave = "player_has_save";
    private const string KeyHighestLevel = "player_highest_level";

    public static bool HasSave()
    {
        return PlayerPrefs.GetInt(KeyHasSave, 0) == 1;
    }

    public static int GetHighestUnlockedLevel()
    {
        return PlayerPrefs.GetInt(KeyHighestLevel, 1);
    }

    public static void SetHighestUnlockedLevel(int levelIndex)
    {
        int current = GetHighestUnlockedLevel();
        if (levelIndex > current)
        {
            PlayerPrefs.SetInt(KeyHighestLevel, levelIndex);
        }
        PlayerPrefs.SetInt(KeyHasSave, 1);
        PlayerPrefs.Save();
    }

    public static void ClearSave()
    {
        PlayerPrefs.DeleteKey(KeyHasSave);
        PlayerPrefs.DeleteKey(KeyHighestLevel);
        PlayerPrefs.Save();
    }
}


