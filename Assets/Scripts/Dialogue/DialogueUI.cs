using UnityEngine;
using UnityEngine.UI;
using TMPro;
using DG.Tweening;
using System.Collections;

/// <summary>
/// Diyalog UI yöneticisi - çift baloncuk + ses desteği
/// Sim: Arka baloncuk, Elior: Ön baloncuk
/// </summary>
public class DialogueUI : MonoBehaviour
{
    [Header("Balloon Panels")]
    [SerializeField] private GameObject frontBalloonPanel; // Elior için (önde)
    [SerializeField] private GameObject backBalloonPanel;  // Sim için (arkada)
    
    [Header("Front Balloon Elements (Elior)")]
    [SerializeField] private TextMeshProUGUI frontSpeakerName;
    [SerializeField] private TextMeshProUGUI frontDialogueText;
    [SerializeField] private Image frontSpeakerIcon;
    
    [Header("Back Balloon Elements (Sim)")]
    [SerializeField] private TextMeshProUGUI backSpeakerName;
    [SerializeField] private TextMeshProUGUI backDialogueText;
    [SerializeField] private Image backSpeakerIcon;
    
    [Header("Speaker Settings")]
    [SerializeField] private DialogueSpeakerData[] speakerData;
    
    [Header("Position Settings")]
    [SerializeField] private Vector3 frontBalloonOffset = new Vector3(2f, 1f, 0); // Elior için
    [SerializeField] private Vector3 backBalloonOffset = new Vector3(-2f, 1f, 0); // Sim için
    
    [Header("Animation Settings")]
    [SerializeField] private float fadeInDuration = 0.3f;
    [SerializeField] private float fadeOutDuration = 0.2f;
    [SerializeField] private bool useBalloonAnimation = true;
    [SerializeField] private float balloonBounce = 0.1f;
    
    [Header("Typewriter Effect")]
    [SerializeField] private float typewriterSpeed = 0.05f;
    [SerializeField] private bool useTypewriterEffect = true;
    
    [Header("Audio")]
    [SerializeField] private AudioSource audioSource;
    
    // Components
    private Canvas canvas;
    private RectTransform frontBalloonRect;
    private RectTransform backBalloonRect;
    private CanvasGroup frontCanvasGroup;
    private CanvasGroup backCanvasGroup;
    private Camera mainCamera;
    
    // State
    private bool isBalloonOpen = false;
    private Vector3 playerPosition;
    private GameObject currentBalloon;
    private TextMeshProUGUI currentDialogueText;
    private Coroutine typewriterCoroutine;
    private Tween balloonTween;
    
    #region Unity Lifecycle
    
    private void Awake()
    {
        SetupComponents();
        SetupUI();
    }
    
    private void Start()
    {
        // Başlangıçta tüm balonları gizle
        ForceHideAllBalloons();
    }
    
    private void LateUpdate()
    {
        // Aktif baloncuğu player pozisyonunu takip ettir
        if (isBalloonOpen && currentBalloon != null && currentBalloon.activeInHierarchy)
        {
            UpdateBalloonPosition();
        }
    }
    
    private void OnDestroy()
    {
        // Coroutine ve Tween'leri temizle
        if (typewriterCoroutine != null)
        {
            StopCoroutine(typewriterCoroutine);
        }
        balloonTween?.Kill();
    }
    
    #endregion
    
    #region Setup
    
    private void SetupComponents()
    {
        // Canvas ve Camera referansları
        canvas = GetComponentInParent<Canvas>();
        mainCamera = Camera.main;
        if (mainCamera == null)
        {
            mainCamera = FindFirstObjectByType<Camera>();
        }
        
        // AudioSource
        if (audioSource == null)
        {
            audioSource = GetComponent<AudioSource>();
            if (audioSource == null)
            {
                audioSource = gameObject.AddComponent<AudioSource>();
            }
        }
        
        // CanvasGroup'ları ekle
        if (frontBalloonPanel != null)
        {
            frontCanvasGroup = frontBalloonPanel.GetComponent<CanvasGroup>();
            if (frontCanvasGroup == null)
            {
                frontCanvasGroup = frontBalloonPanel.AddComponent<CanvasGroup>();
            }
            frontBalloonRect = frontBalloonPanel.GetComponent<RectTransform>();
        }
        
        if (backBalloonPanel != null)
        {
            backCanvasGroup = backBalloonPanel.GetComponent<CanvasGroup>();
            if (backCanvasGroup == null)
            {
                backCanvasGroup = backBalloonPanel.AddComponent<CanvasGroup>();
            }
            backBalloonRect = backBalloonPanel.GetComponent<RectTransform>();
        }
    }
    
