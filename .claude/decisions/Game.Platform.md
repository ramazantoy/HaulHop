# HaulHop — mağazalar ve oyuncu profili

| Konu | Karar | Gerekçe |
|---|---|---|
| Mağazalar | Yayın yok. Steam entegrasyonu Spacewar (480) ile; template'in açılış kontrolü 480'i yalnız Development player'da kabul ettiği için Steam'li sürüm Development build'dir, dağıtılan Release build mağazasız (Mock). Epic backend'i kodda durur, yalnız derleme + test (kullanıcı Epic'i deneyemez) | Kendi AppId yok ve gerekmiyor; template iki mağazayı da taşıyor |
| Steam | Steamworks.NET `2025.162.1` (Epic'le birlikte derlenen son sürüm). AppId 480 (Spacewar), kalıcı | Yayın yok |
| Oyuncu profili | Oyun tarafında: `IPlayerProfile` + `PlayerProfileChanged` (`Game.Platform`, SDK'sız). `SteamPlayerProfile` (`Game.Steam` asmdef'i, `AF.Platform.Steam` ile aynı define kısıtı, kendi `GAME_STEAMWORKS` version define'ı): boot bitince `GetPersonaName`, `PersonaStateChange_t` ile ad değişimi; Steam başlamadıysa Steamworks.NET'in `InvalidOperationException`'ı yakalanır, ad yok. Editor ve mağazasız build'de `LocalPlayerProfile` ("Player"); Epic build'i de şimdilik Local. Avatar (M1b): `IPlayerProfile.Avatar` (`PlayerAvatar`, ham RGBA, motorsuz), Steam'de `GetLargeFriendAvatar` + `AvatarImageLoaded_t` + `PersonaStateChange_t`; `PlayerProfileChanged` ad ya da avatar değişince atılır, abone profilden okur | Template'te kullanıcı kimliği yok; framework burada yamanmaz |
| Epic | M0'da yok; ayrı küçük milestone (E1): EOS plugin tgz'sini kullanıcı indirir, `EpicPlayerProfile` yalnız derleme + test | Steamworks sürümü şimdiden uyumlu |

## Doğrulama notları
- Steam Development build'i (`ClaudeBuild.StoreDevelopment --args '["Steam"]'`, ~11 dk) exe yanına `steam_appid.txt` (480) ile
  Steam açıkken çalıştırılır; Player.log'da `Steam: started for app 480.`, menünün sağ üstünde Steam adı (M0, 2026-12-01).
- Development build ilk açılışta Windows Güvenlik Duvarı sorar (Pipeline runtime portu); yerel doğrulama için izin gerekmez.
- Build sırasında açık bir modal diyalog Editor'ı bekletir, `script run` zaman aşımına düşer ama istek kuyrukta kalır: diyalog
  kapanınca build kendiliğinden sürer.
