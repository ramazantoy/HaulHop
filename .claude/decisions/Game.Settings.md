# HaulHop — ayarlar

Template API'si: `Settings.md` (`IDisplaySettings`, `IAudioVolumes`); yeni manager yok. Kalıcılık: ekran ve ses
`local/device.json`, dil `saves/global.json`; ekran kapanınca `SaveGlobal()`, ayrıca quit/suspend.

| Konu | Karar | Gerekçe |
|---|---|---|
| Kalite seviyeleri | Mobile + Low, Medium, High (Standalone varsayılanı High). High = `PC_RPAsset` (gölge 150 m / 4096 / 4 cascade); Medium: gölge 80 m / 1024 / 2 cascade; Low: render scale 0,8, gölge 50 m / 512 / 1 cascade, yumuşak gölge yok (`PC_Medium_RPAsset`, `PC_Low_RPAsset`, aynı renderer). MSAA üçünde de kapalı | Kullanıcı kararı (2026-12-01). High'da MSAA kapalı olduğu için Medium'a eklenmedi (High'dan pahalı olurdu). İnce ayar görsel milestone'da |
| FPS sınırı | Dropdown: Sınırsız, 30, 60, 120, 144, 240 (`SettingsFormat.FrameRates`); VSync açıkken pasif | VSync kapalıyken menü boşuna sınırsız çizmesin |
| Varsayılanlar | Ekran ayarları + dört kanal 0,5; dil sıfırlanmaz | Buton ekranın tamamının altında |
| Doğrulananlar | Editor Play: kalite seçimi URP asset'ini değiştirdi, FPS 30 uygulandı, `device.json` yazıldı ve sonraki Play'de geri geldi | |
| Doğrulanamayan | Build'de kalıcılık, pencere modu ve çözünürlük (Editor uygulamaz): Development build M1'de kullanıcı kararıyla atlandı | |
