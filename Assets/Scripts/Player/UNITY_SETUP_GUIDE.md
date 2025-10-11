# 🎮 Unity'de Character Setup Rehberi

## 🚨 Component Ekleme Sorunu Çözümü

### Adım 1: Yeni GameObject Oluştur
1. Hierarchy'de sağ tık → **3D Object → Capsule**
2. İsmi **"Player"** olarak değiştir

### Adım 2: Character Model Ekle
1. **Assets/ImportedAssets/Low Poly Insurgent/Prefab** klasörünü açın
2. Character prefab'ını Player objesinin altına sürükleyin
3. Character'in Position'ını (0,0,0) yapın

### Adım 3: Component'leri Ekle

#### A) Manuel Ekleme:
```
Inspector → Add Component → arama kutusuna yazın:
- "TPS" → TPSController seçin
- "Character Animation" → CharacterAnimationController seçin  
- "Player Shooting" → PlayerShooting seçin
```

#### B) Script ile Otomatik Ekleme:
1. Player objesini seçin
2. Inspector'da **Add Component**
3. **"QuickPlayerSetup"** arayın ve ekleyin
4. Inspector'da **"Setup Everything"** butonuna tıklayın

### Adım 4: Animator Controller Bağla
1. Player objesindeki **Animator** component'ini bulun
2. **Controller** alanına **PlayerAnimatorController** dosyasını sürükleyin
   - Dosya yolu: `Assets/Animations/Player/PlayerAnimatorController.controller`

### Adım 5: Ayarları Kontrol Et
1. **CharacterAnimationController** script'inde:
   - **Animator** alanının dolu olduğundan emin olun
   - **Tps Controller** alanının dolu olduğundan emin olun
   - **Player Shooting** alanının dolu olduğundan emin olun

## 🔧 Sorun Giderme

### Component Görünmüyor?
```csharp
// Unity Console'da çalıştırın:
[MenuItem("Tools/Recompile Scripts")]
static void RecompileScripts()
{
    UnityEditor.Compilation.CompilationPipeline.RequestScriptCompilation();
}
```

### Script Hataları Var?
1. **Console** penceresini açın (Window → General → Console)
2. Kırmızı hataları kontrol edin
3. Script'lerdeki syntex hatalarını düzeltin

### Animator Controller Çalışmıyor?
1. Animator Controller'da **Parameters** sekmesini kontrol edin:
   - Speed (Float)
   - IsRunning (Bool)
   - IsJumping (Bool)
   - IsGrounded (Bool)
   - IsAiming (Bool)
   - IsShooting (Bool)
   - ShootTrigger (Trigger)

2. **States** sekmesinde durumları kontrol edin:
   - Idle
   - Walk  
   - Run
   - Jump

## 🎯 Test Etme

### Hareket Testi:
1. Play butonuna basın
2. WASD tuşları ile hareket edin
3. Shift ile koşun
4. Space ile zıplayın

### Animation Testi:
1. Scene view'da Character'i görün
2. Hareket ederken animasyonların değiştiğini kontrol edin
3. Console'da debug mesajlarını kontrol edin

## 🐛 Sık Karşılaşılan Hatalar

### "Animator not found"
- Character model'inin Animator component'i olduğundan emin olun
- Animator Controller'ın doğru atandığından emin olun

### "Component can't be added"
- Script'te compilation hatası var - Console'u kontrol edin
- Script ismini doğru yazdığınızdan emin olun

### "Animations not playing"
- Animator Controller'daki parameter isimleri script'teki ile aynı olmalı
- Animation clip'leri doğru state'lere atanmış olmalı

## 🎉 Başarılı Kurulum Kontrolü

Eğer her şey doğru kurulmuşsa:
- Player hareket edebilir
- Animasyonlar otomatik değişir
- Console'da debug mesajları görünür
- Inspector'da component'ler görünür