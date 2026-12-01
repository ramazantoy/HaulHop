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
