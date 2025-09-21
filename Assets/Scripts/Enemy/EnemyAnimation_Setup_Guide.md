# Düşman Animasyon Sistemi Kurulum Rehberi

Goomba benzeri düşman için animasyon sistemi:

## 🎬 Animasyon Durumları

### **Gerekli Animasyonlar:**
- **Walk** - Düşman yürüyor
- **Death** - Düşman öldü

## 🛠️ Animator Controller Kurulumu

### **1. Parameters Ekleyin:**

#### **Bool Parameters:**
```
IsWalking (Bool) - Düşman yürüyor mu?
IsDead (Bool) - Düşman öldü mü?
```

### **2. State'leri Oluşturun:**

```
Any State (Default)
├── Walk State (Default)
└── Death State
```

### **3. Transition'ları Ayarlayın:**

#### **Any State → Walk:**
- **Condition**: Yok (varsayılan)
- **Has Exit Time**: ✅ True
- **Transition Duration**: 0.25

#### **Any State → Death:**
- **Condition**: IsDead = True
- **Has Exit Time**: ❌ False
- **Transition Duration**: 0.1

## 🎮 Düşman Davranışları

### **Hareket Sistemi:**
- **Sağa-Sola Hareket**: Sürekli hareket eder
- **Duvar Tespiti**: Duvar görünce döner
- **Platform Tespiti**: Platform yoksa döner
- **Rastgele Başlangıç**: Başlangıçta rastgele yön seçer

### **Ölüm Sistemi:**
- **Player Üstüne Basma**: Düşman ölür
- **Player'a Çarpma**: Player'a zarar verir
- **Ölüm Animasyonu**: 2 saniye sonra yok olur

## ⚙️ Inspector Ayarları

### **Movement Settings:**
- **Move Speed**: `2.0` (hareket hızı)
- **Acceleration**: `10.0` (ivme)

### **Detection Settings:**
- **Wall Check Distance**: `0.5` (duvar kontrol mesafesi)
- **Ground Check Distance**: `0.8` (platform kontrol mesafesi)
- **Wall Layer Mask**: Duvar layer'ı
- **Ground Layer Mask**: Platform layer'ı

### **Detection Points:**
- **Wall Check Point**: Duvar kontrol noktası (otomatik oluşur)
- **Ground Check Point**: Platform kontrol noktası (otomatik oluşur)

## 🔧 Kurulum Adımları

### **1. Düşman Prefab'ı Oluşturun:**
1. **GameObject oluşturun**
2. **SpriteRenderer ekleyin**
3. **Rigidbody2D ekleyin** (freeze rotation = true)
4. **Collider2D ekleyin** (trigger = true)
5. **Animator ekleyin**
6. **EnemyController script'i ekleyin**

### **2. Animator Controller Ayarlayın:**
1. **Animator Controller oluşturun**
2. **Walk ve Death animasyonlarını ekleyin**
3. **Parameters ayarlayın**
4. **Transition'ları yapın**

### **3. Layer Mask'ları Ayarlayın:**
1. **Wall Layer**: Duvarlar için
2. **Ground Layer**: Platformlar için
3. **Enemy Layer**: Düşmanlar için

### **4. Tag'ları Ayarlayın:**
1. **Player**: Player objesi için
2. **Enemy**: Düşman objesi için

## 🎯 Test Senaryoları

### **Test 1: Normal Hareket**
1. Düşmanı sahaya yerleştirin
2. **Sağa-sola hareket etmeli**
3. **Walk animasyonu çalışmalı**

### **Test 2: Duvar Tespiti**
1. Düşmanı duvara yakın yerleştirin
2. **Duvar görünce dönmeli**
3. **Yön değiştirmeli**

### **Test 3: Platform Tespiti**
1. Düşmanı platform kenarına yerleştirin
2. **Platform yoksa dönmeli**
3. **Düşmemeli**

### **Test 4: Player Etkileşimi**
1. Player'ı düşmanın üstüne bırakın
2. **Düşman ölmeli**
3. **Death animasyonu çalışmalı**
4. **2 saniye sonra yok olmalı**

## 🔍 Debug Özellikleri

### **Gizmos:**
- **Sarı Çizgi**: Duvar kontrol ray'i
- **Mavi Çizgi**: Platform kontrol ray'i

### **Console Mesajları:**
```
🤖 Enemy Enemy1 started moving (1, 0, 0)
🤖 Enemy Enemy1 turned LEFT
🤖 Enemy Enemy1 detected wall: Wall
🤖 Enemy Enemy1 no ground detected - turning around
💀 Enemy Enemy1 killed!
```

## 🔧 Troubleshooting

### **Problem: Düşman hareket etmiyor**
**Çözüm**:
- Rigidbody2D component'i var mı kontrol edin
- Move Speed değeri 0'dan büyük mü kontrol edin
- Collider2D trigger olarak işaretli mi kontrol edin

### **Problem: Duvar tespiti çalışmıyor**
**Çözüm**:
- Wall Layer Mask doğru ayarlanmış mı kontrol edin
- Wall Check Distance değerini artırın
- Duvar objelerinin layer'ını kontrol edin

### **Problem: Platform tespiti çalışmıyor**
**Çözüm**:
- Ground Layer Mask doğru ayarlanmış mı kontrol edin
- Ground Check Distance değerini artırın
- Platform objelerinin layer'ını kontrol edin

### **Problem: Animasyonlar çalışmıyor**
**Çözüm**:
- Animator Controller doğru atanmış mı kontrol edin
- Parameters doğru tanımlanmış mı kontrol edin
- Animasyon dosyaları doğru import edilmiş mi kontrol edin

Bu sistem ile Mario'daki Goomba gibi basit ama etkili düşmanlar oluşturabilirsiniz! 🚀
