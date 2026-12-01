# HaulHop — arayüz

| Konu | Karar | Gerekçe |
|---|---|---|
| Arayüz | UI Toolkit (UXML/USS + düz C# presenter); uGUI Canvas yok | Kullanıcı kararı (yeni UI sistemi) |
| Menü | Menu sahnesinde tek `UIDocument`; ekranlar (ana, ayarlar, krediler, çıkış onayı) aynı UXML'de, geçiş USS sınıfıyla; presenter'lar entry point | Tek panel, odak ve navigasyon tek yerde |
| Font | Başlık Bungee Regular, metin Rubik Regular/SemiBold (Google Fonts, OFL; `OFL.txt`'ler `Assets/Game/UI/Fonts/`'ta) | Kullanıcı kararı (2026-12-01): LiberationSans fazla sıradan; tabela/şantiye havası + okunaklı gövde, Türkçe karakter tam |
| Yapı | `Assets/Game/UI/`: `HaulHopPanel.asset` (Scale With Screen Size 1920×1080, match 0.5), `HaulHopTheme.tss` (Unity'nin `unity-theme://default`'u + `Base.uss`), `Base.uss` (renk değişkenleri `--hh-*`, kontrol stilleri), `Menu/Menu.uxml` + `Menu.uss`. Kod `Scripts/Menu/`: `MenuScope` (UIDocument + Credits.txt), `MenuPresenter`, `SettingsPresenter`, `CreditsPresenter` (`IMenuPanel`), `ScreenView` (ekran geçişi), saf `MenuBackRule`, `SettingsFormat` | Default tema import edilir: dropdown popup'ı ve scroller'ın tüm parçaları sıfırdan stillenmeden çalışsın |
| Ekran geçişi | `screen--hidden` (opacity + scale, 0,18 sn) → süre bitince `screen--gone` (display none; gizli ekran odak almaz). Açarken `gone` hemen, `hidden` bir sonraki karede kalkar | `display:none`'dan çıkan elemanda transition aynı karede çalışmaz |
| Back | `NavigationCancelEvent` kökte (Esc, pad B; UI map'i input modu açar); input action aboneliği yok. Çıkış onayı açıkken menü butonları `SetEnabled(false)` | UI Toolkit'in kendi navigasyon olayı; onay açıkken arkadaki butona odak gitmesin |
| Metin | Statik metin UXML'de `LocalizedString` binding'i (`table="UI" entry="<anahtar>"`). Kodun ürettiği seçenekler (pencere modu) `UiText` anahtarlarıyla, `LocaleChanged`'de yenilenir. `MenuUxmlTests`: koddaki her eleman adı UXML'de, her binding ve `UiText` anahtarı en/tr dolu | Template validator'ı UXML binding'ini görmüyor (`Game.Template.md`) |
| Stil tuzakları | Default temanın `:focus:enabled` ve `--horizontal` seçicileri bizimkini ezer: odak ve slider kuralları o seçicilerle ya da kendi sınıfımızla (`hh-slider`) yazılır. Slider kuralı `.unity-base-slider__*`'e genel yazılmaz: scroller da içte Slider kullanır | Play'de görüldü (mavi odak, ince tutamak, bozuk scroller) |
| Font asset | TextCore `FontAsset`, dinamik atlas (`*_SDF.asset`); `m_ClearDynamicDataOnBuild` açık. Editor'da Play atlasa glyph ekler: diff'te font asset değişikliği beklenir | Build'e yalnız kaynak TTF girer |

| Yükleme ekranı (2026-12-01) | `Scripts/Loading/LoadingScreen` (`ILoadingScreen`) root prefab'ın çocuğu, kendi `UIDocument`'i (aynı panel, sort order 100), `UI/Loading/`. USS sınıfıyla 0,25 sn fade, tween yok; document kökü `loading-root` (absolute) + `pickingMode` Ignore | Aynı paneldeki ikinci document menünün yerleşimini bölmesin, gizliyken tıklamayı yutmasın |
| Ayarlar ve sesler (2026-12-01) | FPS satırı → `Game.Settings.md`; menü sesleri `MenuSoundsPresenter` → `Game.Audio.md` | |

## Doğrulama notları
- `capture game_view` UI Toolkit katmanını almıyor ve `save_path`'i `Assets/` altına yazıyor: ekran için Play'de `ScreenCapture.CaptureScreenshot(<scratchpad yolu>)` + bir kare adım.
- Play'de UXML/USS yeniden import edilirse Unity ağacı yeniden kurar, presenter'lar eski elemanlara bağlı kalır: stil değişikliğinden sonra Play'i yeniden başlat.
- Butonu sürmek: `NavigationSubmitEvent` (eleman hedefli), geri: `NavigationCancelEvent` odaklı elemana.
