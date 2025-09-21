# LevelCompleteTrigger Kurulum Rehberi

## Genel Bakış
`LevelCompleteTrigger` sistemi, oyuncuların seviyeleri tamamlamasını ve bir sonraki seviyeye otomatik geçiş yapmasını sağlar. Bu sistem save sistemini günceller ve menüdeki seviye listesini otomatik olarak yeniler.

## Kurulum Adımları

### 1. LevelCompleteTrigger Ekleme
1. Seviyenin sonuna bir GameObject oluşturun
2. `LevelCompleteTrigger` scriptini ekleyin
3. Bir Collider2D ekleyin (BoxCollider2D veya CircleCollider2D)
4. Collider'ı trigger olarak işaretleyin

### 2. Ayarlar

#### Temel Ayarlar
- **Current Level Index**: Mevcut seviye numarası (1'den başlar)
- **Next Level Scene Name**: Sonraki seviye sahne adı
- **Use Auto Next Level**: Otomatik sonraki seviye belirleme (önerilen: true)

#### Trigger Ayarları
- **Player Layer Mask**: Player'ın layer'ı
- **Require All Robots**: Tüm robotların gelmesini iste
- **Required Robot Count**: Gerekli robot sayısı

#### UI Ayarları
- **Show Completion UI**: Tamamlama UI'sini göster
- **Delay Before Next Level**: Sonraki seviyeye geçmeden önce bekleme süresi (saniye)

### 3. PlayPanelController Ayarları
1. StartMenu sahnesinde PlayPanelController'ı bulun
2. `levelSceneNames` dizisini doldurun:
   ```
   Index 0: "SampleScene"      (Seviye 1)
   Index 1: "MeuTestScene"     (Seviye 2)
   Index 2: "MeuTestScene 1"   (Seviye 3)
   ```

### 4. Build Settings Kontrolü
Build Settings'deki sahne sırası ile `levelSceneNames` dizisinin aynı sırada olduğundan emin olun.

## Kullanım Örnekleri

### Basit Seviye Tamamlama
```csharp
// Sadece player'ın gelmesi yeterli
LevelCompleteTrigger trigger = GetComponent<LevelCompleteTrigger>();
trigger.SetLevelSettings(1, "MeuTestScene"); // Seviye 1 -> Seviye 2
```

### Robot Gereksinimli Seviye
```csharp
// 3 robotun da gelmesi gerekiyor (deployed robots)
LevelCompleteTrigger trigger = GetComponent<LevelCompleteTrigger>();
trigger.SetLevelSettings(2, "MeuTestScene 1");
trigger.SetRobotRequirements(true, 3);
```

### Manuel Seviye Tamamlama
```csharp
// Kod ile manuel tamamlama
LevelCompleteTrigger trigger = GetComponent<LevelCompleteTrigger>();
trigger.ManualCompleteLevel();
```

## Sistem Akışı

1. **Player Trigger'a Girer**
   - Robot sayısı kontrol edilir (eğer gerekliyse)
   - Seviye tamamlanır

2. **Save Sistemi Güncellenir**
   - `SaveManager.SetHighestUnlockedLevel()` çağrılır
   - Bir sonraki seviye açılır

3. **UI Güncellenir**
   - Completion mesajı gösterilir
   - Menüdeki seviye listesi güncellenir

4. **Sonraki Seviye Yüklenir**
   - Belirtilen süre beklenir
   - Sonraki sahne yüklenir
   - Uygun müzik başlatılır

## Debug Özellikleri

### Gizmo Görselleştirme
- **Yeşil**: Trigger aktif, henüz tetiklenmemiş
- **Kırmızı**: Trigger tetiklenmiş
- **Mavi**: Trigger alanı

### Console Mesajları
- `🎯 Level X completed!` - Seviye tamamlandı
- `🎯 Loading next level: SceneName` - Sonraki seviye yükleniyor
- `🎯 Level completion blocked` - Robot sayısı yetersiz

## Sorun Giderme

### Seviye Açılmıyor
1. `levelSceneNames` dizisinin doğru doldurulduğunu kontrol edin
2. Build Settings'deki sahne sırasını kontrol edin
3. `currentLevelIndex` değerinin doğru olduğunu kontrol edin

### Sonraki Seviye Yüklenmiyor
1. `nextLevelSceneName` değerinin doğru olduğunu kontrol edin
2. Sahne adının Build Settings'de olduğunu kontrol edin
3. `useAutoNextLevel` true ise, PlayPanelController'ın bulunduğunu kontrol edin

### Robot Gereksinimi Çalışmıyor
1. `requireAllRobots` true olduğunu kontrol edin
2. `requiredRobotCount` değerinin doğru olduğunu kontrol edin
3. RobotManager'ın sahne içinde olduğunu kontrol edin

## Test Senaryoları

### Test 1: Basit Seviye Geçişi
1. Seviye 1'de LevelCompleteTrigger oluşturun
2. Player'ı trigger'a götürün
3. Seviye 2'nin açıldığını kontrol edin

### Test 2: Robot Gereksinimi
1. Seviye 2'de robot gereksinimli trigger oluşturun
2. Robotları toplayın (R tuşu ile)
3. Robotları deploy edin (Z tuşu ile)
4. Tüm robotlarla trigger'a gidin
5. Seviye 3'ün açıldığını kontrol edin

### Test 3: Menü Güncellemesi
1. Seviye tamamlayın
2. Ana menüye dönün
3. Seviyeler sekmesini açın
4. Yeni seviyenin açık olduğunu kontrol edin

## Performans Notları

- Trigger sadece bir kez tetiklenir
- Save işlemleri otomatik olarak yapılır
- UI güncellemeleri optimize edilmiştir
- Gereksiz sahne yüklemeleri önlenir
