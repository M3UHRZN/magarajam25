# FanTrap Kurulum Rehberi

## 📋 Açıklama
`FanTrap` scripti, karekteri iten pervane trap sistemidir. Oyuncu veya robot yaklaştığında güçlü bir kuvvetle iter.

## 🎯 Özellikler
- ✅ **Pervane Animasyonu**: Sürekli dönen kanatlar
- ✅ **İtme Kuvveti**: Ayarlanabilir kuvvet ve yön
- ✅ **Menzil Kontrolü**: Belirli mesafeye kadar etkili
- ✅ **Oyuncu & Robot Desteği**: Her ikisini de itebilir
- ✅ **Görsel Efektler**: Rüzgar partikül sistemi
- ✅ **Ses Efektleri**: Pervane sesi
- ✅ **Aktif/Pasif Mod**: Açılıp kapatılabilir

## 🛠️ Kurulum Adımları

### 1. Script'i GameObject'e Ekle
1. Pervane GameObject'ini seç
2. `Add Component` → `FanTrap`

### 2. Inspector Ayarları

#### **Fan Settings**
- **Push Force**: `15f` (itme kuvveti)
- **Push Range**: `4f` (itme menzili)
- **Is Enabled**: `true` (başlangıçta aktif)
- **Push Direction**: `(1, 0)` (sağa doğru)

#### **Fan Animation**
- **Fan Blades**: Pervane kanatları Transform'u
- **Rotation Speed**: `360f` (derece/saniye)
- **Clockwise**: `true` (saat yönünde)

#### **Visual Effects**
- **Wind Effect**: Rüzgar ParticleSystem'i
- **Fan Base**: Pervane tabanı SpriteRenderer'ı
- **Active Color**: `White` (aktif renk)
- **Inactive Color**: `Gray` (pasif renk)

#### **Detection**
- **Player Layer Mask**: Oyuncu layer'ı
- **Robot Layer Mask**: Robot layer'ı
- **Affect Player**: `true` (oyuncuyu etkiler)
- **Affect Robots**: `true` (robotları etkiler)

#### **Audio**
- **Fan Audio Source**: AudioSource component'i
- **Fan Sound**: Pervane ses dosyası

### 3. GameObject Hierarchy

```
FanTrap (Ana GameObject)
├── FanBase (SpriteRenderer - Pervane tabanı)
├── FanBlades (Transform - Dönen kanatlar)
│   └── Blade1, Blade2, Blade3... (SpriteRenderer'lar)
├── WindEffect (ParticleSystem - Rüzgar efekti)
└── AudioSource (Ses)
```

## 🎮 Çalışma Mantığı

### **Başlangıç:**
- Pervane kanatları dönmeye başlar
- Pervane sesi çalar (eğer ayarlanmışsa)
- Rüzgar efekti pasif

### **Karekter Yaklaştığında:**
- Menzil içinde tespit edilir
- Güçlü kuvvetle itilir
- Rüzgar efekti aktif olur
- **" FanTrap pushed Player with force 15.0 at distance 2.5"**

### **Karekter Uzaklaştığında:**
- Menzil dışına çıkar
- İtme durur
- Rüzgar efekti pasif olur

### **Pervane Kapatıldığında:**
- Kanatlar durur
- Ses kesilir
- Rüzgar efekti durur
- İtme işlemi yapılmaz

## 🔧 Örnek Kullanım

### **Scene'de:**
1. **Fan GameObject** oluştur
2. **FanBlades** (dönen kanatlar) oluştur
3. **WindEffect** (partikül sistemi) ekle
4. **AudioSource** ekle
5. **FanTrap** script'ini ekle
6. **Referansları** assign et

### **Kod ile:**
```csharp
// Pervane'yi kontrol et
FanTrap fan = GetComponent<FanTrap>();

// Pervane'yi aç/kapat
fan.SetEnabled(true);

// Ayarları güncelle
fan.SetSettings(20f, 5f, Vector2.up); // 20 kuvvet, 5 menzil, yukarı yön

// Durum kontrolü
if (fan.IsPlayerInRange())
{
    Debug.Log("Oyuncu menzilde!");
}
```

## 🎨 Görsel Ayarlar

### **Pervane Kanatları:**
- **Fan Blades**: Dönen kanatlar Transform'u
- **Rotation Speed**: Hızlı dönme için artır (720f)
- **Clockwise**: Yön değiştirmek için false

### **Rüzgar Efekti:**
- **Wind Effect**: ParticleSystem
- **Start Speed**: 5-10 arası
- **Emission Rate**: 50-100 arası
- **Color**: Beyaz/açık mavi

### **Ses:**
- **Fan Sound**: Pervane ses dosyası
- **Volume**: 0.3-0.7 arası
- **Loop**: true (sürekli çalsın)

## 🎯 İtme Sistemi

### **Kuvvet Hesaplama:**
```csharp
// Mesafeye göre kuvvet
float distanceFactor = 1f - (distance / pushRange);
Vector2 force = pushDirection * pushForce * distanceFactor;
```

### **Örnek Değerler:**
- **Hafif İtme**: Force 5-10, Range 3
- **Orta İtme**: Force 10-15, Range 4
- **Güçlü İtme**: Force 15-25, Range 5
- **Çok Güçlü**: Force 25+, Range 6+

### **Yön Ayarları:**
- **Sağa**: `(1, 0)`
- **Sola**: `(-1, 0)`
- **Yukarı**: `(0, 1)`
- **Aşağı**: `(0, -1)`
- **Çapraz**: `(1, 1).normalized`

## 🐛 Debug Mesajları

Console'da göreceksiniz:
```
🌀 FanTrap initialized - Force: 15, Range: 4, Direction: (1.0, 0.0)
🌀 FanTrap pushed Player with force 15.0 at distance 2.5
🌀 FanTrap pushed Robot1 with force 12.3 at distance 3.2
🌀 FanTrap Fan1: enabled
🌀 FanTrap Fan1: Settings updated - Force: 20, Range: 5, Direction: (0.0, 1.0)
```

## ⚠️ Önemli Notlar

1. **Fan Blades** mutlaka assign edilmeli
2. **Push Direction** normalize edilmeli (otomatik)
3. **Layer Mask'lar** doğru ayarlanmalı
4. **Rigidbody2D** hedef objelerde olmalı
5. **ParticleSystem** opsiyonel ama güzel görünüm için önerilir

## 🎮 Kullanım Senaryoları

### **1. Platform İtme:**
- Oyuncuyu platformdan itmek
- Robotları belirli yöne yönlendirmek

### **2. Puzzle Elementi:**
- Oyuncuyu belirli yöne itmek
- Robotları doğru yöne yönlendirmek

### **3. Düşman Trap:**
- Oyuncuyu tehlikeye itmek
- Robotları engellere yönlendirmek

### **4. Dinamik Seviye:**
- Seviye tasarımında dinamik element
- Oyuncu hareketini etkilemek

## 🔄 Ayarlanabilir Parametreler

### **Inspector'da:**
- **Push Force**: İtme gücü
- **Push Range**: Etki menzili
- **Push Direction**: İtme yönü
- **Rotation Speed**: Dönme hızı
- **Clockwise**: Dönme yönü

### **Kod ile:**
```csharp
fan.SetSettings(force, range, direction);
fan.SetEnabled(true/false);
```

Bu script, oyununuza dinamik ve etkileşimli pervane trap'leri eklemek için mükemmel! 🚀
