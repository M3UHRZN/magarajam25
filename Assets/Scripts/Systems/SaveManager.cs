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

    /// <summary>
    /// Belirli bir seviyeyi tamamlandı olarak işaretle ve bir sonraki seviyeyi aç
    /// </summary>
    public static void CompleteLevel(int completedLevelIndex)
    {
        int nextLevelIndex = completedLevelIndex + 1;
        SetHighestUnlockedLevel(nextLevelIndex);
        Debug.Log($"🎯 Level {completedLevelIndex} completed! Level {nextLevelIndex} unlocked.");
    }

    /// <summary>
    /// Belirli bir seviyenin açık olup olmadığını kontrol et
    /// </summary>
    public static bool IsLevelUnlocked(int levelIndex)
    {
        return levelIndex <= GetHighestUnlockedLevel();
    }

    /// <summary>
    /// Toplam seviye sayısını al (PlayPanelController'dan)
    /// </summary>
    public static int GetTotalLevelCount()
    {
        // PlayPanelController'dan seviye sayısını al
        var playPanel = UnityEngine.Object.FindFirstObjectByType<PlayPanelController>();
        if (playPanel != null)
        {
            // Reflection ile levelSceneNames dizisini al
            var field = typeof(PlayPanelController).GetField("levelSceneNames", 
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            
            if (field != null)
            {
                string[] levelScenes = field.GetValue(playPanel) as string[];
                if (levelScenes != null)
                {
                    return levelScenes.Length;
                }
            }
        }
        
        return 1; // Varsayılan olarak en az 1 seviye var
    }

    /// <summary>
    /// Oyunun tamamlanıp tamamlanmadığını kontrol et
    /// </summary>
    public static bool IsGameCompleted()
    {
        int totalLevels = GetTotalLevelCount();
        int highestUnlocked = GetHighestUnlockedLevel();
        return highestUnlocked > totalLevels;
    }
}


