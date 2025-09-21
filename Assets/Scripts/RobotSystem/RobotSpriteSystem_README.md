# Robot Sprite Sistemi

Bu sistem robot durumları için 3 farklı sprite durumu kullanır:

## 1. RobotStatusUI.cs - Genel Robot Durumu

Tek bir UI element'inde tüm robot durumlarını gösterir:

### Robot Status Sprite'ları:
- **robotNoneSprite**: Robot Yok (hiç robot toplanmamış)
- **robotCollectedSprite**: Robot Var (Sahada Değil) - robot toplanmış ama sahaya çıkarılmamış
- **robotDeployedSprite**: Robot Sahada - robot sahaya çıkarılmış

### Nasıl Çalışır:
- **Robot Yok**: `GetTotalCollectedRobotCount() == 0`
- **Robot Var (Sahada Değil)**: `GetTotalCollectedRobotCount() > 0 && GetDeployedRobotCount() == 0`
- **Robot Sahada**: `GetDeployedRobotCount() > 0`

## 2. RobotUI.cs - Tekil Robot Durumu

Her robot için ayrı UI element'i (6 robot için 6 ayrı UI):

### Robot Sprites:
- **robotNoneSprite**: Robot Yok (bu ID'li robot henüz toplanmamış)
- **robotCollectedSprite**: Robot Var (Sahada Değil) - bu robot toplanmış ama sahada değil
- **robotDeployedSprite**: Robot Sahada - bu robot sahada

### Robot ID Sistemi:
- Robot ID 0-5 arası (6 robot)
- Robot ID'sine göre durum belirlenir
- Her RobotUI component'i farklı robotId değerine sahip olmalı

## Kullanım:

### RobotStatusUI (Tek UI):
```csharp
// Genel robot durumunu gösterir
// Örnek: "5 robot var, 3'ü sahada"
```

### RobotUI (Çoklu UI):
```csharp
// Her robot için ayrı UI
// Robot 0: Sahada
// Robot 1: Toplanmış
// Robot 2: Yok
// ...
```

## Sprite Gereksinimleri:

### RobotStatusUI için:
- **robotNoneSprite**: Boş robot slot görseli
- **robotCollectedSprite**: Robot toplanmış ama pasif görseli
- **robotDeployedSprite**: Robot aktif/sahada görseli

### RobotUI için:
- **robotNoneSprite**: Boş robot slot görseli (aynı olabilir)
- **robotCollectedSprite**: Robot toplanmış ama pasif görseli (aynı olabilir)
- **robotDeployedSprite**: Robot aktif/sahada görseli (aynı olabilir)

## Otomatik Güncellemeler:

- Robot toplandığında sprite otomatik güncellenir
- Robot sahaya çıkarıldığında sprite otomatik güncellenir
- Focus mode aktif olduğunda highlight gösterilir
- Robot sayısı değiştiğinde UI otomatik güncellenir

## Örnek Senaryo:

1. **Başlangıç**: Tüm robotlar "Robot Yok" sprite'ı gösterir
2. **Robot Toplama**: İlk robot toplandığında "Robot Var (Sahada Değil)" sprite'ı gösterir
3. **Robot Sahaya Çıkarma**: R tuşuna basıldığında "Robot Sahada" sprite'ı gösterir
4. **Robot Geri Çekme**: Robot geri çekildiğinde tekrar "Robot Var (Sahada Değil)" sprite'ı gösterir
