# HaulHop — template'e gidenler

Framework burada yamanmaz; bulunan sorun ya da eksik buraya yazılır, template'te düzeltilince `git cherry-pick -x` ile alınır ve satırın üstü çizilir.

- **Platform'da oyuncu kimliği yok (2026-12-01):** `Documentation~/Platform.md` "Not included: User identity". Oyun kendi
  `IPlayerProfile`'ını yazdı. Öneri: Platform sözleşmesi `IPlayerProfile { DisplayName, HasName }` + `PlayerProfileChanged`;
  her backend kaydeder (Mock sabit ad, Steam `GetPersonaName` + `PersonaStateChange_t`, Epic `UserInfo` login sonrası).
- **`SteamSession.IsRunning` internal (2026-12-01):** backend dışındaki kod Steam API'nin başlayıp başlamadığını soramıyor;
  oyun Steamworks.NET'in başlatılmamış API'de fırlattığı hatayı yakalıyor. Öneri: Platform'da `IStoreSession.IsRunning`
  (ya da profil sözleşmesiyle birlikte gereksiz kalır).
- **UXML Localization binding'leri doğrulanmıyor (2026-12-01):** `ReferenceValidator` serialize `LocalizedString` alanlarına bakıyor;
  UI Toolkit'te metin UXML `<Bindings>` ile bağlanınca kırık tablo/anahtar Play'e kadar görünmez. Oyun bunu testle kapattı
  (`MenuUxmlTests`). Öneri: validator `VisualTreeAsset`'leri klonlayıp `GetBindingInfos` ile `LocalizedString` binding'lerini kontrol etsin.
