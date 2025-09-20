using UnityEngine;

/// <summary>
/// Hafıza kartı veri yapısı - ScriptableObject
/// Her hafıza kartı için ayrı asset oluşturulabilir
/// </summary>
[CreateAssetMenu(fileName = "New Memory Card", menuName = "Game/Memory Card")]
public class MemoryCardData : ScriptableObject
{
    [Header("Card Information")]
    [Tooltip("Kartın adı")]
    public string cardName;
    
    [Tooltip("Kartın görseli (üst kısımda gösterilecek)")]
    public Sprite cardImage;
    
    [Header("Card Content")]
    [Tooltip("Kartın metni (alt kısımda daktilo fontu ile gösterilecek)")]
    [TextArea(5, 15)]
    public string cardText;
    
    [Header("Optional Settings")]
    [Tooltip("Kartın benzersiz ID'si (ileride kullanılabilir)")]
    public string cardID;
    
    [Tooltip("Kartın bulunduğu bölge veya seviye")]
    public string location;
    
    [Tooltip("Kartın önem derecesi (1-5 arası)")]
    [Range(1, 5)]
    public int importance = 1;
    
    #region Public Methods
    
    /// <summary>
    /// Kartın geçerli olup olmadığını kontrol et
    /// </summary>
    public bool IsValid()
    {
        bool nameValid = !string.IsNullOrEmpty(cardName);
        bool imageValid = cardImage != null;
        bool textValid = !string.IsNullOrEmpty(cardText);
        
        Debug.Log($"🔧 Card Validation - Name: {nameValid} ('{cardName}'), Image: {imageValid}, Text: {textValid} ('{cardText}')");
        
        return nameValid && imageValid && textValid;
    }
    
    /// <summary>
    /// Kartın özet bilgisini al
    /// </summary>
    public string GetSummary()
    {
        return $"Card: {cardName} | Location: {location} | Importance: {importance}/5";
    }
    
    #endregion
    
    #region Unity Editor
    
    private void OnValidate()
    {
        // Editor'da değişiklik yapıldığında otomatik ID oluştur
        if (string.IsNullOrEmpty(cardID) && !string.IsNullOrEmpty(cardName))
        {
            cardID = cardName.Replace(" ", "_").ToLower();
        }
    }
    
    #endregion
}