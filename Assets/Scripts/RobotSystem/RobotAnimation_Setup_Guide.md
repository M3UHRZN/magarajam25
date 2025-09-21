# Robot Animasyon Sistemi Kurulum Rehberi

Robot'un durumuna göre animasyon sistemi (Idle, Walk, Fall):

## 📋 Animasyon Durumları

### 1. **Idle Animation**
- **Durum**: Robot hareketsiz
- **Koşul**: `currentState == RobotState.Idle`
- **Trigger**: `Idle` animasyon hash'i

### 2. **Walk Animation** 
- **Durum**: Robot hareket halinde
- **Koşul**: `currentState == RobotState.Moving`
- **Trigger**: `Moving` animasyon hash'i

### 3. **Fall Animation**
- **Durum**: Robot düşüyor (gravity < 1)
- **Koşul**: `currentState == RobotState.Falling`
- **Trigger**: `Fall` animasyon hash'i

## 🛠️ Kurulum Adımları

### Adım 1: Animator Controller Oluşturun
1. **Project'te sağ tık → Create → Animator Controller**
2. **"RobotAnimatorController" olarak adlandırın**

### Adım 2: Animasyon State'leri Ekleyin
Animator Controller'da:

#### State'leri Oluşturun:
- **Idle State**: Robot Idle animasyonu
- **Moving State**: Robot Walk animasyonu  
- **Falling State**: Robot Fall animasyonu

#### Transition'ları Ayarlayın:
```
Any State → Idle (varsayılan)
Any State → Moving (IsMoving = true)
Any State → Falling (IsFalling = true)
```

### Adım 3: Animator Parameters
Controller'da şu parametreleri ekleyin:

#### Float Parameters:
- **Speed**: Robot'un hızı (`animator.SetFloat("Speed", currentSpeed)`)
- **Gravity**: Gravity değeri (`animator.SetFloat("Gravity", Mathf.Abs(rb.gravityScale))`)

#### Bool Parameters:
- **IsMoving**: Robot hareket halinde mi (`animator.SetBool("IsMoving", currentState == RobotState.Moving)`)
- **IsFalling**: Robot düşüyor mu (`animator.SetBool("IsFalling", currentState == RobotState.Falling)`)

### Adım 4: Robot Prefab'ını Ayarlayın
1. **Robot prefab'ını seçin**
2. **Animator component'inde**:
   - **Controller**: RobotAnimatorController'ı atayın
3. **Robot script'inde**:
   - **Animator**: Animator component'ini atayın

### Adım 5: Fall Detection Ayarları
Robot script'inde Inspector'da:

#### Fall Detection:
- **Fall Threshold**: `1.0` (gravity bu değerin altındaysa fall animasyonu)
- **Gravity Check Interval**: `0.1` (gravity kontrol aralığı)

## 🔧 Çalışma Mantığı

### Animasyon Geçişleri:
```
Idle → Moving: hasTarget = true && currentSpeed > 0.1f
Moving → Idle: hasTarget = false || currentSpeed < 0.1f
Any State → Falling: rb.gravityScale < fallThreshold (1.0)
Falling → Idle/Moving: rb.gravityScale >= fallThreshold (1.0)
```

### Gravity Kontrolü:
- **Her 0.1 saniyede** gravity değeri kontrol edilir
- **Gravity < 1.0** ise → Fall animasyonu
- **Gravity >= 1.0** ise → Normal duruma dön (Idle/Moving)

### Animasyon Parametreleri:
```csharp
// Hız parametresi
animator.SetFloat("Speed", currentSpeed);

// Hareket durumu
animator.SetBool("IsMoving", currentState == RobotState.Moving);

// Düşme durumu  
animator.SetBool("IsFalling", currentState == RobotState.Falling);

// Gravity değeri
animator.SetFloat("Gravity", Mathf.Abs(rb.gravityScale));
```

## 🎯 Test Senaryoları

### Test 1: Normal Hareket
1. Robot'u hareket ettirin
2. **Idle → Moving** geçişini kontrol edin
3. **Moving → Idle** geçişini kontrol edin

### Test 2: Fall Animasyonu
1. Robot'un gravity değerini 1'den küçük yapın
2. **Fall animasyonunun** çalıştığını kontrol edin
3. Gravity'yi normale döndürün
4. **Fall → Idle/Moving** geçişini kontrol edin

### Test 3: Chip Efektleri
1. Robot'a chip uygulayın (gravity değiştiren)
2. Animasyon geçişlerini kontrol edin
3. Chip'i kaldırın
4. Normal animasyonlara dönüşü kontrol edin

## 🔍 Troubleshooting

### Problem: Fall animasyonu çalışmıyor
**Çözüm**:
- Fall animasyonu Animator Controller'da tanımlı mı kontrol edin
- `IsFalling` parametresi doğru ayarlanmış mı kontrol edin
- Gravity threshold değerini kontrol edin (varsayılan: 1.0)

### Problem: Animasyon geçişleri yavaş
**Çözüm**:
- Transition sürelerini ayarlayın
- Has Exit Time ayarlarını kontrol edin
- Transition Duration değerlerini azaltın

### Problem: Gravity kontrolü çalışmıyor
**Çözüm**:
- Robot'un Rigidbody2D component'i var mı kontrol edin
- Gravity Check Interval değerini kontrol edin
- Console'da debug mesajları var mı bakın

## 📊 Debug Bilgileri

Console'da şu mesajları göreceksiniz:
```
🤖 Robot 0: Gravity 0.5 < 1 - Entering Fall state
🤖 Robot 0: Gravity 1.2 >= 1 - Exiting Fall state
```

Bu sistem robot'unuzun durumuna göre otomatik animasyon geçişleri yapacak! 🚀
