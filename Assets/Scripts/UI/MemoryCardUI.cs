using UnityEngine;
using UnityEngine.UI;
using TMPro;
using DG.Tweening;
using System.Collections;

/// <summary>
/// Hafıza kartı UI yöneticisi - kart görüntüleme ve animasyonları
/// </summary>
public class MemoryCardUI : MonoBehaviour
{
    [Header("UI Elements")]
    [SerializeField] private GameObject cardPanel;
    [SerializeField] private Image cardImage;
    [SerializeField] private TextMeshProUGUI cardText;
    [SerializeField] private TextMeshProUGUI headerText;
    
    [Header("Typewriter Effect")]
    [SerializeField] private float typewriterSpeed = 0.05f; // Saniye başına karakter hızı
    [SerializeField] private bool useTypewriterEffect = true;
    
    [Header("Image Animation")]
    [SerializeField] private float swayDistance = 5f; // Ne kadar uzağa gidecek (pixel)
    [SerializeField] private float swaySpeed = 1f; // Saniyede kaç pixel hareket edecek
    [SerializeField] private bool useImageAnimation = true;
    
    // State
    private bool isCardOpen = false;
    private Coroutine typewriterCoroutine;
    private Tween imageSwayTween;
    
    #region Unity Lifecycle
    
    private void Awake()
    {
        SetupUI();
    }
    
    private void OnDestroy()
    {
        // Coroutine'leri temizle
        if (typewriterCoroutine != null)
        {
            StopCoroutine(typewriterCoroutine);
        }
        
        // Tween'leri temizle
        imageSwayTween?.Kill();
    }
    
    #endregion
    
    #region Setup
    
    private void SetupUI()
    {
        if (cardPanel != null)
        {
            cardPanel.SetActive(false);
        }
    }
    
    #endregion
    
    #region Public Interface
    
    /// <summary>
    /// Hafıza kartını göster
    /// </summary>
    public void ShowCard(MemoryCardData cardData)
    {
        if (cardPanel == null || cardData == null) return;
        
        isCardOpen = true;
        
        // Önce panel'i göster
        cardPanel.SetActive(true);
        
        // Sonra kart verilerini ayarla (coroutine için panel aktif olmalı)
        SetCardData(cardData);
        
        Debug.Log($"🔧 Memory Card UI: Showing card - {cardData.cardName}");
    }
    
    /// <summary>
    /// Hafıza kartını gizle
    /// </summary>
    public void HideCard()
    {
        if (cardPanel == null || !isCardOpen) return;
        
        isCardOpen = false;
        
        // Görsel animasyonunu durdur
        StopImageSwayAnimation();
        
        // Panel'i gizle
        cardPanel.SetActive(false);
        Debug.Log("🔧 Memory Card UI: Card hidden");
    }
    
    /// <summary>
    /// Kart açık mı?
    /// </summary>
    public bool IsCardOpen()
    {
        return isCardOpen;
    }
    
    #endregion
    
    #region Private Methods
    
    private void SetCardData(MemoryCardData cardData)
    {
        Debug.Log($"🔧 SetCardData called - CardData: {cardData?.cardName}");
        
        // Header'ı ayarla
        if (headerText != null)
        {
            headerText.text = cardData.cardName;
            Debug.Log($"🔧 Header set: {cardData.cardName}");
        }
        
        // Görseli ayarla
        if (cardImage != null && cardData.cardImage != null)
        {
            cardImage.sprite = cardData.cardImage;
            cardImage.preserveAspect = true; // Preserve Aspect'i aktif et
            
            // Görsel animasyonunu başlat
            if (useImageAnimation)
            {
                StartImageSwayAnimation();
            }
            
            Debug.Log($"🔧 Image set: {cardData.cardImage.name}");
        }
        else
        {
            Debug.LogWarning($"🔧 Image not set - cardImage null: {cardImage == null}, cardData.cardImage null: {cardData?.cardImage == null}");
        }
        
        // Metni ayarla (daktilo efekti ile)
        if (cardText != null)
        {
            Debug.Log($"🔧 Setting text: {cardData.cardText}");
            
            // Önceki coroutine'i durdur
            if (typewriterCoroutine != null)
            {
                StopCoroutine(typewriterCoroutine);
            }
            
            if (useTypewriterEffect)
            {
                Debug.Log($"🔧 Starting typewriter effect - useTypewriterEffect: {useTypewriterEffect}");
                typewriterCoroutine = StartCoroutine(TypewriterEffect(cardData.cardText));
            }
            else
            {
                Debug.Log($"🔧 Setting text directly - useTypewriterEffect: {useTypewriterEffect}");
                cardText.text = cardData.cardText;
            }
        }
        else
        {
            Debug.LogError("🔧 cardText is NULL!");
        }
    }
    
    /// <summary>
    /// Daktilo efekti - yazıyı harf harf göster
    /// </summary>
    private IEnumerator TypewriterEffect(string fullText)
    {
        cardText.text = "";
        
        for (int i = 0; i <= fullText.Length; i++)
        {
            cardText.text = fullText.Substring(0, i);
            yield return new WaitForSeconds(typewriterSpeed);
        }
        
        typewriterCoroutine = null;
    }
    
    /// <summary>
    /// Görsel salınım animasyonunu başlat - yumuşak sağa-sola hareket
    /// </summary>
    private void StartImageSwayAnimation()
    {
        if (cardImage == null) return;
        
        // Mevcut animasyonu durdur
        StopImageSwayAnimation();
        
        // Süreyi hesapla: mesafe / hız
        float duration = swayDistance / swaySpeed;
        
        // Yumuşak sağa-sola salınım animasyonu
        imageSwayTween = cardImage.rectTransform
            .DOAnchorPosX(swayDistance, duration)
            .SetEase(Ease.InOutSine)
            .SetLoops(-1, LoopType.Yoyo);
    }
    
    /// <summary>
    /// Görsel salınım animasyonunu durdur
    /// </summary>
    private void StopImageSwayAnimation()
    {
        if (imageSwayTween != null)
        {
            imageSwayTween.Kill();
            imageSwayTween = null;
        }
        
        // Görseli orijinal pozisyonuna getir
        if (cardImage != null)
        {
            cardImage.rectTransform.anchoredPosition = Vector2.zero;
        }
    }
    
    #endregion
    
}
