# 💰 Day Pay - 3D TPS Soygun Oyunu


## Proje Tanıtımı

**Day Pay**, bir grup soyguncunun büyük bir banka soygununu planlayıp uyguladığı **3. şahıs nişancı (TPS)** türünde bir 3D aksiyon oyunudur.  
Oyuncular, bir ekip üyesinin rolünü üstlenerek görevleri tamamlar, güvenlik sistemlerini aşar ve polis müdahalesine karşı koyar.

Oyun, **gerçek zamanlı strateji**, **aksiyon** ve **Görev Tamnamlama** unsurlarını birleştirir.

---

## Oyun Konsepti

- **Tür:** 3D Third Person Shooter (TPS)  
- **Tema:** Soygun, Aksiyon 
- **Oynanış:** Oyuncu, belirli bir karakteri kontrol ederek çeşitli görevleri tamamlar (örneğin kasayı patlatmak, rehine kontrolü, kaçış).  
- **Hedef:** Görevi başarıyla tamamlayıp soygun bölgesinden kaçmak.

---

## Özellikler

- 🎥 **3. şahıs kamera sistemi**  
- 💥 **Silah mekanikleri ve nişan alma sistemi**  
- 🧍‍♂️ **NavMesh AI destekli düşman ve güvenlik birimleri**  
- 🗺️ **Assetlerle beraber oluşturulan Low-Poly harita modellemesi**
- 🧠 **Görev sistemi (hedef tamamlama, puanlama)**  
- 🔊 **Ses efektleri ve arka plan müziği**  

---

## Teknik Bilgiler

|       Bileşen         |      Açıklama         |
|-----------------------|-----------------------|
| **Oyun Motoru**       |  *Unity 2022.3 LTS*   | 
| **Programlama Dili**  |   C#                  |
| **Modelleme Araçları**|   Asset Store, Mixamo |
| **Versiyon Kontrol**  |   Git & GitHub        |
| **Ekip Boyutu**       |   3 Kişi              |
| **Platform**          |   Windows (PC)        |

---

## ⚙️ Geliştirme Süreci

1. **Ön Tasarım (Konsept Aşaması):**  Oyun Hikayesi, karakter rolleri ve görev yapısı belirlendi.  
2. **Modelleme:** Mixamo ve Hazır assetler kullanılarak karakterler, ortamlar ve araç modelleri oluşturuldu.  
3. **Programlama:**  
   - Karakter hareketi ve kamera kontrolleri geliştirildi.  
   - NavMesh AI düşman davranışları yazıldı.  
   - Görev sistemi ve skor mekanikleri eklendi.  
4. **UI/UX:** Menü, görev ekranı ve sağlık göstergeleri tasarlandı.  
5. **Test & Optimizasyon:**  Oyun içi hata (Harita,karakter,teleport) düzeltmeleri yapıldı.  

---

### 🤖 NavMesh AI Kurulumu

#### Adım 1: NavMesh Surface Ekleme
1. Hierarchy'de **BankFloor (Plane)** objesini seçin
2. Inspector → **Add Component** butonuna tıklayın
3. Arama kutusuna **"NavMesh"** yazın
4. **"NavMesh Surface"** component'ini seçin

#### Adım 2: Component Ayarları
NavMesh Surface component'inde şu ayarları yapın:
- **Agent Type:** Humanoid
- **Collect Objects:** Volume (varsayılan)
- **Include Layers:** Everything (varsayılan)

#### Adım 3: Bake İşlemi
1. NavMesh Surface component'inde **"Bake"** butonuna tıklayın
2. Console'da warning'ler gelebilir (normal)
3. Scene view'da zemin **mavi renge** dönmelidir ✅

> **Not:** Mavi alan, AI karakterlerin hareket edebileceği yürünebilir bölgeleri gösterir.

---

##  Ekip Üyeleri

|           İsim        |           Görev         |                 Katkı           |
|-----------------------|-------------------------|---------------------------------|
| **Aboubacar Sow**     | Oyun Programcısı        | Karakter kontrolü, AI sistemleri|
| **Emre Yasin Yıldan** | 3D Modelleme & Tasarım  | Ortam ve karakter modelleri     |
| **Gasim Elzamzamy**   | Ses & UI Tasarımı       | Müzikler, menü tasarımı         |

---

##  Ekran Görselleri

> Görselleri `assets/screenshots/` klasörüne ekleyip aşağıdaki gibi bağlantı verebilirsiniz:

```markdown
![Gameplay](assets/screenshots/gameplay1.png)
![Bank Scene](assets/screenshots/bank_scene.png)
