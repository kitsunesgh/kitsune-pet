# Kitsune — Masaüstünde Dolaşan Piksel Tilki

![Kitsune Piksel Animasyonları](assets/preview.png)

Windows masaüstünde serbestçe dolaşan, çoklu monitörler arasında geçiş yapan, açık programlarınla görsel olarak etkileşime giren, bazen ekran kenarından kaybolup geri dönen **el yapımı 32×24 piksel sanatlı masaüstü tilkisi**.

Harici bir oyun motoru veya yüzlerce megabaytlık Electron kurulumu gerektirmez; Windows’ta hazır gelen `.NET` derleyicisiyle 1 saniyede ~58 KB’lık tek bir `Kitsune.exe` olarak derlenir ve arka planda neredeyse sıfır kaynak tüketir.

---

## Neler Yapıyor?

- **%100 Tıklama Geçirgen & Odak Çalmaz:** Windows düzeyinde dinamik `WS_EX_TRANSPARENT` + `WS_EX_NOACTIVATE` katmanı kullanır. İmleç yalnızca doğrudan tilkinin üzerindeyken etkileşimi açar; diğer tüm alanlarda tıklamaların, yazı yazman ve aktif pencerelerin kesinlikle bölünmez.
- **Çoklu Ekran Desteği (1. & 2. Monitör):** Tüm sanal masaüstünü (`VirtualScreen`) kapsar; iki ekranın arasında kesintisiz yürür, koşar, diğer monitördeki pencerelerin üstüne zıplar. Sağ tık menüsündeki **Diğer Ekrana Geç** seçeneğiyle anında yan ekrana da gönderebilirsin.
- **Programlarla Görsel Etkileşim:** Açık pencereleri türüne göre tanır ve üstlerine çıktığında farklı tepkiler verir:
  - **Müzik (Spotify / YouTube / VLC):** Kafasına piksel kulaklık takar ve `♪` notalarıyla ritim tutar.
  - **Kod Editörü & Terminal (VS Code / Antigravity / PowerShell):** Pencere kenarından aşağı doğru bakıp (`PeekDown`) yeşil `</>` etiketleriyle kodunu izler.
  - **Sohbet (Discord / Telegram / WhatsApp):** Pencere üstünden merakla bakıp piksel sohbet baloncukları çıkarır.
  - **Tarayıcılar & Oyunlar:** Tarayıcı sekmelerine pencere tepesinden göz atar; oyun pencerelerinde heyecanla kıvılcım çıkarır.
- **El Yapımı 32×24 Piksel Sanat (22 Kare):** İnce burunlu, sivri kulaklı, kabarık beyaz uçlu kuyruklu ve kehribar göz parıltılı 22 animasyon karesi (`Idle`, `Walk`, `Run`, `Sit`, `Sleep`, `Jump`, `Fall`, `Happy`, `Eat`, `Carried`, `PeekSide`, `PeekDown`).
- **Saklambaç & Oyuncaklar:** Ara sıra ekran kenarından çıkıp kaybolur, sonra kenardan kafasını uzatıp geri atlar. Sağ tık menüsünden **Çilek At**, **Kelebek Sal** veya tilkiyi fareyle tutup başka bir pencereye bırakabilirsin.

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
2. **`derle-ve-baslat.bat`** dosyasına çift tıkla (veya doğrudan derlenmiş `Kitsune.exe` dosyasını aç).
   - `Kitsune.exe` otomatik derlenir ve tilki anında masaüstünde dolaşmaya başlar.
3. Tilkiye veya sağ alttaki **sistem tepsisi ikonuna sağ tıklayarak** boyutunu (`3x / 4x / 5x`), **Diğer Ekrana Geç** komutunu, 8-bit sesleri, pencere tırmanmayı, çilek/kelebek atmayı ve çıkışı yönetebilirsin.

---

## Proje Yapısı

```text
kitsune-pet/
├── assets/
│   └── preview.png        # 22 animasyon karesi ve uygulama etkileşim önizlemesi
├── src/
│   ├── Program.cs         # DPI-aware Windows giriş noktası
│   ├── FoxSprites.cs      # El yapımı 32x24 piksel tilki animasyonları ve etkileşim sprite’ları
│   ├── DesktopScanner.cs  # Tüm monitörlerdeki pencereleri (DWM) ve uygulama türlerini tarar
│   ├── KitsuneForm.cs     # Tıklama geçirgen çoklu ekran katmanı, fizik, yapay zeka & etkileşimler
│   └── RetroAudio.cs      # Bellek içi yumuşak 8-bit ses sentezleyici
└── derle-ve-baslat.bat    # Sıfır bağımlılıklı tek tık derleyici & başlatıcı
```

---

## Lisans

[MIT](LICENSE)
