using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class CreditsPanel : MonoBehaviour
{
    [Header("Credits Text")]
    public TextMeshProUGUI creditsText;
    
    [Header("Credits Content")]
    [TextArea(15, 25)]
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
    
    [Header("Animation Settings")]
    public float scrollSpeed = 30f; // Piksel/saniye
    public float waitTimeAtEnd = 2f; // Sonunda bekleme süresi (saniye)
    public string mainMenuSceneName = "StartMenu"; // Ana menü sahne adı
    
    private bool isCreditsPlaying = false;
    private float startY;
    private float endY;
    private RectTransform textRectTransform;
    private float creditsHeight;
    private float screenHeight;
    
    private void Start()
    {
        // Panel'i başlangıçta gizle
        gameObject.SetActive(false);
        
        // Credits text'ini ayarla
        if (creditsText != null && !string.IsNullOrEmpty(creditsContent))
        {
            creditsText.text = creditsContent;
            textRectTransform = creditsText.rectTransform;
        }
        
        // Ekran yüksekliğini al
        screenHeight = Screen.height;
    }
    
    private void OnDestroy()
    {
        // Temizlik gerekli değil
    }
    
    private void Update()
    {
        if (!isCreditsPlaying) return;
        
        // ESC tuşu ile ana menüye dön
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            ReturnToMainMenu();
        }
        
        // Credits text'ini yukarı doğru hareket ettir
        if (textRectTransform != null)
        {
            float currentY = textRectTransform.anchoredPosition.y;
            float newY = currentY + (scrollSpeed * Time.deltaTime);
            textRectTransform.anchoredPosition = new Vector2(textRectTransform.anchoredPosition.x, newY);
            
            // Debug bilgisi (ilk 5 saniye)
            if (Time.timeSinceLevelLoad < 5f)
            {
                Debug.Log($"Credits Y Position: {currentY:F1} -> {newY:F1}");
            }
            
            // Text'in sonu ekranın üstünden geçtiyse ana menüye dön
            float endCondition = creditsHeight + screenHeight;
            if (currentY > endCondition)
            {
                Debug.Log($"Credits sona erdi! Current Y: {currentY}, End Condition: {endCondition}");
                StartCoroutine(WaitAndReturnToMainMenu());
            }
        }
    }
    
    /// <summary>
    /// Credits panelini açar
    /// </summary>
    public void OpenCredits()
    {
        if (creditsText == null)
        {
            Debug.LogError("CreditsText bulunamadı!");
            return;
        }
        
        gameObject.SetActive(true);
        isCreditsPlaying = true;
        
        // Text'i ayarla
        textRectTransform = creditsText.rectTransform;
        
        // Text boyutunu zorla hesapla
        creditsText.ForceMeshUpdate();
        creditsHeight = creditsText.preferredHeight;
        
        // Ekran yüksekliğini yeniden al
        if (screenHeight <= 0)
        {
            screenHeight = Screen.height;
        }
        
        // Text'i ekranın altına yerleştir
        startY = -screenHeight;
        textRectTransform.anchoredPosition = new Vector2(0, startY);
        
        Debug.Log($"Credits başladı! Screen Height: {screenHeight}, Credits Height: {creditsHeight}, Start Y: {startY}");
    }
    
    /// <summary>
    /// Ana menüye dön
    /// </summary>
    public void ReturnToMainMenu()
    {
        isCreditsPlaying = false;
        gameObject.SetActive(false);
        
        // Ana menü sahnesine geç
        SceneManager.LoadScene(mainMenuSceneName);
    }
    
    /// <summary>
    /// Bekle ve ana menüye dön
    /// </summary>
    private System.Collections.IEnumerator WaitAndReturnToMainMenu()
    {
        isCreditsPlaying = false;
        yield return new WaitForSeconds(waitTimeAtEnd);
        ReturnToMainMenu();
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
    /// Credits oynatılıyor mu kontrol eder
    /// </summary>
    public bool IsCreditsPlaying()
    {
        return isCreditsPlaying;
    }
    
    /// <summary>
    /// Credits durumunu kontrol et (Debug için)
    /// </summary>
    [ContextMenu("Debug Credits Status")]
    public void DebugCreditsStatus()
    {
        Debug.Log("=== CREDITS DEBUG ===");
        Debug.Log($"Credits Text: {(creditsText != null ? "Var" : "YOK!")}");
        Debug.Log($"Text RectTransform: {(textRectTransform != null ? "Var" : "YOK!")}");
        Debug.Log($"Is Credits Playing: {isCreditsPlaying}");
        Debug.Log($"GameObject Active: {gameObject.activeInHierarchy}");
        Debug.Log($"Screen Height: {screenHeight}");
        Debug.Log($"Credits Height: {creditsHeight}");
        Debug.Log($"Scroll Speed: {scrollSpeed}");
        
        if (textRectTransform != null)
        {
            Debug.Log($"Text Position: {textRectTransform.anchoredPosition}");
        }
        
        if (creditsText != null)
        {
            Debug.Log($"Text Content Length: {creditsText.text.Length}");
        }
    }
}
