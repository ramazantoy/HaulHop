# HaulHop — template'e gidenler

Framework burada yamanmaz; bulunan sorun ya da eksik buraya yazılır, template'te düzeltilince `git cherry-pick -x` ile alınır ve satırın üstü çizilir.

- **Platform'da oyuncu kimliği yok (2026-12-01):** `Documentation~/Platform.md` "Not included: User identity". Oyun kendi
  `IPlayerProfile`'ını yazdı. Öneri: Platform sözleşmesi `IPlayerProfile { DisplayName, HasName }` + `PlayerProfileChanged`;
  her backend kaydeder (Mock sabit ad, Steam `GetPersonaName` + `PersonaStateChange_t`, Epic `UserInfo` login sonrası).
  Avatar da sözleşmeye girmeli: oyun `PlayerAvatar` (ham RGBA, motorsuz) ile yazdı (Steam `GetLargeFriendAvatar` +
  `AvatarImageLoaded_t`; Epic'te karşılığı denenmedi).
- **`SteamSession.IsRunning` internal (2026-12-01):** backend dışındaki kod Steam API'nin başlayıp başlamadığını soramıyor;
  oyun Steamworks.NET'in başlatılmamış API'de fırlattığı hatayı yakalıyor. Öneri: Platform'da `IStoreSession.IsRunning`
  (ya da profil sözleşmesiyle birlikte gereksiz kalır).
- **Template'te splash/intro video desteği yok (2026-12-01, proje bitince):** HaulHop `IIntroVideo`/`IntroVideoView`/`IntroFlow`'u
  kendi yazdı (`Game.Intro.md`; Prepare + boot paralel, sesli video boot'u bekler). Öneri: template'in Intro örneğine taşınsın,
  PC için yatay ve mobil için dikey video seçimiyle. Mobil dikey video `Design/Splash/out/` altında (gitignored) duruyor.
- **Kanal ses varsayılanı sabit 1 (2026-12-01):** `AudioVolumes` ctor'u ve `VolumeSettings`'in eksik kanalı 1 veriyor; oyun
  ilk açılış seviyesini değiştiremiyor (HaulHop 0,5 istiyor). Öneri: `AudioChannel`'a kanal başına `DefaultVolume`; ikisi de
  onu kullansın. Gelince `AudioChannels` 0,5 verir, oyunun `DefaultVolume` sabiti kalkar.
- **UXML Localization binding'leri doğrulanmıyor (2026-12-01):** `ReferenceValidator` serialize `LocalizedString` alanlarına bakıyor;
  UI Toolkit'te metin UXML `<Bindings>` ile bağlanınca kırık tablo/anahtar Play'e kadar görünmez. Oyun bunu testle kapattı
  (`MenuUxmlTests`). Öneri: validator `VisualTreeAsset`'leri klonlayıp `GetBindingInfos` ile `LocalizedString` binding'lerini kontrol etsin.
- **Kontrol şeması cihaz değişimi gürültüye açık (2026-12-02):** `ControlSchemeTracker` farklı cihazdan gelen her performed action'da
  şemayı değiştiriyor ve `InputModeService` imleci anında açıp kapatıyor. PS5 kolu boştayken bile klavye ↔ kumanda arasında
  hızlı gidip gelme gözlendi (neden doğrulanmadı: Steam Input emülasyonu ya da kol gürültüsü). Öneri: şema değişimi için en az
  bir bekleme süresi (yeni cihaz N ms sürekli aktif) ve eşik (UI Navigate/Point PassThrough'da küçük stick/fare değerleri
  sayılmasın); `ControlSchemeChanged` aynı şemada cihaz değişimini de taşısın, ipucu ikonları PS ↔ Xbox ayrımı için.
  Oyun şimdilik yalnız ipucu çubuğunda bekletiyor (`DeviceDebounce`). Aynı sorunun
  bilinen çözümü: (1) anlamlı girdi süzgeci: buton ≥ 0,5, stick
  işlenmiş değer ≥ 0,3, eksen (PS gyro, touchpad, pil) hiç sayılmaz, fare delta ≥ 5 px; (2) kola geçmek için art arda 2 anlamlı
  girdi + son geçişten 0,5 sn, fareye/klavyeye dönmek için 0,8 sn; (3) Steam Input sanal XInput pad'i açıkken ham DualShock/
  DualSense HID cihazı `InputSystem.DisableDevice` ile susturulur (Steam kolu iki cihaz olarak gösterir: çift girdi ve Xbox ↔ PS
  titremesi), Steam Input kalkınca geri açılır.
- **UI stack template'te yok (2026-12-02):** `HaulHop.UI.UiStack`/`IUiPanel`/`FocusRules` (push/pop, odak hatırlama, modal) pause, lobi ve
  davet ekranlarıyla olgunlaşınca template'in UI örneğine aday. Tuş ipucu çözümleyicisi (`PromptIconResolver`: rebind'i izleyen,
  klavye düzenine duyarlı) Input modülüne aday.
- **Yeni asmdef + .cs Editor odaksızken yazılınca derlenmiyor (2026-12-02):** `Assets/Game/Editor/Game.Editor.asmdef` ve .cs'leri dışarıdan yazılınca `Game.Editor.dll` hiç oluşmadı (Editor.log "no scripts associated", `.csproj`ta 0 Compile, bir .cs'in importer'ı null); refresh, `ImportAsset`, asmdef taşıma ve GUID referansı işe yaramadı, Editor'u kapatıp açmak çözdü. CLAUDE.md'deki "yeni .cs derlemeye girmez" notuna eklenebilir (yeni asmdef için de geçerli, Editor yeniden başlat).
- **`capture game_view save_path` `Assets/` altına yazıyor (2026-12-02):** yol proje köküne göre ama `Library/x.png` verince `Assets/Library/x.png` oluştu ve Unity içe aktardı. Öneri: yolu proje köküne göre ya da `Temp/`'e yazsın; şimdilik görüntü alınca silinir.
- **Hareket eden ses kaynağı yok (2026-12-02):** `ISounds.PlayAt` sabit konumda çalar, `SoundHandle`'da konum yok; araç motoru gibi
  bir nesneyi izleyen 3D ses yazılamıyor. ~~Öneri: `PlayAttached` / `SetPosition`~~ **HaulHop'ta framework'e eklendi
  (2026-12-09, kullanıcı kararı: template'e geçmeden burada, template'te varmış gibi) → template'e taşınacak:** `ISoundEmitters`
  (`Attach`/`At` → `SoundEmitter`), `EmitterRunner` (menzil + histerezis + voice bütçesi + kare başına değişim sınırı),
  `SoundCue.DopplerLevel`, `AudioOptions.{MaxEmitterVoices, EmitterHysteresis, EmitterFadeSeconds, EmitterChangesPerFrame}`,
  `ListenerFollower.Position`, testler ve `Documentation~/Audio.md` "Sound emitters". Taşırken: `AudioInstaller` iki kayıt
  (`EmitterRunner` entry point, `ISoundEmitters` Scoped) ve `ListenerFollower`'ın `.AsSelf()`'i; `PlayAt`'in Doppler'i artık 0
  (voice'lar Unity varsayılanı 1'de kalıyordu). Ayrıntı `Audio.md` "Emitter'lar". Kullanıcının ambience notu (menzil dışı
  kaynak kapalı) aynı yoldan karşılanır; **voice'u devre dışı bırakma yöntemlerinin 6000.3 Profiler ölçümü hâlâ yapılmadı.**
- **`ControlSchemeTracker` klavyeye dönemiyordu (2026-12-09), yapılacak: template'e taşı:** HaulHop'ta `Assets/Framework`'te düzeltildi (`d4ffff7`). (1) Şema yalnız mevcut modun açık action'larının performed olayından algılanıyordu; karşılığı olmayan tuş ya da paylaşılan action'ı meşgul tutan başka cihaz klavyeyi görünmez kılabiliyordu: `InputSystem.onAnyButtonPress` de dinleniyor, ikisi aynı `Consider(device)`'a gider. (2) `Device` şema eşleşmeden atanıyordu, eşleşme tutmazsa o cihazın sonraki girdisi "aynı cihaz" diye atlanıyordu: artık yalnız şemaya çözülen cihaz atanır. Yalnız Editor'da denendi, gerçek kolla doğrulanmadı; sebep büyük olasılıkla bunlar ama kesin değil. Yukarıdaki "gürültüye açık" önerisi (bekleme süresi, eşik) açık kalır, ileride ele alınacak.
