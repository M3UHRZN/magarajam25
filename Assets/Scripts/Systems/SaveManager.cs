using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// Oyun kayıt sistemi yöneticisi
/// Seviye ilerlemesi, tamamlanan seviyeler ve diğer oyun verilerini yönetir
/// </summary>
public static class SaveManager
{
    // Ana kayıt anahtarları
    private const string KeyHasSave = "player_has_save";
    private const string KeyHighestLevel = "player_highest_level";
    private const string KeyTotalPlayTime = "total_play_time";
    private const string KeyMemoryCardsCollected = "memory_cards_collected";
    
    // Seviye tamamlama anahtarları
    private const string KeyLevelCompletedPrefix = "level_completed_";
    private const string KeyLevelBestTimePrefix = "level_best_time_";
    private const string KeyLevelStarsPrefix = "level_stars_";

    #region Basic Save Management
    
    /// <summary>
    /// Oyuncunun kayıt dosyası var mı?
    /// </summary>
    public static bool HasSave()
    {
        return PlayerPrefs.GetInt(KeyHasSave, 0) == 1;
    }

    /// <summary>
    /// En yüksek açılmış seviye indeksi
    /// </summary>
    public static int GetHighestUnlockedLevel()
    {
        return PlayerPrefs.GetInt(KeyHighestLevel, 1);
    }

    /// <summary>
    /// En yüksek açılmış seviyeyi ayarla
    /// </summary>
    public static void SetHighestUnlockedLevel(int levelIndex)
    {
        int current = GetHighestUnlockedLevel();
        if (levelIndex > current)
        {
            PlayerPrefs.SetInt(KeyHighestLevel, levelIndex);
            Debug.Log($"🔧 SaveManager: En yüksek seviye {current} -> {levelIndex} olarak güncellendi");
        }
        PlayerPrefs.SetInt(KeyHasSave, 1);
        PlayerPrefs.Save();
    }

    /// <summary>
    /// Tüm kayıtları temizle
    /// </summary>
    public static void ClearSave()
    {
        PlayerPrefs.DeleteKey(KeyHasSave);
        PlayerPrefs.DeleteKey(KeyHighestLevel);
        PlayerPrefs.DeleteKey(KeyTotalPlayTime);
        PlayerPrefs.DeleteKey(KeyMemoryCardsCollected);
        
        // Tüm seviye kayıtlarını temizle
        ClearAllLevelData();
        
        PlayerPrefs.Save();
        Debug.Log("🔧 SaveManager: Tüm kayıtlar temizlendi");
    }
    
    #endregion
    
    #region Level Progress Management
    
    /// <summary>
    /// Seviye ilerlemesini kaydet (seviye tamamlandığında çağrılır)
    /// </summary>
    public static void SaveLevelProgress(int completedLevel)
    {
        // Seviyeyi tamamlandı olarak işaretle
        string levelKey = KeyLevelCompletedPrefix + completedLevel;
        PlayerPrefs.SetInt(levelKey, 1);
        
        // Sonraki seviyeyi aç
        SetHighestUnlockedLevel(completedLevel + 1);
        
        // Toplam oyun süresini güncelle
        float totalTime = GetTotalPlayTime() + Time.timeSinceLevelLoad;
        PlayerPrefs.SetFloat(KeyTotalPlayTime, totalTime);
        
        PlayerPrefs.Save();
        
        Debug.Log($"🎉 SaveManager: Seviye {completedLevel} tamamlandı ve kaydedildi");
    }
    
    /// <summary>
    /// Belirli bir seviye tamamlandı mı?
    /// </summary>
    public static bool IsLevelCompleted(int levelIndex)
    {
        string levelKey = KeyLevelCompletedPrefix + levelIndex;
        return PlayerPrefs.GetInt(levelKey, 0) == 1;
    }
    
    /// <summary>
    /// Tamamlanan seviye sayısını al
    /// </summary>
    public static int GetCompletedLevelCount()
    {
        int count = 0;
        for (int i = 1; i <= 20; i++) // Maksimum 20 seviye varsayımı
        {
            if (IsLevelCompleted(i))
            {
                count++;
            }
        }
        return count;
    }
    
    /// <summary>
    /// Tüm seviye verilerini temizle
    /// </summary>
    public static void ClearAllLevelData()
    {
        for (int i = 1; i <= 20; i++) // Maksimum 20 seviye varsayımı
        {
            string levelKey = KeyLevelCompletedPrefix + i;
            string timeKey = KeyLevelBestTimePrefix + i;
            string starsKey = KeyLevelStarsPrefix + i;
            
            PlayerPrefs.DeleteKey(levelKey);
            PlayerPrefs.DeleteKey(timeKey);
            PlayerPrefs.DeleteKey(starsKey);
        }
        
        Debug.Log("🔧 SaveManager: Tüm seviye verileri temizlendi");
    }
    
    #endregion
    
    #region Level Statistics
    
