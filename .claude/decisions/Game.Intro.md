# HaulHop — intro

| Konu | Karar | Gerekçe |
|---|---|---|
| Video | ~~`Assets/Game/Video/Splash.mp4` (1080×1920, 3,4 sn, ses yok), dikey placeholder~~ (2026-12-01: yerine kullanıcının yatay videosu, aynı dosya adı: 1920×1080, 60 fps, 4,8 sn, stereo ses; kaynağı `Design/Splash/out/`). Yeni video aynı yola kopyalanır, sahne değişmez | Kullanıcı kararı |
| Görünüm | `IntroVideoView` Main Camera'da: `VideoPlayer` kameranın far plane'inde, FitInside, Play On Awake kapalı, unscaled zaman; aynı nesnede `AudioSource` (Music grubu) | Video sesi Master + Music seviyesine, pause ve odak susturmasına kendiliğinden uyar; çıkışsız AudioSource validator hatası |
| Akış | `IntroFlow` (saf mantık): video hazırlığı boot adımlarıyla paralel; sessiz video hazır olur olmaz oynar, **sesli video boot bitince**; video ve boot bitince `Load<MenuState>(Scenes.Menu)`; boot hatasında intro'da kalır | Kayıtlı ses seviyeleri Save boot adımında uygulanıyor; öncesinde ses tam seviyede çıkardı |
| Hazırlanamama | 6 sn'de `Prepare` bitmezse `Log.Warning`, video atlanır. Süre `Play()`'den, klip uzunluğu kadar unscaled bekleme; player event'i dinlenmez | Decoder açılışı ilk kareleri takıltabiliyor; ekran siyahta kalmasın |
| Testler | `Tests/Intro/IntroFlowTests.cs` (5). Sesli videoda boot beklemesi kaldırılınca 1'i kırıldı | |
| Unity splash (2026-12-01) | Player Settings → Splash Image arka planı tam siyah, logo `LightOnDark` | Kullanıcı kararı: intro videosuyla aynı zemin |
| Doğrulananlar | Videonun sesi Editor Play'de duyuldu (kullanıcı, 2026-12-01) | |
| Doğrulanamayan | Build'de video ve Unity splash, hazırlanamayan video (yalnız test sahtesiyle) | |
