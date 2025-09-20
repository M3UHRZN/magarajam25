# Seviye Tamamlama ve Kayıt Sistemi Kullanım Kılavuzu

## 📋 Sistem Özeti

Bu sistem oyuncuların seviyeleri tamamlamasını, ilerlemesini kaydetmesini ve sonraki seviyeleri açmasını sağlar.

## 🔧 Oluşturulan Dosyalar

### 1. LevelEndTrigger.cs
- **Konum**: `Assets/Scripts/LevelEndTrigger.cs`
- **Amaç**: Seviye sonunda oyuncuyu yakalar ve seviye tamamlama işlemini başlatır
- **Kullanım**: Seviyenin sonuna bir GameObject ekleyin ve bu script'i ata

### 2. LevelCompleteUI.cs
- **Konum**: `Assets/Scripts/UI/LevelCompleteUI.cs`
- **Amaç**: Seviye tamamlandığında gösterilecek UI
- **Kullanım**: Ana Canvas'a ekleyin ve UI elementlerini bağlayın

### 3. SaveManager.cs (Güncellenmiş)
- **Konum**: `Assets/Scripts/Systems/SaveManager.cs`
- **Amaç**: Genişletilmiş kayıt sistemi
- **Özellikler**: Seviye tamamlama, istatistikler, hafıza kartları

### 4. LevelCompleteData.cs
- **Konum**: `Assets/Scripts/LevelCompleteData.cs`
- **Amaç**: Seviye verilerini ScriptableObject olarak saklar
- **Kullanım**: Create > Game > Level Complete Data

## 🎮 Kurulum Adımları

### Adım 1: LevelEndTrigger Kurulumu
1. Seviyenizin sonuna bir GameObject oluşturun
2. `LevelEndTrigger` script'ini ekleyin
3. Collider2D ekleyin ve "Is Trigger" işaretleyin
4. Inspector'da ayarları yapın:
   - `Current Level Index`: Bu seviyenin numarası (1, 2, 3, vs.)
   - `Next Level Scene Name`: Sonraki seviyenin sahne adı
   - `Main Menu Scene Name`: Ana menü sahne adı

### Adım 2: LevelCompleteUI Kurulumu
1. Ana Canvas'a bir GameObject oluşturun
2. `LevelCompleteUI` script'ini ekleyin
3. UI elementlerini bağlayın:
   - Panel GameObject
   - Tamamlama metni
   - Tebrik metni
   - Sonraki seviye butonu
   - Ana menü butonu
   - Tekrar oyna butonu

### Adım 3: PlayPanelController Güncellemesi
`PlayPanelController.cs` dosyasındaki `levelSceneNames` dizisini doldurun:

```csharp
public string[] levelSceneNames = {
    "Seviye1",    // İndeks 0 = Seviye 1
    "Seviye2",    // İndeks 1 = Seviye 2
    "Seviye3",    // İndeks 2 = Seviye 3
    // Daha fazla seviye ekleyebilirsiniz
};
```

## 🎯 Kullanım Senaryoları

### Senaryo 1: Basit Seviye Tamamlama
1. Oyuncu seviye sonuna gelir
2. `LevelEndTrigger` tetiklenir
3. `LevelCompleteUI` gösterilir
4. Oyuncu "Sonraki Seviye" butonuna basar
5. Sonraki seviye yüklenir

### Senaryo 2: Son Seviye Tamamlama
1. Oyuncu son seviyeyi tamamlar
2. `nextLevelSceneName` boş bırakılmış
3. "Oyun Tamamlandı!" mesajı gösterilir
4. Sadece "Ana Menü" butonu aktif

### Senaryo 3: Seviye Tekrar Oynama
1. Oyuncu "Tekrar Oyna" butonuna basar
2. Mevcut sahne yeniden yüklenir
3. Seviye sıfırlanır

## 🔧 Ayarlanabilir Özellikler

### LevelEndTrigger Ayarları
- **Current Level Index**: Seviye numarası
- **Next Level Scene Name**: Sonraki sahne
- **Show Gizmos**: Debug görünümü
- **Gizmo Color**: Debug rengi
- **Level Complete Sound**: Tamamlama sesi

### LevelCompleteUI Ayarları
- **Fade In Duration**: Giriş animasyon süresi
- **Scale Animation Duration**: Buton animasyon süresi
- **Confetti Delay**: Konfeti gecikme süresi
- **Background Overlay**: Arka plan overlay
- **Confetti Effect**: Konfeti efekti

### SaveManager Özellikleri
- Seviye tamamlama kaydı
- En iyi süre kaydı
- Yıldız sistemi
- Hafıza kartı sayısı
- Toplam oyun süresi

## 🐛 Debug ve Test

### Debug Komutları
```csharp
// Tüm kayıt anahtarlarını listele
SaveManager.DebugListAllKeys();

// Kayıtları temizle
SaveManager.ClearSave();

// Seviye tamamlandı olarak işaretle
SaveManager.SaveLevelProgress(1);
```

### Test Senaryoları
1. **İlk Oyun**: Kayıt yok, Seviye 1 açık
2. **Seviye Tamamlama**: Seviye 1 tamamlanır, Seviye 2 açılır
3. **Kayıt Yükleme**: Ana menüden "Devam Et" çalışır
4. **Seviye Listesi**: Kilitli seviyeler gösterilir

## 📝 Notlar

- Tüm script'ler DOTween kullanır (animasyonlar için)
- AudioSource otomatik olarak eklenir
- PlayerController ile entegre çalışır
- Memory Card sistemi ile entegre
- SceneManager ile sahne yükleme

## 🚀 Gelecek Özellikler

- Seviye yıldız sistemi
- En iyi süre kaydı
- Başarım sistemi
- Seviye istatistikleri
- Otomatik kayıt

## ❓ Sorun Giderme

### LevelEndTrigger Çalışmıyor
- Collider2D "Is Trigger" işaretli mi?
- Player tag'i "Player" mi?
- GameObject aktif mi?

### LevelCompleteUI Gösterilmiyor
- Canvas aktif mi?
- UI elementleri bağlı mı?
- Script doğru yerde mi?

### Kayıt Sistemi Çalışmıyor
- PlayerPrefs izinleri var mı?
- SaveManager.DebugListAllKeys() çalıştırın
- ClearSave() ile temizleyip tekrar deneyin
