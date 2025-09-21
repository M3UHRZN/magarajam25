# Gelişmiş Yürüme Sesi Sistemi Kurulum Rehberi

## 🎯 Özellikler

Bu yeni sistem şu özellikleri sunar:

- **Farklı Zemin Türleri**: Normal zemin ve metal zemin için farklı sesler
- **Hareket Hızına Göre Ses**: Yavaş yürüme ve hızlı koşma için farklı ses aralıkları
- **Ses Varyasyonları**: Aynı zemin türü için birden fazla ses seçeneği
- **Otomatik Zemin Tespiti**: Raycast ile zemin türünü otomatik tespit eder
- **Ses Seviyesi Kontrolü**: Hareket hızına göre ses seviyesi ayarı

## 🛠️ Kurulum Adımları

### 1. Script'i Player'a Ekle

1. Player GameObject'ini seç
2. `Add Component` → `Advanced Walking Sound Controller` ekle
3. Script otomatik olarak AudioSource component'i ekleyecek

### 2. Ses Dosyalarını Ayarla

**Inspector'da şu alanları doldur:**

- **Normal Ground Sound**: `Assets/Sounds/SFX/Normal Zemin Yürüme Sesi.wav`
- **Metal Ground Sound**: `Assets/Sounds/SFX/Metalde Yürüme Sesi1.wav` veya `Metalde Yürüme Sesi2.wav`
- **Walking Sound Variations**: Birden fazla ses dosyası ekleyebilirsin (opsiyonel)

### 3. Zemin Etiketlerini Ayarla

**Zemin GameObject'lerine tag ekle:**

- Normal zeminler için: `Ground` tag'i
- Metal zeminler için: `Metal` tag'i

### 4. PlayerController Entegrasyonu

Mevcut PlayerController'da sadece birkaç satır değişiklik yapman gerekiyor:

```csharp
// PlayerController.cs - UpdateMovementState metoduna ekle
private void UpdateMovement()
{
    // ... mevcut kod ...
    
    // Yeni yürüme sesi sistemini güncelle
    if (advancedWalkingSound != null)
    {
        advancedWalkingSound.UpdateMovementState(
            Mathf.Abs(moveInput.x) > 0.1f && isGrounded, 
            rb.linearVelocity.x
        );
    }
}
```

### 5. PlayerController'a Referans Ekle

PlayerController'ın başına şu satırı ekle:

```csharp
[Header("Advanced Walking Sound")]
[SerializeField] private AdvancedWalkingSoundController advancedWalkingSound;
```

## ⚙️ Ayarlar

### Ses Ayarları
- **Base Sound Interval**: Temel ses aralığı (0.4s)
- **Min/Max Sound Interval**: Hıza göre değişen ses aralığı
- **Volume Multiplier**: Genel ses seviyesi çarpanı
- **Pitch Variation**: Ses varyasyonu miktarı

### Zemin Tespit
- **Ground Layer Mask**: Hangi layer'ları kontrol edeceği
- **Ground Check Distance**: Zemin tespit mesafesi
- **Normal/Metal Ground Tag**: Zemin etiketleri

### Hareket Hızı
- **Walk Speed Threshold**: Yürüme hızı eşiği
- **Run Speed Threshold**: Koşma hızı eşiği

## 🎮 Kullanım

### Otomatik Kullanım
Sistem otomatik olarak çalışır:
- Player hareket ettiğinde ses çalar
- Zemin türüne göre farklı sesler kullanır
- Hareket hızına göre ses aralığı ve seviyesi ayarlanır

### Manuel Kontrol
```csharp
// Zemin türünü manuel ayarla
advancedWalkingSound.SetGroundType(AdvancedWalkingSoundController.GroundType.Metal);

// Ses seviyesini ayarla
advancedWalkingSound.SetVolume(0.8f);
```

## 🔧 Sorun Giderme

### Ses Çalmıyor
1. AudioSource component'inin ekli olduğundan emin ol
2. Ses dosyalarının doğru atandığından emin ol
3. Player'ın hareket ettiğinden emin ol
4. Zemin tespitinin çalıştığından emin ol

### Yanlış Zemin Sesi
1. Zemin GameObject'lerine doğru tag'lerin atandığından emin ol
2. Ground Check Distance'ın yeterli olduğundan emin ol
3. Layer Mask'in doğru ayarlandığından emin ol

### Ses Çok Hızlı/Yavaş
1. Sound Interval ayarlarını kontrol et
2. Speed Threshold değerlerini ayarla
3. Volume Multiplier'ı ayarla

## 📝 Notlar

- Bu sistem mevcut PlayerController'ın yürüme sesi sistemini değiştirmez, ek olarak çalışır
- İstersen eski sistemi kapatabilirsin
- Sistem performans dostudur ve gereksiz hesaplamalar yapmaz
- Debug modunda hangi sesin çaldığını görebilirsin

## 🎵 Ses Dosyaları

Mevcut ses dosyaları:
- `Normal Zemin Yürüme Sesi.wav` - Normal zeminler için
- `Metalde Yürüme Sesi1.wav` - Metal zeminler için
- `Metalde Yürüme Sesi2.wav` - Metal zemin varyasyonu

Bu dosyaları Inspector'da ilgili alanlara sürükle-bırak yaparak atayabilirsin.
