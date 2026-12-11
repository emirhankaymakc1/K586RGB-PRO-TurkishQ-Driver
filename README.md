# Redragon Brahma K586RGB-PRO (Türkçe Q) Yazılım Yaması (`VID_320F&PID_5000`)

**Düzenleyen:** [Emirhan KAYMAKÇIOĞLU](https://github.com/emirhankaymakc1)

## Sorun Nedir?
**Redragon Brahma K586RGB-PRO Optik Mekanik Türkçe Q** klavyelerin bazı serilerinde Sonix/Evision kontrolcüsü donanım kimliği olarak **`VID_320F&PID_5000`** kullanmaktadır.  
Ancak Redragon'un resmi yazılımı yalnızca standart **`VID_0C45&PID_5004`** kimliğini aradığı için yazılım açıldığında şu hatayı verir:

> `"Device is not detected, the key settings can not be displayed!"`

Bu depo, resmi Redragon yazılımının telifli ikili dosyalarını dağıtmadan, kullanıcının kendi bilgisayarındaki kurulu yazılıma güvenli şekilde **VID/PID yaması** uygulayan açık kaynaklı betik ve derlenmiş aracını içerir.

---

## Kurulum ve Kullanım

### 1. Resmi Yazılımı Kurun
Öncelikle Redragon'un resmi **BRAHMA K586-PRO** yazılımını indirip normal şekilde kurun:
- **Doğrudan İndirme (Resmi Redragon CDN):** [REDRAGON_K586RGB-PRO_BRAHMA_PRO_MECHANICAL_KEYBOARD_SOFTWARE.zip](https://cdn.shopify.com/s/files/1/0012/4957/4961/files/REDRAGON_K586RGB-PRO_BRAHMA_PRO_MECHANICAL_KEYBOARD_SOFTWARE.zip?5475)
- **Alternatif Resmi Sayfa:** https://redragonshop.com/pages/software *(Listeden `BRAHMA K586-PRO` seçin)*

> **Uyarı:** Kurulum paketinin içinde çıkan `Update Program.exe` (veya `RESET ...`) firmware aracını **çalıştırmayın**; farklı bölge firmware'i klavyenizi kullanılamaz hale getirebilir.

### 2. Yamayı Uygulayın (İki Seçenek)

#### Seçenek A: Derlenmiş `.exe` ile (Tek Tık)
1. Bu depodan [`Patch-BrahmaK586PRO.exe`](Patch-BrahmaK586PRO.exe) dosyasını indirin ve çift tıklayarak çalıştırın (yönetici izni isteyecektir).
2. Program kurulu Redragon klasörünü otomatik bulur (farklı bir dizine kurduysanız klasör seçme penceresi açılır).
3. Orijinal `.exe` dosyasının `.bak` yedeğini alır, `45 0C 04 50` (`0C45:5004`) kayıtlarını `0F 32 00 50` (`320F:5000`) ile değiştirir ve arayüze tıklanabilir GitHub imzasını ekler.

#### Seçenek B: PowerShell Betiği ile (Kaynak Koddan)
1. [`Patch-BrahmaK586PRO.ps1`](Patch-BrahmaK586PRO.ps1) dosyasını indirin (kaynak kodunu inceleyebilirsiniz).
2. PowerShell üzerinden çalıştırın:
   ```powershell
   powershell -ExecutionPolicy Bypass -File .\Patch-BrahmaK586PRO.ps1
   ```
   *(İsteğe bağlı olarak özel kurulum yolunu parametreyle verebilirsiniz: `.\Patch-BrahmaK586PRO.ps1 -InstallDir "C:\Klasor"`)*

---

## Hızlı Kullanım Rehberi (Makro, G6–G10, M1–M4, MR/REC)
- **Yazılımla Makro:** Sol menüden **Macro** → yeni makro oluştur → **Start Record** → **Stop** → ana ekranda **G1–G10** tuşlarından birine tıkla → **Apply**.
- **M1–M4 Tuşları:** Kayıtlı profiller/makro katmanları arasında hızlı geçiş yapar.
- **MR / REC Tuşu (Donanımsal Anlık Makro):**
  1. `MR` (veya `REC`) tuşuna basın (gösterge ışığı yanıp söner).
  2. Atamak istediğiniz `G` tuşuna (`G6–G10` vb.) basın.
  3. Tuş dizisini girin.
  4. Kaydı bitirmek için tekrar `MR` (veya `REC`) tuşuna basın.
  - *Tek makro silme:* `FN + MR/REC` → ilgili `G` tuşu → `MR/REC`.
  - *Tüm makroları sıfırlama:* `FN + MR/REC` tuşlarına ~5 saniye basılı tutun.

---

## Dosyalar
- `Patch-BrahmaK586PRO.ps1` — Açık kaynak PowerShell yama betiği
- `Patch-BrahmaK586PRO.cs` — Derlenmiş `.exe` aracının C# kaynak kodu
- `Patch-BrahmaK586PRO.exe` — Çift tıklamayla çalışan yama aracı
