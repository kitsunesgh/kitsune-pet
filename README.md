# Kitsune — Masaüstünde Dolaşan Piksel Tilki

![Kitsune Piksel Animasyonları](assets/preview.png)

Windows masaüstünde serbestçe dolaşan, açık pencerelerinin üstüne zıplayan, bazen ekran kenarından kaybolup geri dönen ve fareyle/oyuncaklarla etkileşime giren **el yapımı piksel sanatlı masaüstü tilkisi**.

Harici bir oyun motoru veya yüzlerce megabaytlık Electron kurulumu gerektirmez; Windows’ta hazır gelen `.NET` derleyicisiyle 1 saniyede ~40 KB’lık tek bir `Kitsune.exe` olarak derlenir ve arka planda neredeyse sıfır kaynak tüketir.

---

## Neler Yapıyor?

- **Açık Pencerelere Tırmanma & Gerçek Yerçekimi:** Chrome, VS Code, Discord veya herhangi bir açık pencerenin üst çubuğuna zıplar, orada gezinir; pencereyi kapattığında ya da taşıdığında altındaki bir sonraki pencereye veya görev çubuğuna yumuşakça düşer.
- **Kaybolup Geri Dönme (Saklambaç):** Ara sıra ekranın sol veya sağ kenarından yürüyüp tamamen kaybolur; birkaç saniye sonra kenardan kulaklarını ve gözlerini uzatıp etrafı kolaçan eder (`peek`), sonra bazen bir kelebek kovalayarak tekrar içeri atlar.
- **Fare Etkileşimi:**
  - **Sev:** Tilkiye tıkla ya da fareyle üstünü hafifçe okşa → kalpler (`♥`), mutlu gözler ve yumuşak 8-bit ses.
  - **Tut & Bırak:** Tilkiyi fareyle tutup ekranın istediğin yerine taşıyabilir, başka bir pencerenin üstüne bırakabilirsin.
  - **Merak & Şaşırma:** Faren hareketsiz kalınca yanına gelip oturur; fareyi yanında hızlıca sallarsan şaşırıp zıplayarak kaçar.
- **Kelebek & Çilek Oyuncakları:** Tilkiye (veya sistem tepsisindeki tilki ikonuna) sağ tıklayıp **Çilek At** (koşup yer) veya **Kelebek Sal** (uçan piksel kelebeği yakalamak için zıplar) diyebilirsin.
- **Ortam Farkındalığı:** Spotify / YouTube / VLC açıkken arada piksel müzik notalarıyla (`♪`) ritim tutar; gece saatlerinde (`00:00–06:00`) kıvrılıp `Zzz` ile daha sık şekerleme yapar.
- **Tıklamayı Engellemez:** Tilkinin pikselleri dışındaki tüm ekran %100 şeffaf ve tıklama geçirgendir; oyun oynarken veya kod yazarken işini bölmez.

---

## Kurulum ve Çalıştırma

### Gereksinimler
- Windows 10 veya 11 (ekstra program veya SDK kurulumu gerekmez)

### Çalıştırma

1. Repoyu indir:
   ```bash
   git clone https://github.com/kitsunesgh/kitsune-pet.git
   cd kitsune-pet
   ```
2. **`derle-ve-baslat.bat`** dosyasına çift tıkla.
   - `Kitsune.exe` otomatik derlenir ve tilki anında görev çubuğunun üstünde yürümeye başlar.
3. Tilkiye veya sağ alttaki **sistem tepsisi ikonuna sağ tıklayarak** boyutunu (`3x / 4x / 5x`), 8-bit sesleri, pencere tırmanmayı, çilek/kelebek atmayı ve çıkışı yönetebilirsin.

---

## Proje Yapısı

```text
kitsune-pet/
├── src/
│   ├── Program.cs         # DPI-aware Windows giriş noktası
│   ├── FoxSprites.cs      # El yapımı 24x24 piksel tilki animasyonları ve eşya sprite’ları
│   ├── DesktopScanner.cs  # Açık Windows pencerelerini (DWM) ve medya uygulamalarını tarar
│   ├── KitsuneForm.cs     # Şeffaf masaüstü katmanı, yerçekimi fiziği, yapay zeka & etkileşimler
│   └── RetroAudio.cs      # Bellek içi yumuşak 8-bit ses sentezleyici
└── derle-ve-baslat.bat    # Sıfır bağımlılıklı tek tık derleyici & başlatıcı
```

---

## Lisans

[MIT](LICENSE)
