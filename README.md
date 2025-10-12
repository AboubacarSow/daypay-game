# DayPay Game - TPS Heist Oyunu

Unity ile geliştirilmekte olan üçüncü şahıs (TPS) perspektifli soygun oyunu.

## 🎮 Oyun Hakkında

DayPay, oyuncuların farklı seviyeler boyunca soygun operasyonları gerçekleştirdiği bir TPS oyunudur. StarterAssets kullanılarak modern karakter kontrolü ve UI Toolkit ile çağdaş kullanıcı arayüzü sağlanmıştır.

---

## ✅ Tamamlanan Özellikler

### 🗂️ 1. Proje Yapısı ve Organizasyon
- **DayPay** ana klasör organizasyonu kuruldu
- Modüler dosya yapısı: `Scripts/`, `Scenes/`, `UI/`, `Prefabs/`
- Temiz ve sürdürülebilir kod organizasyonu

### 🎛️ 2. GameManager Sistemi
- **Dosya:** [`Assets/DayPay/Scripts/GameManager.cs`](Assets/DayPay/Scripts/GameManager.cs)
- **Özellikler:**
  - Sahne geçişleri ve oyun akışı yönetimi
  - 3 seviye sistemi: `Level1` → `Level2` → `Level3` → `MainMenu`
  - `SceneNames` class'ı ile tip güvenli sahne yönetimi
  - `DontDestroyOnLoad` ile sahneler arası kalıcılık
  - Oyuncu pozisyon yönetimi (`PlayerStart` sistemı)

### 🖥️ 3. Modern UI Sistemi
- **Ana Menü:** [`Assets/DayPay/UI/MainMenu.uxml`](Assets/DayPay/UI/MainMenu.uxml)
- **Controller:** `MainMenuUI.cs`
- **Özellikler:**
  - UI Toolkit ile modern menü tasarımı
  - Start/Quit buton işlevselliği
  - Responsive tasarım

### 🚪 4. Teleport ve Portal Sistemi
- **Dosyalar:**
  - [`Assets/DayPay/Scripts/Teleport.cs`](Assets/DayPay/Scripts/Teleport.cs) - Level geçişleri
  - [`Assets/DayPay/Scripts/Bank.cs`](Assets/DayPay/Scripts/Bank.cs) - Banka soygunu tetikleyici
- **Özellikler:**
  - Trigger tabanlı sahne geçişleri
  - Banka soygun mekaniği
  - Portal aktifleştirme sistemi

### 🎮 5. Karakter Kontrol Sistemi
- **StarterAssets** entegrasyonu
- **Dosya:** `Player.cs`
- **Özellikler:**
  - Profesyonel TPS karakter kontrolü
  - Sahneler arası karakter kalıcılığı
  - CharacterController tabanlı hareket

---

## 📁 Proje Dosya Yapısı

```
Assets/
├── DayPay/
│   ├── Scripts/
│   │   ├── GameManager.cs      # Ana oyun yöneticisi
│   │   ├── Player.cs           # Oyuncu kontrolü
│   │   ├── Teleport.cs         # Portal sistemi
│   │   ├── Bank.cs             # Banka tetikleyici
│   │   └── MainMenuUI.cs       # Ana menü UI
│   ├── Scenes/
│   │   ├── MainMenu.unity      # Ana menü sahnesi
│   │   ├── Level1.unity        # 1. seviye
│   │   ├── Level2.unity        # 2. seviye
│   │   └── Level3.unity        # 3. seviye
│   ├── UI/
│   │   └── MainMenu.uxml       # Ana menü tasarımı
│   └── Prefabs/                # Oyun prefabları
├── StarterAssets/              # Unity Starter Assets
└── Settings/                   # Unity proje ayarları
```

---

## 🚀 Oyun Akışı

1. **Ana Menü** → Oyun başlatma/çıkış seçenekleri
2. **Level 1** → İlk soygun lokasyonu
3. **Level 2** → İkinci seviye operasyon
4. **Level 3** → Final seviyesi
5. **Ana Menü** → Oyun tamamlandığında dönüş

---

## 🛠️ Kullanılan Teknolojiler

- **Unity Engine** - Oyun motoru
- **C#** - Programlama dili
- **StarterAssets** - Karakter kontrolü
- **UI Toolkit** - Modern kullanıcı arayüzü
- **Unity Input System** - Girdi yönetimi

---

## ⚡ Gelecek Özellikler

- [ ] Silah sistemi entegrasyonu
- [ ] AI düşman sistemi
- [ ] Ses efektleri ve müzik
- [ ] Inventory ve eşya toplama
- [ ] Çoklu level tasarımı
- [ ] Performans optimizasyonları

---

## 👥 Geliştirici

**Emre** - Lead Developer

---

*Bu proje Unity 2022.3+ sürümü ile geliştirilmektedir.*

