using UnityEngine;
using TMPro;

/// <summary>
/// Daktilo fontu için yardımcı script
/// TextMeshPro'da daktilo tarzı görünüm sağlar
/// </summary>
public class TypewriterFont : MonoBehaviour
{
    [Header("Font Settings")]
    [SerializeField] private TMP_FontAsset typewriterFont;
    [SerializeField] private float characterSpacing = 2f;
    [SerializeField] private float lineSpacing = 1.2f;
    
    [Header("Text Settings")]
    [SerializeField] private Color textColor = Color.black;
    [SerializeField] private float fontSize = 14f;
    
    private TextMeshProUGUI textComponent;
    
    private void Awake()
    {
        textComponent = GetComponent<TextMeshProUGUI>();
        if (textComponent == null)
        {
            textComponent = gameObject.AddComponent<TextMeshProUGUI>();
        }
        
        SetupTypewriterStyle();
    }
    
    private void SetupTypewriterStyle()
    {
        if (textComponent == null) return;
        
        // Font ayarları
        if (typewriterFont != null)
        {
            textComponent.font = typewriterFont;
        }
        
        // Karakter aralığı
        textComponent.characterSpacing = characterSpacing;
        
        // Satır aralığı
        textComponent.lineSpacing = lineSpacing;
        
        // Renk
        textComponent.color = textColor;
        
        // Font boyutu
        textComponent.fontSize = fontSize;
        
        // Hizalama
        textComponent.alignment = TextAlignmentOptions.TopLeft;
        
        // Word wrap
        textComponent.textWrappingMode = TextWrappingModes.Normal;
        
        // Overflow
        textComponent.overflowMode = TextOverflowModes.Overflow;
    }
    
    /// <summary>
    /// Daktilo tarzı metin ayarla
    /// </summary>
    public void SetTypewriterText(string text)
    {
        if (textComponent != null)
        {
            textComponent.text = text;
        }
    }
    
    /// <summary>
    /// Font ayarlarını güncelle
    /// </summary>
    public void UpdateFontSettings()
    {
        SetupTypewriterStyle();
    }
}
