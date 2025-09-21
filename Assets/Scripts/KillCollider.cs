using UnityEngine;

/// <summary>
/// Kill Collider - Player veya Robot'ları öldüren trigger collider
/// Player ölürse scene restart, Robot ölürse envanterden silinir
/// </summary>
public class KillCollider : MonoBehaviour
{
    [Header("Kill Settings")]
    [SerializeField] private bool killPlayer = true;
    [SerializeField] private bool killRobots = true;
    [SerializeField] private LayerMask playerLayerMask = 1;
    [SerializeField] private LayerMask robotLayerMask = 1;
    
    [Header("Debug")]
    [SerializeField] private bool showDebug = true;
    
    [Header("Audio")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip playerDeathSound;
    [SerializeField] private AudioClip robotDeathSound;
    
    private void Start()
    {
        // Collider'ın trigger olmasını sağla
        Collider2D collider = GetComponent<Collider2D>();
        if (collider != null)
        {
            collider.isTrigger = true;
        }
        else
        {
            Debug.LogError($"❌ KillCollider {name}: No Collider2D found! Please add a Collider2D component.");
        }
        
        // AudioSource'u bul
        if (audioSource == null)
        {
            audioSource = GetComponent<AudioSource>();
            if (audioSource == null)
            {
                // Player'ın AudioSource'unu kullan
                PlayerController playerController = FindFirstObjectByType<PlayerController>();
                if (playerController != null)
                {
                    audioSource = playerController.GetComponent<AudioSource>();
                }
            }
        }
        
        Debug.Log($"💀 KillCollider {name} initialized - Player: {killPlayer}, Robots: {killRobots}");
    }
    
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (showDebug)
        {
            Debug.Log($"💀 KillCollider {name}: Trigger entered by {other.name} on layer {other.gameObject.layer}");
        }
        
        // Player kontrolü
        if (killPlayer && IsPlayer(other))
        {
            KillPlayer(other.gameObject);
            return;
        }
        
        // Robot kontrolü
        if (killRobots && IsRobot(other))
        {
            KillRobot(other.gameObject);
            return;
        }
    }
    
    /// <summary>
    /// Bu obje player mı?
    /// </summary>
    private bool IsPlayer(Collider2D other)
    {
        // Layer kontrolü
        if ((playerLayerMask.value & (1 << other.gameObject.layer)) == 0)
            return false;
        
        // Player tag'i veya PlayerController component'i kontrolü
        return other.CompareTag("Player") || other.GetComponent<PlayerController>() != null;
    }
    
    /// <summary>
    /// Bu obje robot mu?
    /// </summary>
    private bool IsRobot(Collider2D other)
    {
        // Layer kontrolü
        if ((robotLayerMask.value & (1 << other.gameObject.layer)) == 0)
            return false;
        
        // Robot component'i kontrolü
        return other.GetComponent<Robot>() != null;
    }
    
    /// <summary>
    /// Player'ı öldür
    /// </summary>
    private void KillPlayer(GameObject player)
    {
        Debug.Log($"💀 Player killed by {name}!");
        
        // Player ölüm sesi çal (SetActive'den önce)
        PlayDeathSound(playerDeathSound);
        
        // Restart UI'ı göster (PlayerController'dan çağır)
        PlayerController playerController = player.GetComponent<PlayerController>();
        if (playerController != null)
        {
            playerController.ShowRestartUI();
        }
        else
        {
            // Fallback: Direkt scene restart
            Debug.Log("⚠️ PlayerController not found, restarting scene directly...");
            RestartScene();
        }
        
        // Player'ı devre dışı bırak (ses çaldıktan sonra)
        player.SetActive(false);
    }
    
    /// <summary>
    /// Robot'u öldür
    /// </summary>
    private void KillRobot(GameObject robot)
    {
        Robot robotComponent = robot.GetComponent<Robot>();
        if (robotComponent == null)
        {
            Debug.LogError($"❌ Robot component not found on {robot.name}!");
            return;
        }
        
        Debug.Log($"💀 Robot {robot.name} killed by {name}!");
        
        // Robot ölüm sesi çal
        PlayDeathSound(robotDeathSound);
        
        // Robot'u envanterden sil
        RobotManager robotManager = FindFirstObjectByType<RobotManager>();
        if (robotManager != null)
        {
            robotManager.RemoveRobotFromInventory(robotComponent);
        }
        else
        {
            Debug.LogError("❌ RobotManager not found!");
        }
        
        // Robot'u SetActive(false) yap (R tuşu ile çekme mantığı)
        robot.SetActive(false);
    }
    
    /// <summary>
    /// Ölüm sesini çal
    /// </summary>
    private void PlayDeathSound(AudioClip clip)
    {
        if (audioSource != null && clip != null)
        {
            audioSource.PlayOneShot(clip);
        }
    }
    
    /// <summary>
    /// Scene'i yeniden başlat
    /// </summary>
    private void RestartScene()
    {
        Debug.Log("🔄 Restarting scene...");
        UnityEngine.SceneManagement.SceneManager.LoadScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene().name);
    }
    
    private void OnDrawGizmosSelected()
    {
        // Kill collider'ın görselleştirilmesi
        Gizmos.color = Color.red;
        Gizmos.DrawWireCube(transform.position, transform.localScale);
        
        // Kill ayarlarını göster
        Vector3 labelPos = transform.position + Vector3.up * 1f;
        #if UNITY_EDITOR
        string label = $"Kill: P={killPlayer}, R={killRobots}";
        UnityEditor.Handles.Label(labelPos, label);
        #endif
    }
}
