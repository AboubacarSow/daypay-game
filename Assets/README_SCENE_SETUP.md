# Hızlı Test Sahnesi Kurulum Rehberi (DayPay TPS)

Bu dosya, proje içindeki scriptleri kullanarak hızlıca bir test sahnesi oluşturman için adım adım yönerge içerir.

1) Unity Editor -> Tools -> DayPay -> Create Test TPS Scene
   - Bu komut `Assets/Editor/AutoCreateTestScene.cs` tarafından sağlanır ve `Assets/Scenes/TestScene.unity` sahnesini oluşturur.

Ek araç: Tools -> DayPay -> Create Player Prefab
   - Bu komut `Assets/Editor/CreatePlayerPrefab.cs` tarafından sağlanır ve `Assets/Prefabs/Player.prefab` oluşturur (Capsule + CharacterController + TPSController + PlayerInputHandler + PlayerShooting + WeaponHolder + QuickPlayerSetup).

Ek araç: Tools -> DayPay -> Create Simple Animator Controller
   - Bu komut `Assets/Editor/CreateSimpleAnimatorController.cs` tarafından sağlanır ve `Assets/Animations/Player/PlayerAnimatorController.controller` ile placeholder animasyon klipleri (`Idle`, `Walk`, `Run`, `Jump`) oluşturur.

2) Sahneyi aç ve Player objesini seç
   - Hierarchy'de `Player` seçili olacak. Player üzerinde `CharacterController` ve `QuickPlayerSetup` bulunmalı.

3) Quick Setup'u çalıştır
   - Inspector'da `QuickPlayerSetup` component'ini bul.
   - Play tuşuna bastığında Start() içinde `SetupEverything()` çağrılacak ve gerekli scriptleri ekleyecek.
   - Alternatif: Inspector'da `QuickPlayerSetup` script'ini manuel çalıştırmak için Context Menu kullanabilirsin.

4) Kamera kontrolü
   - Main Camera GameObject'in Tag'i `MainCamera` olmalı.
   - `TPSCamera` component'i Main Camera üzerinde otomatik eklenmezse ekle ve `target` alanına Player'ı sürükle.

5) Test et
   - Play tuşuna bas.
   - WASD ile hareket et, Shift ile koş, Space ile zıpla. Fare ile kamerayı döndür.
   - Console'da `🎮 TPS Controller hazır!` gibi mesajlar görünmelidir.

   - Not: `AutoCreateTestScene` artık sahneye otomatik bir test hedefi ekler: `PoliceNPC` (Capsule, pozisyon: 0,1,6) — Player'ın önünde durur. Oyunu oynarken ortaya bak ve sol tık ile ateş et; `PoliceAI` stub'u hasar alırsa Console'da log göreceksin.

6) Sorun giderme
   - Kırmızı compile hataları varsa Console'u temizlemeden önce hepsini düzelt.
   - `CharacterController` yoksa Player hareket etmez.
   - Kamera Player'ı takip etmiyorsa Main Camera üzerindeki `TPSCamera`'nın `target` alanını kontrol et.


Not: Eğer yeni Unity Input System aktifleştirildiyse ve eski Input eksenleri (Horizontal/Vertical) yoksa `PlayerInputHandler` InputActions bağlamalarını kullanacak şekilde ayarlaman gerekebilir. Varsayılan testler için eski Input eksenleri genelde yeterlidir.