    private void SetupUI()
    {
        Debug.Log("🔧 DialogueUI: SetupUI called");
        
        if (frontBalloonPanel != null)
        {
            frontBalloonPanel.SetActive(false);
            Debug.Log("🔧 DialogueUI: Front balloon panel deactivated");
        }
        else
        {
            Debug.LogWarning("🔧 DialogueUI: Front balloon panel is NULL!");
        }
        
        if (backBalloonPanel != null)
        {
            backBalloonPanel.SetActive(false);
            Debug.Log("🔧 DialogueUI: Back balloon panel deactivated");
        }
        else
        {
            Debug.LogWarning("🔧 DialogueUI: Back balloon panel is NULL!");
        }
    }
    
    /// <summary>
    /// Tüm balonları zorla gizle
    /// </summary>
    private void ForceHideAllBalloons()
    {
        Debug.Log("🔧 DialogueUI: Force hiding all balloons");
        
        if (frontBalloonPanel != null)
        {
            frontBalloonPanel.SetActive(false);
            if (frontCanvasGroup != null)
            {
                frontCanvasGroup.alpha = 0f;
            }
        }
        
        if (backBalloonPanel != null)
        {
            backBalloonPanel.SetActive(false);
            if (backCanvasGroup != null)
            {
                backCanvasGroup.alpha = 0f;
            }
        }
        
        isBalloonOpen = false;
        currentBalloon = null;
    }
    
    #endregion
    
    #region Public Interface
    
    /// <summary>
    /// Diyalogu göster - konuşmacıya göre doğru baloncuğu seç
    /// </summary>
    public void ShowDialogue(DialogueLine dialogueLine)
    {
        if (dialogueLine == null) return;
        
        Debug.Log($"🔧 DialogueUI: ShowDialogue called for {dialogueLine.speaker}");
        
        // Önce mevcut baloncuğu gizle
        HideDialogue();
        
        // Konuşmacıya göre baloncuk seç
        SelectBalloonForSpeaker(dialogueLine.speaker, dialogueLine.balloonPosition);
        
        if (currentBalloon == null) 
        {
            Debug.LogError("🔧 DialogueUI: No balloon selected!");
            return;
        }
        
        isBalloonOpen = true;
        
        // Panel'i aktif et
        currentBalloon.SetActive(true);
        Debug.Log($"🔧 DialogueUI: {currentBalloon.name} activated");
        
        // Konuşmacı verilerini ayarla
        SetSpeakerData(dialogueLine.speaker);
        
        // Metni ayarla (daktilo efekti ile)
        SetDialogueText(dialogueLine);
        
        // Ses efektini çal
        PlayVoiceClip(dialogueLine);
        
        // Fade in animasyonu - güvenlik kontrolleri ile
        CanvasGroup canvasGroup = GetCurrentCanvasGroup();
        if (canvasGroup != null && canvasGroup.gameObject != null)
        {
            canvasGroup.alpha = 0f;
            canvasGroup.DOFade(1f, fadeInDuration);
        }
        
        // Baloncuk animasyonu
        if (useBalloonAnimation)
        {
            StartBalloonAnimation();
        }
        
        Debug.Log($"🔧 DialogueUI: Showing dialogue - {dialogueLine.speaker}: {dialogueLine.text}");
    }
    
    /// <summary>
    /// Diyalogu gizle
    /// </summary>
    public void HideDialogue()
    {
        if (!isBalloonOpen) return;
        
        Debug.Log("🔧 DialogueUI: HideDialogue called");
        
        isBalloonOpen = false;
        
        // Animasyonları durdur
        StopBalloonAnimation();
        if (typewriterCoroutine != null)
        {
            StopCoroutine(typewriterCoroutine);
        }
        
        // Aktif baloncuğu gizle - güvenlik kontrolleri ile
        if (currentBalloon != null)
        {
            CanvasGroup canvasGroup = GetCurrentCanvasGroup();
            if (canvasGroup != null && canvasGroup.gameObject != null)
            {
                // Mevcut baloncuğu referans olarak sakla
                GameObject balloonToHide = currentBalloon;
                
                canvasGroup.DOFade(0f, fadeOutDuration)
                    .OnComplete(() => {
                        // Güvenlik kontrolü - obje hala var mı?
                        if (balloonToHide != null)
                        {
                            balloonToHide.SetActive(false);
                            Debug.Log($"🔧 DialogueUI: {balloonToHide.name} deactivated");
                        }
                    });
            }
            else
            {
                currentBalloon.SetActive(false);
            }
        }
        
        // Her iki baloncuğu da kapat (güvenlik için)
        if (frontBalloonPanel != null) frontBalloonPanel.SetActive(false);
        if (backBalloonPanel != null) backBalloonPanel.SetActive(false);
        
        currentBalloon = null;
    }
    