    /// <summary>
    /// Seviyenin en iyi süresini kaydet
    /// </summary>
    public static void SaveLevelBestTime(int levelIndex, float completionTime)
    {
        string timeKey = KeyLevelBestTimePrefix + levelIndex;
        float currentBest = PlayerPrefs.GetFloat(timeKey, float.MaxValue);
        
        if (completionTime < currentBest)
        {
            PlayerPrefs.SetFloat(timeKey, completionTime);
            PlayerPrefs.Save();
            Debug.Log($"🏆 SaveManager: Seviye {levelIndex} için yeni rekor: {completionTime:F2}s");
        }
    }
    
    /// <summary>
    /// Seviyenin en iyi süresini al
    /// </summary>
    public static float GetLevelBestTime(int levelIndex)
    {
        string timeKey = KeyLevelBestTimePrefix + levelIndex;
        return PlayerPrefs.GetFloat(timeKey, 0f);
    }
    
    /// <summary>
    /// Seviyenin yıldız sayısını kaydet (1-3 arası)
    /// </summary>
    public static void SaveLevelStars(int levelIndex, int stars)
    {
        string starsKey = KeyLevelStarsPrefix + levelIndex;
        int currentStars = PlayerPrefs.GetInt(starsKey, 0);
        
        if (stars > currentStars)
        {
            PlayerPrefs.SetInt(starsKey, Mathf.Clamp(stars, 0, 3));
            PlayerPrefs.Save();
            Debug.Log($"⭐ SaveManager: Seviye {levelIndex} için {stars} yıldız kaydedildi");
        }
    }
    
    /// <summary>
    /// Seviyenin yıldız sayısını al
    /// </summary>
    public static int GetLevelStars(int levelIndex)
    {
        string starsKey = KeyLevelStarsPrefix + levelIndex;
        return PlayerPrefs.GetInt(starsKey, 0);
    }
    
    #endregion
    
    #region Memory Cards
    
    /// <summary>
    /// Toplanan hafıza kartı sayısını kaydet
    /// </summary>
    public static void SaveMemoryCardsCollected(int count)
    {
        PlayerPrefs.SetInt(KeyMemoryCardsCollected, count);
        PlayerPrefs.Save();
        Debug.Log($"🔧 SaveManager: {count} hafıza kartı kaydedildi");
    }
    
    /// <summary>
    /// Toplanan hafıza kartı sayısını al
    /// </summary>
    public static int GetMemoryCardsCollected()
    {
        return PlayerPrefs.GetInt(KeyMemoryCardsCollected, 0);
    }
    
    #endregion
    
    #region Play Time
    
    /// <summary>
    /// Toplam oyun süresini kaydet
    /// </summary>
    public static void SaveTotalPlayTime(float time)
    {
        PlayerPrefs.SetFloat(KeyTotalPlayTime, time);
        PlayerPrefs.Save();
    }
    
    /// <summary>
    /// Toplam oyun süresini al
    /// </summary>
    public static float GetTotalPlayTime()
    {
        return PlayerPrefs.GetFloat(KeyTotalPlayTime, 0f);
    }
    
    /// <summary>
    /// Oyun süresini formatlanmış string olarak al
    /// </summary>
    public static string GetFormattedPlayTime()
    {
        float totalTime = GetTotalPlayTime();
        int hours = Mathf.FloorToInt(totalTime / 3600f);
        int minutes = Mathf.FloorToInt((totalTime % 3600f) / 60f);
        int seconds = Mathf.FloorToInt(totalTime % 60f);
        
        if (hours > 0)
        {
            return $"{hours:00}:{minutes:00}:{seconds:00}";
        }
        else
        {
            return $"{minutes:00}:{seconds:00}";
        }
    }
    
    #endregion
    
    #region Game Statistics
    
    /// <summary>
    /// Oyun istatistiklerini al
    /// </summary>
    public static GameStatistics GetGameStatistics()
    {
        return new GameStatistics
        {
            totalPlayTime = GetTotalPlayTime(),
            completedLevels = GetCompletedLevelCount(),
            highestUnlockedLevel = GetHighestUnlockedLevel(),
            memoryCardsCollected = GetMemoryCardsCollected()
        };
    }
    
    #endregion
    
    #region Debug
    
    /// <summary>
    /// Tüm kayıt anahtarlarını listele (Debug için)
    /// </summary>
    public static void DebugListAllKeys()
    {
        Debug.Log("🔧 SaveManager Debug - Tüm kayıt anahtarları:");
        Debug.Log($"HasSave: {HasSave()}");
        Debug.Log($"HighestLevel: {GetHighestUnlockedLevel()}");
        Debug.Log($"CompletedLevels: {GetCompletedLevelCount()}");
        Debug.Log($"TotalPlayTime: {GetFormattedPlayTime()}");
        Debug.Log($"MemoryCards: {GetMemoryCardsCollected()}");
        
        for (int i = 1; i <= 5; i++)
        {
            if (IsLevelCompleted(i))
            {
                Debug.Log($"Level {i}: Completed (Best Time: {GetLevelBestTime(i):F2}s, Stars: {GetLevelStars(i)})");
            }
        }
    }
    
    #endregion
}

/// <summary>
/// Oyun istatistikleri veri yapısı
/// </summary>
[System.Serializable]
public struct GameStatistics
{
    public float totalPlayTime;
    public int completedLevels;
    public int highestUnlockedLevel;
    public int memoryCardsCollected;
}


