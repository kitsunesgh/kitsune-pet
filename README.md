# Kitsune — Masaüstünde Dolaşan Piksel Tilki

![Kitsune Piksel Animasyonları](assets/preview.png)

Windows masaüstünde serbestçe dolaşan, çoklu monitörler arasında geçiş yapan, açık programlarınla görsel olarak etkileşime giren, yüksekten düşünce sersemleyip yıldızlar çıkaran ve ister Noel şapkalı ister şapkasız kullanılabilen **yumuşak hatlı, el yapımı 36×28 piksel masaüstü tilkisi**.

Harici bir oyun motoru veya yüzlerce megabaytlık Electron kurulumu gerektirmez; Windows’ta hazır gelen `.NET` derleyicisiyle 1 saniyede ~72 KB’lık tek bir `Kitsune.exe` olarak derlenir ve arka planda neredeyse sıfır kaynak tüketir.

---

## Neler Yapıyor?

- **Yumuşak Hatlı 36×28 Tilki Tasarımı (28 Kare):** Kediye benzeyen sivri köşeler yerine sıcak kahve konturlu, yuvarlak koyu uçlu tilki kulaklı, uzun yuvarlak burunlu ve kocaman kabarık beyaz uçlu kuyruklu yumuşak piksel sanat.
- **Noel Şapkası:** Varsayılan olarak açık gelen, her animasyon karesinde tilkinin kafasını ve yönünü takip eden ponponlu piksel Noel şapkası (sağ tık menüsünden tek tıkla açıp kapatabilirsin).
- **Zengin Tepkiler:**
  - **Yüksekten Düşme Sersemliği (`Dizzy`):** Tilkiyi yüksekten bıraktığında ya da yüksek bir pencereden düştüğünde yere düşüp toz kaldırıyor, `X` gözlerle başının üstünde dönen altın yıldızlar çıkarıyor ve 8-bit `bonk` sesi veriyor.
  - **Altından Pencere Kaybolunca İrkilme (`Startled`):** Üstünde oturduğu pencereyi kapatır/küçültürsen veya yanında fareyi hızlıca sallarsan gözleri büyüyüp ter damlası ve `!` çıkararak sıçrıyor.
  - **Hapşırma (`Sneeze`) & Esneme (`Stretch`):** Arada burnunu buruşturup puf bulutuyla hapşırıyor; uykudan uyanınca veya dinlenirken kuyruğunu dikip geriniyor.
  - **Çoklu Sevme Coşkusu:** Üst üste 3 kez sevdiğinde kalp yağmuruyla ekranlar arası koşuya (`zoomies`) çıkıyor.
- **%100 Tıklama Geçirgen & Odak Çalmaz:** Dinamik `WS_EX_TRANSPARENT` + `WS_EX_NOACTIVATE` sayesinde fare yalnızca doğrudan tilkinin üzerindeyken etkileşime girer; işini ve oyununu asla bölmez.
- **Çoklu Ekran Desteği (1. & 2. Monitör):** İki ekranın arasında kesintisiz dolaşır; sağ tık menüsündeki **Diğer Ekrana Geç** ile anında yan ekrana geçebilir.
- **Programlarla Görsel Etkileşim:**
  - **Spotify / YouTube / Müzik:** Piksel kulaklık + `♪` notaları
  - **VS Code / Antigravity / Terminal:** Pencereden aşağı bakma (`PeekDown`) + yeşil `</>`
  - **Discord / Telegram / WhatsApp:** Sohbet baloncuğu + `PeekDown`
  - **Tarayıcılar & Oyunlar:** Sekmelere göz atma & kıvılcım efektleri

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
2. **`derle-ve-baslat.bat`** dosyasına çift tıkla (veya doğrudan `Kitsune.exe` dosyasını aç).
3. Tilkiye veya sağ alttaki **sistem tepsisi ikonuna sağ tıklayarak** **Noel Şapkası**, boyut (`2x / 3x / 4x`), **Diğer Ekrana Geç**, 8-bit sesler, pencere tırmanma ve çilek/kelebek oyuncaklarını kontrol edebilirsin.

---

## Proje Yapısı

```text
kitsune-pet/
├── assets/
│   └── preview.png        # 28 animasyon karesi, Noel şapkası ve tepki önizlemesi
├── src/
│   ├── Program.cs         # DPI-aware Windows giriş noktası
│   ├── FoxSprites.cs      # Yumuşak 36x28 piksel tilki (28 kare), Noel şapkası & etkileşim sprite’ları
│   ├── DesktopScanner.cs  # Tüm monitörlerdeki pencereleri (DWM) ve uygulama türlerini tarar
│   ├── KitsuneForm.cs     # Tıklama geçirgen çoklu ekran katmanı, fizik, düşme tepkileri & yapay zeka
│   └── RetroAudio.cs      # Bellek içi 8-bit ses sentezleyici (mutlu, zıplama, bonk, hapşırık, esneme)
└── derle-ve-baslat.bat    # Sıfır bağımlılıklı tek tık derleyici & başlatıcı
```

---

## Lisans

[MIT](LICENSE)
