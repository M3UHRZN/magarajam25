# Chip Slot Sprite Sistemi

Bu sistem chip slot'ları için 3 farklı sprite durumu kullanır:

## 1. ChipSlotUI.cs - Slot Sprite'ları

Aşağıdaki sprite'ları Inspector'da ayarlamanız gerekiyor:

### Temel Slot Sprite'ları:
- **chipSlotLockedSprite**: Chipsiz (Kilitli) slot sprite'ı
- **chipSlotUnlockedSprite**: Chipsiz (Kilidi Açık) slot sprite'ı

### Spesifik Chipli Slot Sprite'ları:
- **chipSlotDoubleJumpSprite**: Double Jump çipi takılmış slot sprite'ı
- **chipSlotGunEnhancementSprite**: Gun Enhancement çipi takılmış slot sprite'ı
- **chipSlotRobotJumpBoostSprite**: Robot Jump Boost çipi takılmış slot sprite'ı
- **chipSlotRobotSpeedBoostSprite**: Robot Speed Boost çipi takılmış slot sprite'ı
- **chipSlotAccessiblePlatformSprite**: Accessible Platform çipi takılmış slot sprite'ı

## 2. ChipUI.cs - Chip Sprite'ları

Aşağıdaki sprite'ları Inspector'da ayarlamanız gerekiyor:

### Chip Sprite'ları:
- **doubleJumpChipSprite**: Double Jump çip sprite'ı
- **gunEnhancementChipSprite**: Gun Enhancement çip sprite'ı
- **robotJumpBoostChipSprite**: Robot Jump Boost çip sprite'ı
- **robotSpeedBoostChipSprite**: Robot Speed Boost çip sprite'ı
- **accessiblePlatformChipSprite**: Accessible Platform çip sprite'ı

## Nasıl Çalışır:

1. **Kilitli Slot**: `chipSlotLockedSprite` gösterilir
2. **Açık Boş Slot**: `chipSlotUnlockedSprite` gösterilir
3. **Dolu Slot**: Çip türüne göre ilgili sprite gösterilir (örn: Double Jump çipi varsa `chipSlotDoubleJumpSprite`)

## Sprite Gereksinimleri:

- Chip'ler artık sadece sprite'dan oluşuyor (logo, text yok)
- Slot'lar da sprite tabanlı (renk değişikliği yok)
- Drag & drop sistemi aynı şekilde çalışıyor
- Highlight efekti hafif renk değişikliği ile sağlanıyor

## Örnek Kullanım:

1. Double Jump çipini sürükleyip boş bir slot'a bırakın
2. Slot otomatik olarak `chipSlotDoubleJumpSprite`'a değişecek
3. Çip'i çıkarırsanız slot `chipSlotUnlockedSprite`'a dönecek
4. Robot sayısı yeterli değilse slot `chipSlotLockedSprite` gösterecek
