using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class CreditsPanel : MonoBehaviour
{
    [Header("Panel References")]
    public Button closeButton;
    public ScrollRect scrollRect;
    public TextMeshProUGUI creditsText;
    
    [Header("Credits Content")]
    [TextArea(10, 20)]
    public string creditsContent = @"
🎮 OYUN GELİŞTİRİCİLERİ 🎮

Game Designer & Developer
Metin

🎵 MÜZİK & SES 🎵
Ana Menü Müziği
Oyun İçi Müzikleri
Ses Efektleri

🎨 SANAT & TASARIM 🎨
UI/UX Tasarım
Karakter Tasarımı
Çevre Tasarımı

🔧 TEKNİK 🔧
Unity Engine 2022.3 LTS
TextMeshPro
Unity Audio System

💝 ÖZEL TEŞEKKÜRLER 💝
Beta Test Ekibi
Topluluk Geri Bildirimleri
Açık Kaynak Toplulugu

🏆 GAME JAM 🏆
Magara Jam 2025

© 2025 Tüm hakları saklıdır.

Oynadığınız için teşekkürler! ❤️
    ";
    
    [Header("Settings")]
    public bool startHidden = true;
    public float scrollSpeed = 50f;
    public bool autoScroll = false;
    
    private bool isPanelOpen = false;
    
    private void Start()
    {
        // Panel'i başlangıçta gizle
        if (startHidden)
        {
            SetPanelVisibility(false);
        }
        
        // Credits text'ini ayarla
        if (creditsText != null && !string.IsNullOrEmpty(creditsContent))
        {
            creditsText.text = creditsContent;
        }
        
        // Close button eventini bağla
        if (closeButton != null)
        {
            closeButton.onClick.AddListener(CloseCredits);
        }
    }
    
    private void OnDestroy()
    {
        // Event listener'ı temizle
        if (closeButton != null)
        {
            closeButton.onClick.RemoveListener(CloseCredits);
        }
    }
    
    private void Update()
    {
        if (!isPanelOpen) return;
        
        // ESC tuşu ile paneli kapat
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            CloseCredits();
        }
        
        // Otomatik scroll
        if (autoScroll && scrollRect != null)
        {
            float newPosition = scrollRect.verticalNormalizedPosition + (scrollSpeed * Time.deltaTime / 1000f);
            scrollRect.verticalNormalizedPosition = Mathf.Clamp01(newPosition);
            
            // Scroll sonuna geldiğinde başa dön
            if (scrollRect.verticalNormalizedPosition >= 1f)
            {
                scrollRect.verticalNormalizedPosition = 0f;
            }
        }
        
        // Manuel scroll kontrolleri
        if (Input.GetKey(KeyCode.UpArrow) && scrollRect != null)
        {
            float newPosition = scrollRect.verticalNormalizedPosition + (scrollSpeed * 2 * Time.deltaTime / 1000f);
            scrollRect.verticalNormalizedPosition = Mathf.Clamp01(newPosition);
        }
        
        if (Input.GetKey(KeyCode.DownArrow) && scrollRect != null)
        {
            float newPosition = scrollRect.verticalNormalizedPosition - (scrollSpeed * 2 * Time.deltaTime / 1000f);
            scrollRect.verticalNormalizedPosition = Mathf.Clamp01(newPosition);
        }
    }
    
    /// <summary>
    /// Credits panelini açar
    /// </summary>
    public void OpenCredits()
    {
        SetPanelVisibility(true);
        
        // Scroll'u başa al
        if (scrollRect != null)
        {
            scrollRect.verticalNormalizedPosition = 0f;
        }
    }
    
    /// <summary>
    /// Credits panelini kapatır
    /// </summary>
    public void CloseCredits()
    {
        PlayUIButtonSound();
        SetPanelVisibility(false);
    }
    
    /// <summary>
    /// Panel görünürlüğünü ayarlar
    /// </summary>
    private void SetPanelVisibility(bool visible)
    {
        isPanelOpen = visible;
        gameObject.SetActive(visible);
    }
    
    /// <summary>
    /// Credits içeriğini günceller
    /// </summary>
    public void UpdateCreditsContent(string newContent)
    {
        creditsContent = newContent;
        if (creditsText != null)
        {
            creditsText.text = creditsContent;
        }
    }
    
    /// <summary>
    /// Otomatik scroll'u aç/kapat
    /// </summary>
    public void ToggleAutoScroll()
    {
        autoScroll = !autoScroll;
    }
    
    /// <summary>
    /// Panel açık mı kontrol eder
    /// </summary>
    public bool IsPanelOpen()
    {
        return isPanelOpen;
    }
    
    /// <summary>
    /// UI buton sesi çalar
    /// </summary>
    private void PlayUIButtonSound()
    {
        if (SfxManager.Instance != null)
        {
            SfxManager.Instance.PlayUISfx(0); // ButtonPress sesi (index 0)
        }
    }
}
