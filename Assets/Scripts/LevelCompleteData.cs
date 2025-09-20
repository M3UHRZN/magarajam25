using UnityEngine;

/// <summary>
/// Seviye tamamlama veri yapısı - ScriptableObject
/// Her seviye için ayrı asset oluşturulabilir
/// </summary>
[CreateAssetMenu(fileName = "New Level Complete Data", menuName = "Game/Level Complete Data")]
public class LevelCompleteData : ScriptableObject
{
    [Header("Level Information")]
    [Tooltip("Seviye indeksi (1, 2, 3, vs.)")]
    public int levelIndex = 1;
    
    [Tooltip("Seviye adı")]
    public string levelName = "Seviye 1";
    
    [Header("Completion Settings")]
    [Tooltip("Sonraki seviyenin sahne adı (boş bırakılırsa ana menüye döner)")]
    public string nextLevelSceneName = "";
    
    [Tooltip("Ana menü sahne adı")]
    public string mainMenuSceneName = "StartMenu";
    
    [Header("Completion Requirements")]
    [Tooltip("Seviyeyi tamamlamak için gerekli robot sayısı (0 = gerekmez)")]
    public int requiredRobots = 0;
    
    [Tooltip("Seviyeyi tamamlamak için gerekli hafıza kartı sayısı (0 = gerekmez)")]
    public int requiredMemoryCards = 0;
    
    [Tooltip("Seviyeyi tamamlamak için gerekli chip sayısı (0 = gerekmez)")]
    public int requiredChips = 0;
    
    [Header("Time Limits")]
    [Tooltip("3 yıldız için maksimum süre (saniye, 0 = sınırsız)")]
    public float threeStarTime = 0f;
    
    [Tooltip("2 yıldız için maksimum süre (saniye, 0 = sınırsız)")]
    public float twoStarTime = 0f;
    
    [Tooltip("1 yıldız için maksimum süre (saniye, 0 = sınırsız)")]
    public float oneStarTime = 0f;
    
    [Header("Rewards")]
    [Tooltip("Bu seviyeyi tamamladığında açılacak yeni özellikler")]
    public string[] unlockedFeatures;
    
    [Tooltip("Bu seviyeyi tamamladığında verilecek bonus puan")]
    public int bonusPoints = 0;
    
    [Header("Completion Messages")]
    [Tooltip("Seviye tamamlandığında gösterilecek mesaj")]
    [TextArea(2, 4)]
    public string completionMessage = "Tebrikler! Seviye tamamlandı!";
    
    [Tooltip("3 yıldız mesajı")]
    [TextArea(1, 2)]
    public string threeStarMessage = "Mükemmel! 3 yıldız kazandınız!";
    
    [Tooltip("2 yıldız mesajı")]
    [TextArea(1, 2)]
    public string twoStarMessage = "Harika! 2 yıldız kazandınız!";
    
    [Tooltip("1 yıldız mesajı")]
    [TextArea(1, 2)]
    public string oneStarMessage = "İyi! 1 yıldız kazandınız!";
    
    [Header("Visual Settings")]
    [Tooltip("Seviye tamamlama ekranında gösterilecek arka plan rengi")]
    public Color backgroundColor = Color.black;
    
    [Tooltip("Seviye tamamlama ekranında gösterilecek metin rengi")]
    public Color textColor = Color.white;
    
    [Tooltip("Seviye tamamlama ekranında gösterilecek buton rengi")]
    public Color buttonColor = Color.blue;
    
    #region Public Methods
    
    /// <summary>
    /// Seviye verilerinin geçerli olup olmadığını kontrol et
    /// </summary>
    public bool IsValid()
    {
        bool levelIndexValid = levelIndex > 0;
        bool levelNameValid = !string.IsNullOrEmpty(levelName);
        
        Debug.Log($"🔧 LevelCompleteData Validation - Index: {levelIndexValid} ({levelIndex}), Name: {levelNameValid} ('{levelName}')");
        
        return levelIndexValid && levelNameValid;
    }
    
    /// <summary>
    /// Seviyenin yıldız sayısını hesapla (süreye göre)
    /// </summary>
    public int CalculateStars(float completionTime)
    {
        if (threeStarTime > 0 && completionTime <= threeStarTime)
            return 3;
        else if (twoStarTime > 0 && completionTime <= twoStarTime)
            return 2;
        else if (oneStarTime > 0 && completionTime <= oneStarTime)
            return 1;
        else
            return 0;
    }
    
    /// <summary>
    /// Seviyenin tamamlanabilir olup olmadığını kontrol et
    /// </summary>
    public bool CanCompleteLevel(int currentRobots, int currentMemoryCards, int currentChips)
    {
        bool robotsOk = requiredRobots == 0 || currentRobots >= requiredRobots;
        bool memoryCardsOk = requiredMemoryCards == 0 || currentMemoryCards >= requiredMemoryCards;
        bool chipsOk = requiredChips == 0 || currentChips >= requiredChips;
        
        return robotsOk && memoryCardsOk && chipsOk;
    }
    
    /// <summary>
    /// Seviyenin tamamlanması için eksik olan şeyleri al
    /// </summary>
    public string GetMissingRequirements(int currentRobots, int currentMemoryCards, int currentChips)
    {
        System.Collections.Generic.List<string> missing = new System.Collections.Generic.List<string>();
        
        if (requiredRobots > 0 && currentRobots < requiredRobots)
        {
            missing.Add($"{requiredRobots - currentRobots} robot daha");
        }
        
        if (requiredMemoryCards > 0 && currentMemoryCards < requiredMemoryCards)
        {
            missing.Add($"{requiredMemoryCards - currentMemoryCards} hafıza kartı daha");
        }
        
        if (requiredChips > 0 && currentChips < requiredChips)
        {
            missing.Add($"{requiredChips - currentChips} chip daha");
        }
        
        if (missing.Count == 0)
            return "";
        
        return "Eksik: " + string.Join(", ", missing);
    }
    
    /// <summary>
    /// Seviyenin özet bilgisini al
    /// </summary>
    public string GetSummary()
    {
        return $"Level: {levelName} | Next: {nextLevelSceneName} | Requirements: {requiredRobots}R/{requiredMemoryCards}MC/{requiredChips}C";
    }
    
    /// <summary>
    /// Yıldız mesajını al
    /// </summary>
    public string GetStarMessage(int stars)
    {
        switch (stars)
        {
            case 3: return threeStarMessage;
            case 2: return twoStarMessage;
            case 1: return oneStarMessage;
            default: return completionMessage;
        }
    }
    
    #endregion
    
    #region Unity Editor
    
    private void OnValidate()
    {
        // Editor'da değişiklik yapıldığında otomatik kontroller
        if (levelIndex <= 0)
        {
            levelIndex = 1;
        }
        
        if (string.IsNullOrEmpty(levelName))
        {
            levelName = $"Seviye {levelIndex}";
        }
        
        // Zaman sınırlarını kontrol et
        if (threeStarTime > 0 && twoStarTime > 0 && threeStarTime >= twoStarTime)
        {
            twoStarTime = threeStarTime * 1.5f;
        }
        
        if (twoStarTime > 0 && oneStarTime > 0 && twoStarTime >= oneStarTime)
        {
            oneStarTime = twoStarTime * 1.5f;
        }
    }
    
    #endregion
}
