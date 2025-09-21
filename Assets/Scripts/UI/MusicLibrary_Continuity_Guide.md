# MusicLibrary Müzik Continuity Rehberi

## Genel Bakış
MusicLibrary artık seviye müziklerinin sahne geçişlerinde başa sarmamasını sağlar. Müzikler kesintisiz devam eder ve oyuncu deneyimi daha akıcı hale gelir.

## Yeni Özellikler

### 1. Müzik Continuity Ayarları
```csharp
[Header("Level Music Continuity")]
public bool continueLevelMusicAcrossScenes = true; // Seviye müziklerini sahne geçişlerinde devam ettir
public bool continueLoadingMusicAcrossScenes = false; // Yükleme müziklerini sahne geçişlerinde devam ettir
```

### 2. Müzik Türü Takibi
- `isPlayingLevelMusic` - Seviye müziği çalıyor mu?
- `isPlayingLoadingMusic` - Yükleme müziği çalıyor mu?
- `lastLevelMusicName` - Son çalan seviye müziği adı
- `lastLoadingMusicName` - Son çalan yükleme müziği adı

## Nasıl Çalışır?

### Seviye Müziği Continuity
1. **İlk Seviye**: Seviye müziği başlar
2. **Sahne Geçişi**: Aynı seviye müziği çalıyorsa devam eder
3. **Farklı Seviye**: Yeni seviye müziği başlar

### Örnek Senaryo
```
Seviye 1 → Seviye 2 → Seviye 3
   ↓           ↓           ↓
Müzik 1    Müzik 1    Müzik 2
(başlar)   (devam)    (başlar)
```

## Kullanım

### Inspector'da Ayarlama
1. MusicLibrary GameObject'ini seçin
2. **Level Music Continuity** bölümünde:
   - `Continue Level Music Across Scenes`: ✅ (önerilen)
   - `Continue Loading Music Across Scenes`: ❌ (opsiyonel)

### Kod ile Ayarlama
```csharp
// Müzik continuity ayarlarını güncelle
MusicLibrary.Instance.SetMusicContinuity(true, false);
```

### Durum Kontrolü
```csharp
// Müzik devam ediyor mu?
bool isContinuing = MusicLibrary.Instance.IsMusicContinuing();

// Detaylı müzik türü bilgisi
string musicInfo = MusicLibrary.Instance.GetCurrentMusicTypeDetailed();
// Örnek: "Seviye Müziği (Devam Ediyor)"
```

## Debug Mesajları

### Console Çıktıları
- `🎵 Seviye müziği çalıyor: Level1_Music`
- `🎵 Seviye müziği devam ediyor: Level1_Music`
- `🎵 Müzik durumu: Seviye Müziği (Devam Ediyor)`

### Müzik Türü Kontrolü
```csharp
// Hangi tür müzik çalıyor?
string musicType = MusicLibrary.Instance.GetCurrentMusicType();
// "Ana Müzik", "Seviye Müziği", "Yükleme Müziği", "Bilinmeyen"
```

## Entegrasyon

### LevelCompleteTrigger ile
- Seviye tamamlandığında müzik otomatik olarak devam eder
- Debug mesajları ile müzik durumu takip edilir

### PlayPanelController ile
- Menüden seviye seçildiğinde müzik continuity kontrol edilir
- Aynı seviye müziği çalıyorsa devam eder

## Ayarlar

### Önerilen Ayarlar
```csharp
continueLevelMusicAcrossScenes = true;  // Seviye müzikleri devam etsin
continueLoadingMusicAcrossScenes = false; // Yükleme müzikleri başa sarsın
```

### Performans Notları
- Müzik continuity hafif bir performans etkisi yaratır
- Sadece gerekli durumlarda aktif edin
- Debug mesajları production'da kapatılabilir

## Sorun Giderme

### Müzik Başa Sarıyor
1. `continueLevelMusicAcrossScenes` true olduğunu kontrol edin
2. Aynı müzik dosyasının çalındığını kontrol edin
3. MusicLibrary'nin DontDestroyOnLoad olduğunu kontrol edin

### Müzik Çalmıyor
1. AudioSource'un aktif olduğunu kontrol edin
2. Müzik dosyalarının atandığını kontrol edin
3. Volume ayarlarını kontrol edin

### Debug Kontrolü
```csharp
// Müzik durumunu kontrol et
Debug.Log($"Müzik çalıyor: {MusicLibrary.Instance.isPlaying}");
Debug.Log($"Seviye müziği: {MusicLibrary.Instance.isPlayingLevelMusic}");
Debug.Log($"Müzik türü: {MusicLibrary.Instance.GetCurrentMusicTypeDetailed()}");
```

## Test Senaryoları

### Test 1: Basit Continuity
1. Seviye 1'de müzik başlatın
2. Seviye 2'ye geçin
3. Müziğin devam ettiğini kontrol edin

### Test 2: Farklı Seviye Müziği
1. Seviye 1'de müzik başlatın
2. Seviye 3'e geçin (farklı müzik)
3. Yeni müziğin başladığını kontrol edin

### Test 3: Menü Geçişi
1. Seviyede müzik çalarken menüye dönün
2. Aynı seviyeye tekrar girin
3. Müziğin devam ettiğini kontrol edin

## Gelecek Geliştirmeler

- Müzik geçiş efektleri
- Fade in/out animasyonları
- Müzik öncelik sistemi
- Dinamik müzik seçimi
