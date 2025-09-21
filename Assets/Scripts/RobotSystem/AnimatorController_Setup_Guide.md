# Robot Animator Controller Kurulum Rehberi

Idle → Walk animasyon geçişi için parametre ayarları:

## 🎬 Animator Controller Parametreleri

### **Bool Parameters:**
1. **IsMoving** - Robot hareket halinde mi?
2. **IsFalling** - Robot düşüyor mu?

### **Float Parameters:**
1. **Speed** - Robot'un hızı
2. **Gravity** - Gravity değeri

## 🔄 Transition Ayarları

### **Idle → Walk Transition:**

#### **Conditions (Koşullar):**
- **IsMoving** = **True**
- **Speed** > **0.1**

#### **Settings (Ayarlar):**
- **Has Exit Time**: ❌ **False** (Hemen geçiş yap)
- **Transition Duration**: **0.1** (Hızlı geçiş)
- **Transition Offset**: **0** (Animasyon başından başla)

#### **Interruption Source:**
- **None** veya **Current State**

### **Walk → Idle Transition:**

#### **Conditions (Koşullar):**
- **IsMoving** = **False**
- **Speed** < **0.1**

#### **Settings (Ayarlar):**
- **Has Exit Time**: ❌ **False**
- **Transition Duration**: **0.1**
- **Transition Offset**: **0**

## 🛠️ Detaylı Kurulum Adımları

### **Adım 1: Parameters Oluşturun**
1. Animator Controller'ı açın
2. **Parameters** sekmesine gidin
3. Şu parametreleri ekleyin:

```
IsMoving (Bool)
├── Default Value: False

IsFalling (Bool)  
├── Default Value: False

Speed (Float)
├── Default Value: 0

Gravity (Float)
├── Default Value: 1
```

### **Adım 2: State'leri Oluşturun**
1. **States** sekmesine gidin
2. Şu state'leri oluşturun:

```
Any State
├── Idle State (Default)
├── Moving State (Walk)
└── Falling State (Fall)
```

### **Adım 3: Transition'ları Ayarlayın**

#### **Any State → Idle:**
- **Condition**: Yok (varsayılan)
- **Has Exit Time**: ✅ True
- **Transition Duration**: 0.25

#### **Any State → Moving:**
- **Condition**: IsMoving = True
- **Has Exit Time**: ❌ False
- **Transition Duration**: 0.1

#### **Any State → Falling:**
- **Condition**: IsFalling = True
- **Has Exit Time**: ❌ False
- **Transition Duration**: 0.1

#### **Moving → Idle:**
- **Condition**: IsMoving = False
- **Has Exit Time**: ❌ False
- **Transition Duration**: 0.1

#### **Falling → Idle:**
- **Condition**: IsFalling = False
- **Has Exit Time**: ❌ False
- **Transition Duration**: 0.1

## 📋 Örnek Transition Ayarları

### **Idle → Walk Transition:**

```
Conditions:
├── IsMoving: True
└── Speed: Greater(0.1)

Settings:
├── Has Exit Time: False
├── Transition Duration: 0.1
├── Transition Offset: 0
├── Interruption Source: None
└── Ordered Interruption: True
```

### **Walk → Idle Transition:**

```
Conditions:
├── IsMoving: False
└── Speed: Less(0.1)

Settings:
├── Has Exit Time: False
├── Transition Duration: 0.1
├── Transition Offset: 0
├── Interruption Source: None
└── Ordered Interruption: True
```

## 🎯 Test Parametreleri

### **Debug İçin:**
Console'da şu değerleri göreceksiniz:
```
IsMoving: True/False
Speed: 0.00 - 3.00
IsFalling: True/False
Gravity: 1.00
```

### **Beklenen Değerler:**
- **Idle**: IsMoving = False, Speed = 0
- **Walk**: IsMoving = True, Speed > 0.1
- **Fall**: IsFalling = True

## 🔧 Troubleshooting

### **Problem: Idle'dan Walk'a geçmiyor**
**Çözüm**:
- IsMoving parametresinin True olup olmadığını kontrol edin
- Speed parametresinin 0.1'den büyük olup olmadığını kontrol edin
- Transition condition'larını kontrol edin

### **Problem: Geçiş çok yavaş**
**Çözüm**:
- Transition Duration'ı azaltın (0.05 - 0.1)
- Has Exit Time'ı False yapın

### **Problem: Animasyon takılı kalıyor**
**Çözüm**:
- Any State'ten her state'e transition ekleyin
- Transition priority'lerini ayarlayın
- Exit Time'ları kontrol edin

Bu ayarlarla Idle → Walk geçişi sorunsuz çalışacak! 🚀
