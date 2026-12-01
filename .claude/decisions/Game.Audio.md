# HaulHop — ses

Template API'si: `Audio.md` (`IMusic`, `ISounds`, `SoundCue`, `GameMixer`); yeni manager yok.

| Konu | Karar | Gerekçe |
|---|---|---|
| Config | `Assets/Game/Audio/MenuAudio.asset` (`MenuAudioConfig`): müzik, fade (giriş 1 sn, çıkış 1,5 sn), Focus/Confirm/Back cue'ları, odak sessizlik penceresi 0,25 sn; `MenuScope` alanı | Ayarlanabilir sayılar asset'te |
| Menü müziği | `MenuMusic` Menu açılınca çalar, sahne yüklemesi başlayınca (`SceneLoadingChanged`) perdenin altında söner. Gameplay şimdilik sessiz; oynanış milestone'u kendi parçasını `IMusic.Play` ile verir. Menu'ye dönüşte yeniden başlar | Müzik menüye ait. Scope dispose'unda durdurulmuyor: uygulama kapanırken müzik sahne scope'undan önce yok edilebilir |
| Arayüz sesleri | `MenuSoundsPresenter` (kökte TrickleDown): odak → Focus; buton/toggle/dropdown submit ya da tık → Confirm; geri butonları ve `NavigationCancel` → Back. Cue'lar UI grubunda, `PlayWhilePaused` | Ekranlar odağı taşımadan önce kapı kapanır |
| Odak kapısı | `UiSoundGate`: menü açılışı, basma ve pointer-down sonrası pencere içinde odak sesi yok. Fare üzerine gelmede ses yok | Kodun verdiği odak duyulmamalı; hover görsel revizyonda |
| Seviye varsayılanı | Ayarlar'daki Varsayılanlar dört kanalı 0,5'e çeker (`AudioChannels.DefaultVolume`). **İlk açılış hâlâ 1:** framework'te sabit, `Game.Template.md` | Kullanıcı kararı (2026-12-01) |
| Dosyalar | `Music/ChillMenu.wav` (Not Jam Music Pack, CC0; itch ücretsiz indirme), `Ui/tick_001`, `confirmation_001`, `back_001.wav` (Kenney Interface Sounds, CC0; [GitHub kopyası](https://github.com/Calinou/kenney-interface-sounds)). Atıf `Credits.txt`'de. Müzik Streaming + Vorbis, UI Decompress On Load + ADPCM; `*.wav` LFS | Kullanıcı: indirme inisiyatifi Claude'da (2026-12-01); lisans CC0 şartı aynı |
| Döngü | Parçanın başında ~0,4 sn, sonunda sönümlenerek ~1,4 sn sessizlik; 80 sn olarak olduğu gibi bırakıldı | Kırpmak ölçü hizasını bozabilir |
| Testler | `UiSoundGateTests` (3). Karşılaştırma ters çevrilince 3'ü kırıldı | |
