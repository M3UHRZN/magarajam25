# SimplePlatform Kurulum Rehberi

## 📋 Açıklama
`SimplePlatform` scripti, robot sayısına göre çalışan basit platform sistemidir. Belirli sayıda robot üstüne çıkarsa target platform kapanır.

## 🎯 Özellikler
- ✅ **Chip mantığı YOK** - Direkt robot sayısına göre çalışır
- ✅ **Ters mantık**: Robot yokken platform açık (`SetActive(true)`)
- ✅ **Ters mantık**: Robot varken platform kapalı (`SetActive(false)`)
- ✅ Robot sayısı kontrolü (1-N robot gerekebilir)
- ✅ **Sprite değişimi**: Robot yokken yeşil, yeterli robot varken kırmızı
- ✅ Robot sayısı göstergesi (opsiyonel)

## 🛠️ Kurulum Adımları

### 1. Script'i GameObject'e Ekle
1. Platform GameObject'ini seç
2. `Add Component` → `SimplePlatform`

### 2. Inspector Ayarları

#### **Platform Settings**
- **Required Robot Count**: `1` (kaç robot gerekli)

#### **Platform Components**
- **Target Platform**: SetActive yapılacak platform GameObject'i
- **Platform Sprite**: Ana platform SpriteRenderer'ı
- **No Robot Sprite**: Robot yokken yeşil sprite
- **Enough Robot Sprite**: Yeterli robot varken kırmızı sprite
- **Robot Count Text**: Robot sayısı yazısı (TextMeshPro) - Opsiyonel

#### **Detection**
- **Detection Range**: `3f` (robot tespit mesafesi)
- **Robot Layer Mask**: Robot layer'ı

### 3. Kullanım

#### **Direkt Kullanım:**
```csharp
// SimplePlatform script'ini bul ve ayarları güncelle
SimplePlatform simplePlatform = GetComponent<SimplePlatform>();
simplePlatform.SetSettings(2); // 2 robot gerekli

// Platform durumunu kontrol et
if (simplePlatform.IsOpen())
{
    Debug.Log("Platform açık!");
}
```

## 🎮 Çalışma Mantığı

### **Başlangıç:**
- Robot sayısı yazısı gizli
- **Target platform AÇIK** (`SetActive(true)`)
- **Platform sprite YEŞİL** (robot yok)

### **Robot Yaklaştığında:**
- Robot sayısı artar (1/1, 2/2, vb.)
- **Yeterli robot varsa platform KAPANIR** (`SetActive(false)`)
- **Platform sprite KIRMIZI** (yeterli robot var)
- "🚪 Platform closed! (Robots detected: 1/1)" mesajı
- "🔴 Platform Sprite changed to RED (enough robots: 1/1)" mesajı

### **Robot Uzaklaştığında:**
- Robot sayısı azalır
- **Yetersiz robot varsa platform AÇILIR** (`SetActive(true)`)
- **Platform sprite YEŞİL** (yeterli robot yok)
- "🚪 Platform opened! (No robots detected: 0/1)" mesajı
- "🟢 Platform Sprite changed to GREEN (not enough robots: 0/1)" mesajı

## 🔧 Örnek Kullanım

### **Scene'de:**
1. **Platform GameObject** oluştur
2. **Target Platform** (SetActive yapılacak platform) oluştur
3. **SimplePlatform** script'ini ekle
4. **Referansları** assign et

### **Kod ile:**
```csharp
// Platform ayarlarını güncelle
SimplePlatform platform = GetComponent<SimplePlatform>();
platform.SetSettings(2); // 2 robot gerekli

// Platform durumunu kontrol et
if (platform.IsOpen())
{
    Debug.Log("Platform açık!");
}
```

## 🎨 Görsel Ayarlar

### **Sprite'lar:**
- **No Robot Sprite**: Yeşil/koyu yeşil (robot yokken)
- **Enough Robot Sprite**: Kırmızı/koyu kırmızı (yeterli robot varken)
- **Platform Sprite**: Ana platform SpriteRenderer'ı

### **Text:**
- **Robot Count Text**: "0/1", "1/1", "2/2" formatında (opsiyonel)
- **Position**: Platform üstünde görünür

### **Gizmos:**
- **Green Circle**: Detection range
- **Blue Cube**: Platform açık
- **Yellow Cube**: Platform kapalı
- **Cyan Cube**: Target platform aktif
- **Gray Cube**: Target platform pasif

## 🐛 Debug Mesajları

Console'da göreceksiniz:
```
🏗️ SimplePlatform initialized - Required Robots: 1, Platform: OPEN
🟢 Platform Platform1: Sprite changed to GREEN (not enough robots: 0/1)
🔴 Platform Platform1: Sprite changed to RED (enough robots: 1/1)
🚪 Platform Platform1 closed! (Robots detected: 1/1)
🟢 Platform Platform1: Sprite changed to GREEN (not enough robots: 0/1)
🚪 Platform Platform1 opened! (No robots detected: 0/1)
```

## ⚠️ Önemli Notlar

1. **Target Platform** mutlaka assign edilmeli
2. **Platform Sprite** (SpriteRenderer) mutlaka assign edilmeli
3. **No Robot Sprite** ve **Enough Robot Sprite** assign edilmeli
4. **Robot Layer Mask** doğru ayarlanmalı
5. **Detection Range** robot menzilinde olmalı
6. **Required Robot Count** mantıklı değer olmalı
7. **Chip sistemi gerekmez** - Direkt çalışır

## 🔄 AccessiblePlatform vs SimplePlatform

| Özellik | AccessiblePlatform | SimplePlatform |
|---------|-------------------|----------------|
| Karmaşıklık | Yüksek | Basit |
| Platform Hareketi | Smooth animation | SetActive only |
| Robot Hareketi | Yukarı çıkarma | Yok |
| Countdown | Var | Yok |
| Chip Sistemi | Gerekli | Gereksiz |
| Kullanım | Karmaşık platformlar | Basit platformlar |
| Performance | Düşük | Yüksek |

Bu script, basit platform ihtiyaçları için mükemmel! 🚀
