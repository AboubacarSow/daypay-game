<!-- PROJECT SHIELDS -->
[![Contributors][contributors-shield]][contributors-url]
[![Forks][forks-shield]][forks-url]
[![Stargazers][stars-shield]][stars-url]


<!-- BADGE LINKS -->
[contributors-shield]: https://img.shields.io/github/contributors/AboubacarSow/daypay-game.svg?style=for-the-badge
[contributors-url]: https://github.com/AboubacarSow/daypay-game/graphs/contributors
[forks-shield]: https://img.shields.io/github/forks/AboubacarSow/daypay-game.svg?style=for-the-badge
[forks-url]: https://github.com/AboubacarSow/daypay-game/network/members
[stars-shield]: https://img.shields.io/github/stars/AboubacarSow/daypay-game.svg?style=for-the-badge
[stars-url]: https://github.com/AboubacarSow/daypay-game/stargazers
---

# 💰 Day Pay – 3D TPS Soygun Oyunu

**Day Pay**, bir soyguncunun büyük bir banka soygununu planlayıp uyguladığı **3. şahıs nişancı (TPS)** türünde bir 3D aksiyon oyunudur.  
Oyuncumuz görevleri tamamlar, güvenlik sistemlerini aşar ve polis müdahalesine karşı koyar.

🎮 **Oyun Türü:** 3D Third Person Shooter  
🧠 **Tema:** Soygun, Aksiyon, Strateji  
🧍 **Ekip Boyutu:** 3 Kişi  
💻 **Motor:** Unity 2022.3 LTS  

---
# Oyun Mekanikleri Blog Diyagramı

```mermaid
graph TD;
    A[ Player Input];
    B[ Character Controller];
    C[ Shooting System];
    D[ AI System NavMesh + FSM];
    E[ Task System];
    F[ UI System];
    G[ Audio System];

    A --> B;
    B --> C;
    B --> D;
    D --> E;
    E --> F;
    F --> G;

```
## 🧩 Proje Özeti

> Gerçek zamanlı strateji, aksiyon ve görev tamamlama unsurlarını birleştiren **Day Pay**, oyunculara aksiyon ve hızlı refleksleri bir arada kullanabilecekleri dinamik bir deneyim sunar.

---

## 🕹️ Oynanış ve Konsept

- 🎥 **3. şahıs kamera sistemi**  
- 💥 **Silah ve nişan alma mekanikleri**  
- 🧍‍♂️ **NavMesh AI destekli düşmanlar ve güvenlik birimleri**  
- 🗺️ **Low-Poly şehir haritası modellemesi**  
- 🧠 **Görev ve puanlama sistemi**  
- 🔊 **Ses efektleri ve müzik entegrasyonu**

---

## ⚙️ Teknik Bilgiler

| Bileşen | Açıklama |
|----------|-----------|
| **Oyun Motoru** | Unity 2022.3 LTS |
| **Programlama Dili** | C# |
| **Modelleme Araçları** | Mixamo, Unity Asset Store |
| **Versiyon Kontrol** | Git & GitHub |
| **Platform** | Windows (PC) |

---

## 🧠 Geliştirme Süreci

1. **🎬 Ön Tasarım:** Hikaye, görev yapısı ve karakter rolleri planlandı.  
2. **🧍‍♂️ Modelleme:** Mixamo ve Asset Store kullanılarak çevre & karakterler oluşturuldu.  
3. **💻 Programlama:**  
   - Karakter hareketi ve kamera kontrolleri geliştirildi  
   - NavMesh AI düşman davranışları yazıldı  
   - Görev ve skor sistemi kuruldu  
4. **🎨 UI/UX:** Menü, görev ekranı ve sağlık göstergeleri tasarlandı  
5. **🧩 Test & Optimizasyon:** Harita, teleport ve fizik hataları giderildi  

---

 ## 🤖 NavMesh AI Kurulumu
> Kaynak: [Unity - Navigation and Pathfinding](https://docs.unity3d.com/2019.1/Documentation/Manual/nav-NavigationSystem.html)
### 1️⃣ NavMesh Surface Ekleme
1. Hierarchy’de **BankFloor (Plane)** objesini seçin  
2. **Add Component → “NavMesh Surface”** ekleyin  

### 2️⃣ Component Ayarları
- Agent Type: Humanoid  
- Collect Objects: Volume  
- Include Layers: Everything  

### 3️⃣ Bake İşlemi
1. NavMesh Surface panelinde **“Bake”** butonuna tıklayın  
2. Zemin maviye dönüyorsa, alan başarıyla oluşturulmuştur ✅

> 🔵 Mavi alan, AI karakterlerin yürünebilir bölgelerini temsil eder.
.
---

## 🧩 Literatür Taraması

Benzer projeler incelendi:

| Oyun | Benzer Özellik | Farklılık |
|------|----------------|-----------|
| **Payday 2** | Soygun temalı, çok oyunculu FPS | Day Pay tek oyunculu TPS odaklıdır |
| **GTA V (Heist Missions)** | Görev bazlı aksiyon ve strateji | Day Pay, daha sade harita ve görev sistemine sahiptir |
| **Counter-Strike** | Silah mekaniği ve AI düşman sistemi | Day Pay’de görev & hikâye entegrasyonu vardır |

---

## 📦 Kurulum 
1. Projeyi klonla
```bash
 git clone https://github.com/AboubacarSow/daypay-game.git
```
2. Proje Dizinine Gidiniz
```bash
 cd my~project
```
3. Unity (2022.3 LTS) ile aç

4. Play tuşuna bas ve oyna


## 👥 Ekip Üyeleri

| İsim | Görev | Katkı |
|------|--------|-------|
| **Aboubacar Sow** | Oyun Programcısı | Karakter kontrolü, AI sistemleri |
| **Emre Yasin Yıldan** | 3D Modelleme & Tasarım | Ortam ve karakter modellemesi |
| **Gasim Elzamzamy** | Ses & UI Tasarımı | Müzikler, menü ve ses efektleri |

---
#  Proje İsterleri
- [x] Tema ve Senaryo Raporun en üstünde detaylıca açıklandı.
- [x] İki farklı harita tasarlanarak level sistemi düşünüldü.
- [x] Unity Store'dan farklı assetler kullanılarak low-poly harita ve mekanikler oluşturulmuştur.
- [x] Finite State Machine(FSM) kullanıldı.
- [x] NavMesh kullanılarak yol bulma(Pathfinding) isteri yerine getirildi.
- [x] Oyun platformu olarak PC kullanılmıştır oyunumuz bilgisayar için uyumludur.
 

# ⭐ Eğer bu projeyi beğendiysen, bir star bırakmayı unutma!

***“Planla, soygunu yap, kaç!” – Day Pay Ekibi***