    /// <summary>
    /// Player pozisyonunu ayarla
    /// </summary>
    public void SetPlayerPosition(Vector3 worldPos)
    {
        playerPosition = worldPos;
        UpdateBalloonPosition();
    }
    
    /// <summary>
    /// Baloncuk açık mı?
    /// </summary>
    public bool IsBalloonOpen()
    {
        return isBalloonOpen;
    }
    
    #endregion
    
    #region Private Methods
    
    /// <summary>
    /// Konuşmacıya göre doğru baloncuğu seç
    /// </summary>
    private void SelectBalloonForSpeaker(DialogueSpeaker speaker, BalloonPosition position)
    {
        Debug.Log($"🔧 DialogueUI: Selecting balloon for {speaker}, position: {position}");
        
        // Pozisyon ayarına göre baloncuk seç
        if (position == BalloonPosition.Front)
        {
            currentBalloon = frontBalloonPanel;
            currentDialogueText = frontDialogueText;
            Debug.Log("🔧 DialogueUI: Selected FRONT balloon (manual)");
        }
        else if (position == BalloonPosition.Back)
        {
            currentBalloon = backBalloonPanel;
            currentDialogueText = backDialogueText;
            Debug.Log("🔧 DialogueUI: Selected BACK balloon (manual)");
        }
        else // Auto
        {
            // Konuşmacıya göre otomatik seçim
            switch (speaker)
            {
                case DialogueSpeaker.Elior:
                    currentBalloon = frontBalloonPanel; // Elior önde
                    currentDialogueText = frontDialogueText;
                    Debug.Log("🔧 DialogueUI: Selected FRONT balloon for Elior");
                    break;
                case DialogueSpeaker.Sim:
                    currentBalloon = backBalloonPanel; // Sim arkada
                    currentDialogueText = backDialogueText;
                    Debug.Log("🔧 DialogueUI: Selected BACK balloon for Sim");
                    break;
                case DialogueSpeaker.Narrator:
                    currentBalloon = frontBalloonPanel; // Narrator önde
                    currentDialogueText = frontDialogueText;
                    Debug.Log("🔧 DialogueUI: Selected FRONT balloon for Narrator");
                    break;
            }
        }
    }
    
    private void SetSpeakerData(DialogueSpeaker speaker)
    {
        // Konuşmacı verilerini bul
        DialogueSpeakerData data = GetSpeakerData(speaker);
        
        if (data != null)
        {
            TextMeshProUGUI nameText = GetCurrentNameText();
            Image iconImage = GetCurrentIconImage();
            
            // İsmi ayarla
            if (nameText != null)
            {
                nameText.text = data.speakerName;
                nameText.color = data.nameColor;
            }
            
            // İkonu ayarla
            if (iconImage != null && data.speakerIcon != null)
            {
                iconImage.sprite = data.speakerIcon;
                iconImage.color = data.iconColor;
                iconImage.gameObject.SetActive(true);
            }
            else if (iconImage != null)
            {
                iconImage.gameObject.SetActive(false);
            }
        }
    }
    
    private void SetDialogueText(DialogueLine dialogueLine)
    {
        if (currentDialogueText == null) return;
        
        // Önceki coroutine'i durdur
        if (typewriterCoroutine != null)
        {
            StopCoroutine(typewriterCoroutine);
        }
        
        if (useTypewriterEffect && dialogueLine.useTypewriterEffect)
        {
            typewriterCoroutine = StartCoroutine(TypewriterEffect(dialogueLine.text));
        }
        else
        {
            currentDialogueText.text = dialogueLine.text;
        }
    }
    
