<div align="center">

# ⚡ Devre Ustası

**Elektrik devresi bulmaca oyunu**

Parçaları döndür, pilden lambaya kesintisiz bir devre kur, kısa devre tuzaklarından kaç.

![.NET Framework](https://img.shields.io/badge/.NET%20Framework-4.8-512BD4)
![C#](https://img.shields.io/badge/C%23-WinForms-239120)
![SQLite](https://img.shields.io/badge/SQLite-veritaban%C4%B1-003B57)
[![Sürüm](https://img.shields.io/github/v/release/mlhgks0868/devre-ustasi?label=s%C3%BCr%C3%BCm&color=00E5FF)](https://github.com/mlhgks0868/devre-ustasi/releases/latest)

![Oyun ekranı](docs/oyun.png)

### [📥 Windows için indir (v0.1)](https://github.com/mlhgks0868/devre-ustasi/releases/latest)

</div>

---

## 🎮 Oyun hakkında

Devre Ustası, ızgara üzerindeki kablo, köşe ve bağlantı parçalarını döndürerek **pilden lambaya kesintisiz bir elektrik devresi** kurmaya dayanan bir mantık oyunudur. Devre tamamlandığında akım kablolar boyunca neon bir animasyonla ilerler ve lamba yanar.

| | Seviye 1 – İlk Devre | Seviye 2 – Tuzaklı Hat |
|---|---|---|
| Tahta | 5 × 5 | 7 × 7 |
| Süre | Sınırsız | 90 saniye |
| Tuzak | 1 | 3 (her kısa devre −10 sn) |
| Öğretici | ✅ Etkileşimli | – |

**Puan** = 1000 − (hamle × 10) + (kalan saniye × 5)

## ✨ Özellikler

- **Neon görsel tasarım:** Tahta GDI+ ile özel olarak çiziliyor. Akım animasyonu, yumuşak dönme efekti, parlayan lamba ve yanıp sönen kısa devre var.
- **60+ FPS, delta time:** Animasyon hızı kare hızından bağımsız.
- **Etkileşimli öğretici:** Ekran kararıyor, hedef parça vurgulanıyor ve konuşma balonlarıyla adım adım anlatılıyor.
- **Hesap sistemi:** Kayıt ve giriş var. Şifreler tuzlanıp **PBKDF2-SHA256** (10.000 tur) ile hash'leniyor.
- **Seviye kilidi:** Önceki seviye bitmeden sonraki açılmıyor. Her seviye için en iyi skor gösteriliyor.
- **Grafikler:** Sonuç ekranında seviyelere göre hamle/süre sütun grafiği, skor geçmişinde puan gelişimi çizgi grafiği var.
- **Dosya işlemleri:** Seviyeler JSON'dan yükleniyor, oyun raporu `.txt` olarak, skor geçmişi `.csv` olarak dışa aktarılıyor.

## 📸 Ekranlar

| Giriş | Öğretici | Oyun |
|---|---|---|
| ![Giriş](docs/giris.png) | ![Öğretici](docs/ogretici.png) | ![Oyun](docs/oyun.png) |

| Sonuç | Skor geçmişi |
|---|---|
| ![Sonuç](docs/sonuc.png) | ![Skor geçmişi](docs/skorlar.png) |

## 🏗️ Mimari

Oyun kuralları arayüzden tamamen ayrı tutuldu. Böylece aynı çekirdek ileride mobil veya farklı bir platforma taşınabilir.

```mermaid
graph TD
    W[DevreUstasi.WinForms<br/>Formlar · BoardControl · Tema] --> C
    W --> D
    D[DevreUstasi.Data<br/>SQLite · JSON · Rapor] --> C
    C[DevreUstasi.Core<br/>Modeller · CircuitSolver · Puan<br/>.NET Standard 2.0]
```

```
DevreUstasi/
├── DevreUstasi.Core/          # Arayüzden bağımsız oyun mantığı (.NET Standard 2.0)
│   ├── Models/                # Tile, Board, Direction, LevelDefinition, GameResult...
│   ├── Logic/                 # CircuitSolver (BFS), ScoreCalculator
│   └── Interfaces/            # ILevelRepository, IUserRepository, IScoreRepository
├── DevreUstasi.Data/          # Veri erişimi (.NET Framework 4.8)
│   ├── Repositories/          # SQLite: kullanıcılar ve skorlar
│   └── Files/                 # JSON seviyeler, öğretici, TXT/CSV dışa aktarma
└── DevreUstasi.WinForms/      # Arayüz
    ├── Forms/                 # Giriş, Kayıt, Ana Menü, Oyun, Sonuç, Skorlar
    ├── Controls/              # BoardControl (GDI+), Theme, ChartStyler
    └── Levels/                # level1.json, level2.json, tutorial.json
```

### Devre nasıl çözülüyor?

Her parçanın açık olduğu yönler 4 bitlik bir sayıda tutuluyor (`Yukarı=1, Sağ=2, Aşağı=4, Sol=8`). Bir parçayı döndürmek bu bitleri bir basamak kaydırmak demek. `CircuitSolver`, akımı **BFS (genişlik öncelikli arama)** ile pilden yayıyor. Akımın bir sonraki parçaya geçmesi için iki parçanın birbirine bakması gerekiyor. Her hücreye kaç adımda ulaşıldığı kaydediliyor ve animasyon bu sırayla oynatılıyor.

### Formlar arası veri akışı

```
FrmGiris ──User──▶ FrmAnaMenu ──LevelDefinition──▶ FrmOyun ──GameResult──▶ FrmSonuc
   ▲                    │
FrmKayit            FrmSkorlar (geçmiş + grafik + CSV)
```

## 🚀 Çalıştırma

### Hazır sürüm (önerilen)

1. [Releases](https://github.com/mlhgks0868/devre-ustasi/releases/latest) sayfasından `DevreUstasi-v0.1-windows.zip` dosyasını indir.
2. Zip'i bir klasöre çıkar ve `DevreUstasi.WinForms.exe` dosyasını çalıştır.

Gereksinim: Windows 10/11 (.NET Framework 4.8 hazır yüklü gelir). Uygulama imzasız olduğu için SmartScreen uyarısı çıkarsa **Ek bilgi → Yine de çalıştır** seçeneğini kullan.

### Kaynaktan derleme

1. Depoyu klonla: `git clone https://github.com/mlhgks0868/devre-ustasi.git`
2. `DevreUstasi.slnx` dosyasını **Visual Studio 2022 veya üstü** ile aç (.NET masaüstü geliştirme iş yükü gerekli).
3. NuGet paketleri otomatik yüklenir: `System.Data.SQLite.Core`, `Newtonsoft.Json`.
4. **DevreUstasi.WinForms** projesini başlangıç projesi yap ve **F5** ile çalıştır.

Veritabanı (`devreustasi.db`) ilk çalıştırmada otomatik oluşturulur.

## 🧩 Yeni seviye eklemek

Kod yazmaya gerek yok. `Levels/` klasörüne `level3.json` eklemen yeterli:

```json
{
  "Id": 3,
  "Name": "Seviye 3 - Yeni Bölüm",
  "Width": 6, "Height": 6,
  "TimeLimitSeconds": 60,
  "Tiles": [
    { "X": 0, "Y": 0, "Type": "Battery", "Rotation": 0 },
    { "X": 1, "Y": 0, "Type": "Straight", "Rotation": 0 },
    { "X": 2, "Y": 0, "Type": "Lamp", "Rotation": 0 }
  ]
}
```

Parça türleri: `Straight`, `Corner`, `TJunction`, `Cross`, `Battery`, `Lamp`, `ShortCircuit`. Ana menü yeni seviyeyi otomatik listeler ve kilit sistemine dahil eder.

## 🗺️ Yol haritası

- [ ] Seviye editörü (sürükle-bırak ile tasarla, JSON'a kaydet)
- [ ] Rastgele çözülebilir bulmaca üretici
- [ ] Yeni parçalar: anahtar, diyot, direnç, çoklu lamba
- [ ] Ses efektleri ve müzik
- [ ] Monitör yenileme hızına senkron çizim (vsync)
- [ ] Birim testleri ve GitHub Actions ile otomatik derleme
- [ ] Mobil sürüm (Core katmanı yeniden kullanılarak)

## 📄 Proje bilgisi

Bu proje **Görsel Programlama** dersi kapsamında geliştirildi (2026–2027 Güz). v0.1, ders şartlarını karşılayan ilk sürümdür. Geliştirme ders sonrasında devam edecek.

**Geliştirici:** [mlhgks0868](https://github.com/mlhgks0868)
