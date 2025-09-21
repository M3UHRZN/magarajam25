# Robot Panel Kurulum Rehberi

Mevcut UI yapınıza göre robot sprite sistemi kurulumu:

## 📋 Mevcut UI Yapınız
```
RobotPanel
├── Text (Robot sayısı)
└── Horizontal Layout Group
    ├── Image 1 (Robot 0)
    ├── Image 2 (Robot 1)
    ├── Image 3 (Robot 2)
    ├── Image 4 (Robot 3)
    ├── Image 5 (Robot 4)
    └── Image 6 (Robot 5)
```

## 🛠️ Kurulum Adımları

### Adım 1: RobotPanelController Script'ini Ekleyin
1. **RobotPanel GameObject'ini seçin**
2. **Add Component → RobotPanelController** ekleyin

### Adım 2: Sprite'ları Hazırlayın
3 adet robot sprite'ı hazırlayın:
- **Robot Yok Sprite**: Boş robot slot görseli
- **Robot Var (Sahada Değil) Sprite**: Robot toplanmış ama pasif görseli
- **Robot Sahada Sprite**: Robot aktif/sahada görseli

### Adım 3: Sprite Ayarları
Project'te sprite'ları seçin ve:
- **Texture Type**: Sprite (2D and UI)
- **Pixels Per Unit**: 16 veya 32
- **Filter Mode**: Point (pixel art için)
- **Compression**: None (pixel art için)

### Adım 4: Inspector Ayarları
RobotPanelController component'inde:

#### UI References:
- **Robot Count Text**: Text component'ini sürükleyin
- **Robot Layout Group**: Horizontal Layout Group'u sürükleyin
- **Robot Images**: 6 adet Image component'ini sürükleyin

#### Robot Sprites:
- **Robot None Sprite**: Robot yok sprite'ını sürükleyin
- **Robot Collected Sprite**: Robot toplanmış sprite'ını sürükleyin
- **Robot Deployed Sprite**: Robot sahada sprite'ını sürükleyin

### Adım 5: Text Ayarları (Opsiyonel)
- **Show Robot Count**: Robot sayısını göstermek istiyorsanız ✅
- **Count Text Format**: "Robots: {0}" (varsayılan)
- **Deployed Text Format**: "Deployed: {0}" (varsayılan)

## 🔧 Otomatik Kurulum

RobotPanelController script'i otomatik olarak:
1. **UI referanslarını bulur** (Text, Layout Group, Images)
2. **Her Image'a RobotUI script'i ekler**
3. **Robot ID'lerini ayarlar** (0-5)
4. **Sprite'ları atar**

## 📱 Çalışma Mantığı

### Robot Durumları:
- **Robot Yok (robotIndex >= totalRobots)**: robotNoneSprite
- **Robot Var (Sahada Değil)**: robotCollectedSprite  
- **Robot Sahada (robotIndex < deployedRobots)**: robotDeployedSprite

### Otomatik Güncellemeler:
1. **Robot Toplama**: İlk robot toplandığında → "Robot Var" sprite'ı
2. **Robot Sahaya Çıkarma**: R tuşuna basıldığında → "Robot Sahada" sprite'ı
3. **Robot Geri Çekme**: Robot geri çekildiğinde → "Robot Var" sprite'ı
4. **Focus Mode**: Aktif olduğunda → Highlight efekti (sarı)

## 🎯 Test Etme

1. **Play'e basın**
2. **Robot toplayın** (robot spawn point'lere gidin)
3. **R tuşuna basın** (robot'ları sahaya çıkarın)
4. **Sprite'ların değiştiğini görün**

## 🔍 Troubleshooting

### Problem: Sprite'lar değişmiyor
**Çözüm**:
- RobotManager'ın sahada olduğundan emin olun
- Sprite'ların doğru yüklendiğini kontrol edin
- Console'da hata mesajları var mı bakın

### Problem: UI referansları bulunamıyor
**Çözüm**:
- Text component'inin RobotPanel altında olduğundan emin olun
- Horizontal Layout Group'un RobotPanel altında olduğundan emin olun
- 6 Image'ın Layout Group altında olduğundan emin olun

### Problem: Robot sayıları yanlış
**Çözüm**:
- RobotManager'ın doğru çalıştığını kontrol edin
- Robot toplama/sahaya çıkarma sisteminin çalıştığını test edin

## 📊 Örnek Sonuç

Kurulum tamamlandıktan sonra:
```
Text: "Robots: 3"
      "Deployed: 1"

[Robot 0: Sahada] [Robot 1: Toplanmış] [Robot 2: Toplanmış] [Robot 3: Yok] [Robot 4: Yok] [Robot 5: Yok]
```

Bu sistem mevcut UI yapınızla tam uyumlu çalışacak! 🚀