    private void PlayVoiceClip(DialogueLine dialogueLine)
    {
        if (audioSource != null && dialogueLine.voiceClip != null)
        {
            audioSource.volume = dialogueLine.volume;
            audioSource.PlayOneShot(dialogueLine.voiceClip);
            Debug.Log($"🔧 DialogueUI: Playing voice clip for {dialogueLine.speaker}");
        }
    }
    
    private void UpdateBalloonPosition()
    {
        if (currentBalloon == null || canvas == null || mainCamera == null) return;
        
        RectTransform currentRect = currentBalloon.GetComponent<RectTransform>();
        if (currentRect == null) return;
        
        // Offset'i belirle
        Vector3 offset = Vector3.zero;
        if (currentBalloon == frontBalloonPanel)
        {
            offset = frontBalloonOffset;
        }
        else if (currentBalloon == backBalloonPanel)
        {
            offset = backBalloonOffset;
        }
        
        // World pozisyonunu hesapla
        Vector3 worldPosition = playerPosition + offset;
        
        // World pozisyonunu screen pozisyonuna çevir
        Vector3 screenPosition = mainCamera.WorldToScreenPoint(worldPosition);
        
        // Screen pozisyonunu canvas pozisyonuna çevir
        Vector2 canvasPosition;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            canvas.transform as RectTransform,
            screenPosition,
            canvas.worldCamera,
            out canvasPosition
        );
        
        // Baloncuğun pozisyonunu ayarla
        currentRect.anchoredPosition = canvasPosition;
    }
    
    private DialogueSpeakerData GetSpeakerData(DialogueSpeaker speaker)
    {
        if (speakerData == null) return null;
        
        foreach (DialogueSpeakerData data in speakerData)
        {
            if (data.speaker == speaker)
            {
                return data;
            }
        }
        
        return null;
    }
    
    private CanvasGroup GetCurrentCanvasGroup()
    {
        if (currentBalloon == frontBalloonPanel) return frontCanvasGroup;
        if (currentBalloon == backBalloonPanel) return backCanvasGroup;
        return null;
    }
    
    private TextMeshProUGUI GetCurrentNameText()
    {
        if (currentBalloon == frontBalloonPanel) return frontSpeakerName;
        if (currentBalloon == backBalloonPanel) return backSpeakerName;
        return null;
    }
    
    private Image GetCurrentIconImage()
    {
        if (currentBalloon == frontBalloonPanel) return frontSpeakerIcon;
        if (currentBalloon == backBalloonPanel) return backSpeakerIcon;
        return null;
    }
    
    private void StartBalloonAnimation()
    {
        if (currentBalloon == null) return;
        
        RectTransform currentRect = currentBalloon.GetComponent<RectTransform>();
        if (currentRect == null) return;
        
        // Mevcut animasyonu durdur
        StopBalloonAnimation();
        
        // Hafif zıplama animasyonu
        Vector3 originalScale = Vector3.one;
        currentRect.localScale = originalScale;
        
        balloonTween = currentRect
            .DOScale(originalScale * (1f + balloonBounce), 0.5f)
            .SetEase(Ease.InOutSine)
            .SetLoops(-1, LoopType.Yoyo);
    }
    
    private void StopBalloonAnimation()
    {
        if (balloonTween != null)
        {
            balloonTween.Kill();
            balloonTween = null;
        }
        
        // Orijinal scale'e getir
        if (currentBalloon != null)
        {
            RectTransform currentRect = currentBalloon.GetComponent<RectTransform>();
            if (currentRect != null)
            {
                currentRect.localScale = Vector3.one;
            }
        }
    }
    
    /// <summary>
    /// Daktilo efekti - yazıyı harf harf göster
    /// </summary>
    private IEnumerator TypewriterEffect(string fullText)
    {
        if (currentDialogueText == null) yield break;
        
        currentDialogueText.text = "";
        
        for (int i = 0; i <= fullText.Length; i++)
        {
            currentDialogueText.text = fullText.Substring(0, i);
            yield return new WaitForSeconds(typewriterSpeed);
        }
        
        typewriterCoroutine = null;
    }
    
    #endregion
}

/// <summary>
/// Konuşmacı veri yapısı
/// </summary>
[System.Serializable]
public class DialogueSpeakerData
{
    [Header("Speaker Info")]
    public DialogueSpeaker speaker;
    public string speakerName;
    
    [Header("Visual Settings")]
    public Sprite speakerIcon;
    public Color nameColor = Color.white;
    public Color iconColor = Color.white;
}
