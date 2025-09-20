using UnityEngine;

/// <summary>
/// Loading scene setup scripti - Loading scene'de otomatik olarak loading işlemini başlatır
/// </summary>
public class LoadingSceneSetup : MonoBehaviour
{
    [Header("Auto Start")]
    [SerializeField] private bool autoStartLoading = true;
    [SerializeField] private float startDelay = 0.1f; // Kısa gecikme
    
    private void Start()
    {
        if (autoStartLoading)
        {
            // Kısa gecikme ile loading'i başlat
            Invoke(nameof(StartLoading), startDelay);
        }
    }
    
    /// <summary>
    /// Loading işlemini başlatır
    /// </summary>
    private void StartLoading()
    {
        if (LoadingSceneManager.Instance != null)
        {
            LoadingSceneManager.Instance.StartLoadingTargetScene();
        }
        else
        {
            Debug.LogError("🔧 LoadingSceneSetup: LoadingSceneManager bulunamadı!");
        }
    }
    
    /// <summary>
    /// Manuel olarak loading'i başlatır
    /// </summary>
    public void StartLoadingManually()
    {
        StartLoading();
    }
}
