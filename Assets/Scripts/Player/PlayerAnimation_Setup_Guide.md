# Karakter Animasyon Sistemi Kurulum Rehberi

Yeni karakter animasyonları: Robot Go, Robot Back, Shoot

## 🎬 Animasyon Durumları

### **Mevcut Animasyonlar (Çalışıyor):**
- ✅ **Idle** - Karakter hareketsiz
- ✅ **Run** - Karakter koşuyor
- ✅ **Jump** - Karakter zıplıyor
- ✅ **Fall** - Karakter düşüyor

### **Yeni Eklenen Animasyonlar:**
- 🆕 **Robot Go** - Robot'ları ileri gönder
- 🆕 **Robot Back** - Robot'ları geri çek
- 🆕 **Shoot** - Silah ateşle

## 🛠️ Animator Controller Kurulumu

### **1. Parameters Ekleyin:**

#### **Bool Parameters:**
```
IsGrounded (Bool) - Zemin kontrolü
IsIdle (Bool) - Idle durumu
IsRunning (Bool) - Koşma durumu
IsJumping (Bool) - Zıplama durumu
IsFalling (Bool) - Düşme durumu
IsRobotGo (Bool) - Robot Go durumu
IsRobotBack (Bool) - Robot Back durumu
IsShooting (Bool) - Silah ateşleme durumu
```

#### **Float Parameters:**
```
VelocityY (Float) - Dikey hız
Speed (Float) - Yatay hız
```

#### **Trigger Parameters:**
```
RobotGo (Trigger) - Robot Go animasyonu
RobotBack (Trigger) - Robot Back animasyonu
Shoot (Trigger) - Silah ateşleme animasyonu
```

### **2. State'leri Oluşturun:**

```
Any State (Default)
├── Idle State
├── Run State
├── Jump State
├── Fall State
├── Robot Go State
├── Robot Back State
└── Shoot State
```

### **3. Transition'ları Ayarlayın:**

#### **Any State → Robot Go:**
- **Condition**: `RobotGo` (Trigger)
- **Has Exit Time**: ❌ False
- **Transition Duration**: 0.1

#### **Any State → Robot Back:**
- **Condition**: `RobotBack` (Trigger)
- **Has Exit Time**: ❌ False
- **Transition Duration**: 0.1

#### **Any State → Shoot:**
- **Condition**: `Shoot` (Trigger)
- **Has Exit Time**: ❌ False
- **Transition Duration**: 0.1

#### **Robot Go → Idle:**
- **Condition**: Yok (timer ile otomatik)
- **Has Exit Time**: ✅ True
- **Transition Duration**: 0.25

#### **Robot Back → Idle:**
- **Condition**: Yok (timer ile otomatik)
- **Has Exit Time**: ✅ True
- **Transition Duration**: 0.25

#### **Shoot → Idle:**
- **Condition**: Yok (timer ile otomatik)
- **Has Exit Time**: ✅ True
- **Transition Duration**: 0.15

## 🎮 Tetikleme Sistemleri

### **Robot Go Animasyonu:**
- **Tetiklendiği Durum**: Focus mode'da robot'lara ileri komutu
- **Input**: Focus mode + ileri hareket
- **Süre**: 1 saniye
- **Otomatik Dönüş**: Idle

### **Robot Back Animasyonu:**
- **Tetiklendiği Durum**: R tuşuna basıldığında
- **Input**: R tuşu
- **Süre**: 1 saniye
- **Otomatik Dönüş**: Idle

### **Shoot Animasyonu:**
- **Tetiklendiği Durum**: Silah ateşlendiğinde
- **Input**: F tuşu veya sağ tık
- **Süre**: 0.5 saniye
- **Otomatik Dönüş**: Idle

## ⚙️ Animasyon Süreleri

### **Ayarlanabilir Süreler:**
```csharp
private const float ROBOT_ANIMATION_DURATION = 1f; // Robot animasyon süresi
private const float SHOOT_ANIMATION_DURATION = 0.5f; // Shoot animasyon süresi
```

### **Animasyon Öncelikleri:**
1. **Shoot** - En yüksek öncelik (0.5s)
2. **Robot Go/Back** - Orta öncelik (1s)
3. **Normal Animasyonlar** - Düşük öncelik (sürekli)

## 🔧 Debug Bilgileri

Console'da şu mesajları göreceksiniz:
```
🎬 Robot Go animation triggered
🎬 Robot Back animation triggered
🎬 Shoot animation triggered (Push/Pull)
Player state changed to: RobotGo
Player state changed to: RobotBack
Player state changed to: ShootGun
```

## 🎯 Test Senaryoları

### **Test 1: Robot Go**
1. Focus mode'a girin
2. Robot'lara ileri komut verin
3. **Robot Go animasyonu çalışmalı**
4. 1 saniye sonra **Idle'a dönmeli**

### **Test 2: Robot Back**
1. Robot'ları sahaya çıkarın
2. R tuşuna basın
3. **Robot Back animasyonu çalışmalı**
4. 1 saniye sonra **Idle'a dönmeli**

### **Test 3: Shoot**
1. F tuşuna veya sağ tıklayın
2. **Shoot animasyonu çalışmalı**
3. 0.5 saniye sonra **Idle'a dönmeli**

## 🔍 Troubleshooting

### **Problem: Animasyonlar çalışmıyor**
**Çözüm**:
- Animator Controller'da trigger'lar tanımlı mı kontrol edin
- PlayerController script'i doğru atanmış mı kontrol edin
- Input System'de action'lar doğru bağlanmış mı kontrol edin

### **Problem: Animasyon takılı kalıyor**
**Çözüm**:
- Timer sürelerini kontrol edin
- Has Exit Time ayarlarını kontrol edin
- Transition'ların doğru ayarlandığını kontrol edin

### **Problem: Input çalışmıyor**
**Çözüm**:
- Input Action Asset'i kontrol edin
- PlayerInput component'i kontrol edin
- Action map'lerin aktif olduğunu kontrol edin

Bu sistem ile karakter animasyonları kusursuz çalışacak! 🚀
