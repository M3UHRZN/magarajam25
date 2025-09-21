using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

public class PlayPanelController : MonoBehaviour
{
    [Header("Buttons")]
    public Button primaryButton; // Başla veya Devam Et
    public TextMeshProUGUI primaryButtonText;
    public Button levelsTabButton;
    public Button backButton;

    [Header("Panels")]
    public GameObject levelsPanel;
    public Transform levelsContainer;
    public GameObject levelButtonPrefab; // TextMeshProUGUI ve Button içermeli

    [Header("Config")]
    public string firstLevelScene = "SampleScene";
    public string[] levelSceneNames; // Bölümler sekmesinde listelenecek sahneler
    
    [Header("Level Progression")]
    public bool autoRefreshOnEnable = true; // Panel açıldığında otomatik güncelle

    private void OnEnable()
    {
        RefreshPrimaryButton();
        SetupButtons();
        
        // Seviye listesini otomatik güncelle
        if (autoRefreshOnEnable && levelsPanel != null && levelsPanel.activeInHierarchy)
        {
            BuildLevelsList();
        }
    }

    private void OnDisable()
    {
        TeardownButtons();
    }

    private void SetupButtons()
    {
        if (primaryButton != null) primaryButton.onClick.AddListener(OnPrimaryClick);
        if (levelsTabButton != null) levelsTabButton.onClick.AddListener(OpenLevels);
        if (backButton != null) backButton.onClick.AddListener(ClosePanel);
    }

    private void TeardownButtons()
    {
        if (primaryButton != null) primaryButton.onClick.RemoveListener(OnPrimaryClick);
        if (levelsTabButton != null) levelsTabButton.onClick.RemoveListener(OpenLevels);
        if (backButton != null) backButton.onClick.RemoveListener(ClosePanel);
    }

    private void RefreshPrimaryButton()
    {
        bool hasSave = SaveManager.HasSave();
        if (primaryButtonText != null)
        {
            primaryButtonText.text = hasSave ? "Devam Et" : "Başla";
        }
    }

    private void OnPrimaryClick()
    {
        PlayUIButtonSound();
        bool hasSave = SaveManager.HasSave();
        if (!hasSave)
        {
            // İlk oyun – ilk sahneye git, kaydı işaretle
            SaveManager.SetHighestUnlockedLevel(1);
            LoadSceneSafe(firstLevelScene);
        }
        else
        {
            // Devam – en yüksek açılan seviyeye git
            int highest = SaveManager.GetHighestUnlockedLevel();
            int index = Mathf.Clamp(highest - 1, 0, levelSceneNames != null && levelSceneNames.Length > 0 ? levelSceneNames.Length - 1 : 0);
            string scene = (levelSceneNames != null && levelSceneNames.Length > 0) ? levelSceneNames[index] : firstLevelScene;
            LoadSceneSafe(scene);
        }
    }

    private void OpenLevels()
    {
        PlayUIButtonSound();
        if (levelsPanel != null) levelsPanel.SetActive(true);
        BuildLevelsList();
    }
    
    /// <summary>
    /// Seviye listesini manuel olarak güncelle (dışarıdan çağrılabilir)
    /// </summary>
    public void RefreshLevelsList()
    {
        if (levelsPanel != null && levelsPanel.activeInHierarchy)
        {
            BuildLevelsList();
        }
    }

    private void ClosePanel()
    {
        PlayUIButtonSound();
        gameObject.SetActive(false);
    }

    private void BuildLevelsList()
    {
        if (levelsContainer == null || levelButtonPrefab == null || levelSceneNames == null) return;

        // Clear children
        for (int i = levelsContainer.childCount - 1; i >= 0; i--)
        {
            Destroy(levelsContainer.GetChild(i).gameObject);
        }

        int highest = SaveManager.GetHighestUnlockedLevel();

        for (int i = 0; i < levelSceneNames.Length; i++)
        {
            GameObject go = Instantiate(levelButtonPrefab, levelsContainer);
            Button btn = go.GetComponent<Button>();
            TextMeshProUGUI txt = go.GetComponentInChildren<TextMeshProUGUI>();

            bool unlocked = (i + 1) <= highest;
            if (txt != null)
            {
                // Seviye durumuna göre metin ayarla
                if (unlocked)
                {
                    txt.text = $"Seviye {i + 1}";
                    txt.color = Color.white; // Açık seviyeler beyaz
                }
                else
                {
                    txt.text = $"Seviye {i + 1} (Kilitli)";
                    txt.color = Color.gray; // Kilitli seviyeler gri
                }
            }

            btn.interactable = unlocked;
            int capturedIndex = i;
            btn.onClick.AddListener(() => {
                PlayUIButtonSound();
                LoadSceneSafe(levelSceneNames[capturedIndex]);
            });
        }
    }

    private void LoadSceneSafe(string sceneName)
    {
        if (string.IsNullOrEmpty(sceneName)) return;
        
        // Seviye müziği başlat (eğer MusicLibrary varsa)
        if (MusicLibrary.Instance != null)
        {
            // Sahne adına göre seviye müziği seç
            if (sceneName.Contains("Level1") || sceneName.Contains("Seviye1"))
            {
                MusicLibrary.Instance.PlayLevelMusic(0); // Seviye 1 müziği
            }
            else if (sceneName.Contains("Level2") || sceneName.Contains("Seviye2"))
            {
                MusicLibrary.Instance.PlayLevelMusic(1); // Seviye 2 müziği
            }
            else if (sceneName.Contains("Level3") || sceneName.Contains("Seviye3"))
            {
                MusicLibrary.Instance.PlayLevelMusic(2); // Seviye 3 müziği
            }
            else
            {
                // Bilinmeyen sahne için varsayılan seviye müziği
                MusicLibrary.Instance.PlayLevelMusic(0);
            }
            
            Debug.Log($"🎵 Menüden müzik başlatıldı: {MusicLibrary.Instance.GetCurrentMusicTypeDetailed()}");
        }
        
        SceneManager.LoadScene(sceneName);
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


