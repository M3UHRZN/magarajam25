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

    private void OnEnable()
    {
        RefreshPrimaryButton();
        SetupButtons();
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
        if (levelsPanel != null) levelsPanel.SetActive(true);
        BuildLevelsList();
    }

    private void ClosePanel()
    {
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
                txt.text = unlocked ? $"Bölüm {i + 1}" : $"Bölüm {i + 1} (Kilitli)";
            }

            btn.interactable = unlocked;
            int capturedIndex = i;
            btn.onClick.AddListener(() => LoadSceneSafe(levelSceneNames[capturedIndex]));
        }
    }

    private void LoadSceneSafe(string sceneName)
    {
        if (string.IsNullOrEmpty(sceneName)) return;
        SceneManager.LoadScene(sceneName);
    }
}


