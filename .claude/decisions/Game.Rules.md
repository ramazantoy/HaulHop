# HaulHop — çalışma kuralları

Oyuna özel kalıcı kurallar. İndeks: `Game.md`.

- **Dil:** kullanıcıyla Türkçe konuşulur. CLAUDE.md, `.claude/` ve `Design/` Türkçe yazılır. Kod, yorum, commit mesajı ve
  framework dokümanı İngilizce.
- **Kaynaklar:** `Design/` altındaki GDD ve kullanıcının three.js + Rapier demosu referanstır: mekanikler, araç ölçüleri,
  ayar sayıları ve parkur verisi alınabilir; kodu birebir port edilmez (demo sunucu yetkili JS, burada Unity fiziği ve
  Mirror). Kalıcı karar ilgili `decisions/Game.<Konu>.md` dosyasına yazılır; çelişkide CLAUDE.md ve decisions önce gelir.
- **Template:** framework burada yamanmaz. Kapsam: `Assets/Framework/`, `.claude/scripts/`, `.claude/decisions/`'ın
  framework dosyaları ve CLAUDE.md'nin HaulHop dışı bölümleri. Bulunan sorun ya da eksik `decisions/Game.Template.md`
  "Template'e gidenler"e yazılır, template'te düzeltilir, sonra `git fetch template` + `git cherry-pick -x <sha>` ile alınır.
  İstisna (2026-12-09, kullanıcı kararı): araç sesleri için `ISoundEmitters` doğrudan bu repodaki `Assets/Framework/Audio/`'ya
  eklendi (template'te varmış gibi, `Game.Template.md`'de kayıtlı, template'e ayrı bir bağlamda taşınır). Aynı yolu başka iş
  için varsaymayın; her seferinde kullanıcı söyler.
- **Faz = milestone:** hangi milestone'un yapılacağını kullanıcı söyler; Claude faz listesi önermez. Her milestone
  oynanabilir halde biter. Dış asset'i bekleyen milestone placeholder'la biter, asset işi ayrı milestone olur. Commit mesajı
  kısa, emir kipinde ve İngilizce.
- **Oyun kuralları:**
  - Kurallar saf C# ile yazılır; MonoBehaviour ve presenter yalnız görünüm ve bağlantı içindir.
  - Her kural sınıfının EditMode testi aynı milestone'da yazılır. Her test dosyasında kod bir kez bilerek bozulur; test yine
    geçiyorsa işe yaramıyordur.
  - Testleri kullanıcı Test Runner'da koşar ve kırılanları söyler. Claude derlemeyi (`console status`) kontrol eder, yeni
    yazdığı test dosyasını gerekirse filtreyle koşar; tam koşu yapmaz.
  - Ayarlanabilir her sayı ScriptableObject config'de durur.
  - Oynanış kodu input'u yalnız kendi arayüzünden okur; legacy `Input.*` kullanılmaz.
  - Dosyalar küçük ve tek amaçlı olur. Template API'si uydurulmaz; eksikse söylenir ve öneri yapılır.
  - Arayüz UI Toolkit ile (uGUI Canvas yok): UXML + USS, stil yalnız USS'te (inline `style` ve `element.style.*` yok,
    durum USS sınıfıyla), mantık düz C# presenter'da. Metinler UXML'de Localization binding'iyle.
  - Repo açık kaynak olacak: asset yalnız CC0 ya da kendi iş; font OFL olabilir, `OFL.txt` yanında durur. Ücretli paket
    (Asset Store, Synty) repoya girmez. Üçüncü taraf her şeyin atfı `Assets/Game/Credits.txt`'de. Meshy ile üretilen model/doku (kullanıcının hesabında CC0) kendi iş sayılır, repoya girebilir; üretildiği araç `Credits.txt`'e yazılır (2026-12-02, kullanıcı kararı). Proje için üretilen görseller (Meshy modelleri, sprite'lar, arka planlar, intro videosu) kod gibi MIT; üçüncü taraf dosyalar kendi lisansında (2026-12-28, kullanıcı kararı).
- **Doküman düzeni:** CLAUDE.md ve `Game.md` şişirilmez, pointer görevi görür. Oyun kuralı `Game.Rules.md`'ye, alt sistem
  kararı kendi `Game.<Konu>.md` dosyasına yazılır; ajan yalnız işinin dosyasını okur.
- **Co-op'ta pause:** pause oyuncuya özel `PausedState`'tir (`ICoopPause`); `IPauseService` handle'ı ve `Time.timeScale = 0` kullanılmaz, çünkü fizik host'ta koşar ve timeScale karşı oyuncuyu da dondurur. Pause'daki oyuncunun koltuğu park eder (`SeatCommand.PausedFlag`, `SeatControlRule`), dünya akar. CLAUDE.md'deki `IPauseService` kuralı yerel pause'lar (ses, overlay) için aynen geçerli. Ayrıntı `Game.Network.md` Faz D.
