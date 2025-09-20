using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class LoadingText : MonoBehaviour
{
    [Header("Gösterilecek Metin")]
    [SerializeField] private string gosterilecekMetin = "Yükleniyor...";

    [Header("Text Bileşeni (Canvas'ta)")]
    [SerializeField] private TextMeshProUGUI hedefText; // TextMeshPro için
    [SerializeField] private float kaymaHizi = 100f; // Piksel/sn

    private RectTransform textRect;
    private RectTransform canvasRect;
    private float baslangicX;
    private float bitisX;
    private float textGenislik;

    void Start()
    {
        if (hedefText == null)
        {
            Debug.LogError("LoadingText: Hedef Text atanmadı!");
            enabled = false;
            return;
        }

        hedefText.text = gosterilecekMetin;
        textRect = hedefText.GetComponent<RectTransform>();
        canvasRect = hedefText.canvas.GetComponent<RectTransform>();

        // Text genişliğini hesapla
        Canvas.ForceUpdateCanvases();
        textGenislik = LayoutUtility.GetPreferredWidth(textRect);

        // Başlangıç ve bitiş X pozisyonlarını ayarla
        baslangicX = -canvasRect.rect.width / 2 - textGenislik;
        bitisX = canvasRect.rect.width / 2 + textGenislik;

        // Text'i en sola yerleştir
        textRect.anchoredPosition = new Vector2(baslangicX, textRect.anchoredPosition.y);
    }

    void Update()
    {
        if (hedefText == null) return;

        Vector2 pos = textRect.anchoredPosition;
        pos.x += kaymaHizi * Time.deltaTime;

        // Eğer metin tamamen sağdan çıktıysa tekrar sola al
        if (pos.x > bitisX)
        {
            pos.x = baslangicX;
        }

        textRect.anchoredPosition = pos;
    }
}
