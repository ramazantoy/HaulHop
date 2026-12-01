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

## M1b — el çizimi stil (2026-12-01)
Referans görsel yalnız stil referansı (repoya girmedi). Arka plan düz kahve (`--hh-bg`); kanyon illüstrasyonu ve 3D arka plan sonraki iş.

| Konu | Karar | Gerekçe |
|---|---|---|
| Sprite hattı | Krita 5.3 köprüsü (127.0.0.1:8765): `.claude/scripts/krita/run_ui.py <çıktı klasörü> [ad…]` (`k.py`, `kdraw.py`, `ui_lib.py`, `paper_lib.py`, `ui_sprites.py`). Sprite'lar beyaz/gri + şeffaf, sabit seed (tekrar üretilebilir); renk USS'te `-unity-background-image-tint-color`. İçe aktarma `.claude/scripts/UiSpriteImport.cs` (`ClaudeUiSprites.Import`, 9-slice sınırları sözlükte). Hedef `Assets/Game/UI/Sprites/` | Kurulu Krita 5.2.9 `paintLine` bilmez: portable 5.3.3 gerekir, yolu yerel notta (commit'li dosyada yok) |
| Fırçadan çıkış | Yalnız fırça "hep aynı doku" verdi. Butonlar **dikişli etiket plakası** (`Plate_Button_A/B/C`, yırtık kenar, kesikli iç dikiş), panel/kart **yırtık kâğıt levha + kalem kontur** (`Paper_Panel`, `Paper_Card`, gri doku: tint ile çarpılır, kontur koyu kahveye döner), çizgiler **kalem** (`Line_Underline/Divider`), slider izi **cetvel** (`Slider_Track`). Fırça yalnız logoda (Bungee glyph + kuru fırça dolgu) ve ikon çizgilerinde | Kullanıcı: "full brush" |
| Logo | HAUL (krem) / HOP (teal), ayrı sprite + her biri koyu gölge sprite'ı; yazı Bungee'den (başlıklarla aynı font), "KANYON CO-OP" yalnız referanstaydı (kimlik `Game.Identity.md`) | Oyun adı kilitli |
| Renk | `--hh-bg/paper/ink/ink-soft/ink-hover/accent/rust/teal/text/text-on-paper/muted/line` (`Base.uss`). Koyu plaka normal, sarı = odak/basılı | Tek vurgu: odak |
| Buton | Tüm `.unity-button` `Base.uss`'te ortak; `brush-a/b/c` sınıfı plaka varyantı (komşular damga gibi durmasın). Menü butonunda sağda ikon çocuğu (`menu-button__icon--*`). Odak sarıya döner | |
| Hover = odak | `HoverFocus` (menü kökünde, `PointerMoveEvent`): fare bir kontrolün üstünde hareket edince odak oraya geçer; duran fare odağı kumandadan geri almaz. Scroll view içindeki düz metin odak çekmez. Ayrı hover stili yok | Fare ve kumanda tek vurgu; tıklamadan renk değişsin |
| Varsayılan tema tuzağı | Default tema hover'da buton/dropdown girişine/slider izine ve tutamağına kendi arka plan rengini basar (şeffaf plaka sprite'ının kenar boşluğunda "kutu"). Hepsi `Base.uss`'te şeffaf sıfırlanır; çakışan seçici için sınıf ikilenir (`.a.a`). `:hover:enabled` gibi biçimler ayrıca yazılır | Gerçek fareyle doğrulandı |
| Dolgu çubuğu | Slider ve yükleme çubuğunun dolgusu düz renk çubuk (9-slice sprite uzayınca bozuluyordu); cetvel çizgisi sprite'ın ortasında, dolgu ve tutamak aynı eksende | Kullanıcı: "resim uzuyor gibi" |
| Sliced sprite | 9-slice'lı (sınırı olan) sprite'ta `background-size/position` yok sayılır: `Line_*`'ın sınırı yok | Play'de görüldü |
| Ayarlar sekmeleri | Görüntü / Ses / Genel (dil Genel'de; ileride başka ayar da buraya). Tek sayfa görünür, kaydırma yok. Sol/sağ sekme değiştirir ve odağı taşır (`NavigationMoveEvent`, saf `SettingsTabRule`), aşağı sayfaya girer, tıklama da seçer. Pencere yoksa Görüntü sekmesi yok. Başlık ve sekmeler ortalı. Sekme etiketleri `settings.display/audio/general`; ana ses satırı "Ana ses" ("Genel" sekmesiyle karışmasın) | Kumanda dostu; kullanıcı kararı |
| Krediler | `ScrollView` içinde sonsuz döngüyle yukarı kayan yazı (metin pencere yüksekliği kadar üstten/alttan dolgulu, alttan girer üstten çıkar, başa döner). Kaydırma `CreditsPresenter`'da, hız `CreditsConfig` asset'inde (`_scrollSpeed`), kural saf `CreditsScroll`. Fare tekerleği kapalı, kaydırıcı gizli, metin ortalı | Kullanıcı kararı |
| Çıkış onayı | `Paper_Card` üstünde, onaylandı | |
| Steam avatarı | `IPlayerProfile.Avatar` (`PlayerAvatar`: ham RGBA, motorsuz); `Game.Platform` motor referanssız olduğundan Texture2D'yi `MenuPresenter` kurar ve yok eder. `SteamPlayerProfile`: `GetLargeFriendAvatar`, hazır değilse `AvatarImageLoaded_t`, `PersonaStateChange_t` avatar değişimi. Avatar yoksa `profile--no-avatar` + yer tutucu ikon. Editor'da Mock: görülmez, Steam'de denenmedi | |

## Doğrulama notları
- Hover ve odak stilini görmek için: Play'de elemana ve alt elemanlarına `pseudoStates` (internal, reflection) ver, birkaç kare adımla, `resolvedStyle`'ı normal durumla kıyasla. Kare ilerletmeden okunan değer hep "normal" çıkar. Sanal fare `script run`'dan paneli tetiklemez.
- Play içinde sprite/USS yeniden import edilirse ağaç yeniden kurulur: Play'i yeniden başlat.
- Yükleme ekranı sahne hızlı yüklendiği için yakalanmaz: Play'de `loadingScreen`'den `loading--hidden/gone` sınıflarını kaldırıp ekran görüntüsü al (kalıcı değil).
- `capture game_view` UI Toolkit katmanını almıyor ve `save_path`'i `Assets/` altına yazıyor: ekran için Play'de `ScreenCapture.CaptureScreenshot(<scratchpad yolu>)` + bir kare adım.
- Play'de UXML/USS yeniden import edilirse Unity ağacı yeniden kurar, presenter'lar eski elemanlara bağlı kalır: stil değişikliğinden sonra Play'i yeniden başlat.
- Butonu sürmek: `NavigationSubmitEvent` (eleman hedefli), geri: `NavigationCancelEvent` odaklı elemana.
