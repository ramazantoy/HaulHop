# HaulHop — ağ

| Konu | Karar | Gerekçe |
|---|---|---|
| Ağ | Mirror, kendi milestone'unda. Steam transport'u Steamworks.NET tabanlı (FizzySteamworks): tek Steam SDK. ~~Mirror'ın kendi sahne yükleme ve `Instantiate` yolu template kurallarıyla çakışır; `Assets/` altındaki kodu tarayan validator'lar Mirror'ın kaynağını da görür. İkisi ağ milestone'unda çözülür~~ Çözüldü (M6, aşağıda) | Kullanıcı kararı; 2 kişilik host-client'a uygun, olgun |

## Kurulum (M6, 2026-12-06)
| Konu | Karar | Gerekçe |
|---|---|---|
| Sürüm ve yer | Mirror 96.11.6 (GitHub release'inin `.unitypackage`'ı, SHA-256 doğrulandı), gömülü paket `Packages/com.mirror-networking.mirror/` | `Assets/` altında framework'ün kod ve prefab taramaları Mirror'ın `Instantiate`/`LoadScene` çağrılarında build'i kırardı, istisna listesi yok. Unity 6000.3'te derlendi, Weaver çalışıyor |
| Çıkarılanlar | Examples, Hosting, Authenticators, Presets, ScriptTemplates, Edgegap/Encryption/SimpleWeb/Telepathy, `CompilerSymbols`. `Mirror.Transports.asmdef`'ten kaldırılan transport'ların referansı silindi | `CompilerSymbols` PlayerSettings'e `MIRROR*` define yazıyordu; `BuildChecks` her define'ı hata sayar. Güncellerken aynı liste uygulanır |
| Sahne ve kopya | `NetworkManager` sahne slotları boş, `autoCreatePlayer` kapalı, `dontDestroyOnLoad` kapalı, prefab spawn yok: ağdaki her şey sahne objesi. İleride spawn gerekirse `NetworkClient.RegisterPrefab` handler'ı `IObjectResolver.Instantiate` ile | `ISceneLoader` ve `IObjectResolver` kuralları korunur |
| Run In Background | Mirror'ın alanı kapalı; `NetSession` oturum boyunca açar, sonunda eski değeri yazar | İki pencerede odaksız taraf donup bağlantıyı düşürür |
| Kod | Mirror'a dokunan kod `Assets/Game/Mirror/` (`Game.Mirror`), ağsız kurallar `Scripts/Network/`. `Truck`/`Buggy` prefab'ları değişmedi: `Network/Prefabs/{Truck,Buggy}Net` variant'ları. Kurulum `.claude/scripts/NetLabSetup.cs` | `Game` asmdef'i Mirror'ı bilmez |
| İki pencere | Multiplayer Play Mode (Unity 6.3'te motorun içinde, paket 2.0.2): ana Editor host, sanal oyuncu client (`CurrentPlayer.IsMainEditor`); build'de `-netjoin` | Her denemede IL2CPP build'i yok |

## Yetki ve eşleme
| Konu | Karar | Gerekçe |
|---|---|---|
| Yetki | Sunucu (host) yetkili, client'ta tahmin yok: fizik, eklemler, mıknatıs yalnız host'ta | Oyunun özü fizik etkileşimi; hepsi tek dünyada. `PredictedRigidbody` Mirror'da deneysel. Gerçek ağda buggy ağır gelirse yalnız buggy'ye, taşınmıyorken client yetkisi Steam milestone'unda tartışılır |
| Transform | Kamyon, buggy, mıknatıs (dünya), tabla ve kol (yerel dönüş): `NetworkTransformUnreliable`, her aralıkta gönderim (`onlySyncOnChange` kapalı), dönüş sıkıştırması kapalı. `AddComponent` bileşeni client yetkili ve 50 ms aralıkla ekler: kurulum betiği ikisini de ezer | Yük ve mıknatıs aynı andan çizilmezse ya da dönüş yuvarlanırsa asılı yük titrer |
| Client görünümü | `VehicleBody.BecomeProxy` / `TruckCrane.BecomeProxy`: gövdeler kinematik, WheelCollider ve eklemler yok; teker sıkışması, direksiyon, vinç durumu ve yük SyncVar ile | |
| Komutlar | Tek `NetRoom`: `SeatCommand` unreliable `[Command(requiresAuthority = false)]`; eski sıra numarası atılır, anlık basışlar sayaçla (`PressCounter`), 0,5 sn sessizlikte araç park (`CommandInbox`) | Kayıp ve sırasız paket basış kaybettirmez, çift bastırmaz |
| Koltuk | Host varsayılan kamyon (`Network/NetLab.asset`), client öbür araç; host Tab ile takas eder | Vinç iki taraftan da denenir |
| Simüle gecikme | `Network` objesindeki `LatencySimulation.latency` (tek yön, ms) host'ta değiştirilir, client'a eşlenir | Sanal oyuncu penceresinde Inspector yok |

## Mirror tuzağı
Mirror sahne objesini kodla etkinleştirir; o etkinleştirme sırasında `Awake`'te hiyerarşiden ayrılan Rigidbody fiziğe hiç
girmiyor (mıknatıs havada donuk, eklem kuvveti 0; hata yok). `TruckCrane.Start` mıknatısı kapatıp açar.

## Ölçüm (2026-12-06, yalnız host, fizik elle adımlandı)
- Vinç buggy'yi aldı, yerden 3,6 m yukarıdaki konuma taşıdı ve bıraktı (kasanın kenarına yaslandı). Asılı yükün
  mıknatısa göre en büyük kare adımı host'ta 0,2 mm (eklemin kendi esnemesi: client için taban).
- `ClaudeValidate.All` 0/0, `ClaudeValidate.Release` 0 hata; testler `Tests/Network/` 29/29.

## Ölçüt (client'ta, henüz ölçülmedi)
Asılı yükün kare adımı < 1 cm, gözle titreme yok; "girdi → ekranda" 60 ms RTT'de (her yöne 30) ≤ ~150 ms, 120 ms RTT'de
sürülebilir. Son söz kullanıcının sürüşü.

## Steam lobisi ve transport (M7, 2026-12-07)
| Konu | Karar | Gerekçe |
|---|---|---|
| Transport | FizzySteamworks 6.0.1 (MIT, Fizz Cube Ltd; lisans dosyası paket klasöründe `com.mirror.steamworks.net/LICENSE`). Gömülü paket `Packages/com.mirror.steamworks.net/`; `FizzySteamworks.asmdef`'e Steam'li asmdef'lerle aynı define kısıtı eklendi (`GAME_STEAMWORKS`, `STORE_STEAM \|\| UNITY_EDITOR`), yoksa Steam'siz build'de derlenmez. Güncellerken bu iki satır korunur | Önce kendi transport'umuzu yazmıştık (M6 notundaki "lisans yok" yanlıştı: dosya repo kökünde değil paket klasöründeydi); kullanıcı kararıyla olgun kütüphaneye dönüldü, kendi kodumuz ve `SteamChannels`/`SteamConnectionTable` silindi |
| Seçim | `CoopSession` (root singleton, M8 A; eski `NetLaunch`): menü host/client, transport ve adresi yazar, `NetSession` kurucuda `TakeRequest` ile bir kez alır. Boşsa eski yol (MPPM / `-netjoin`, KCP). `FizzySteamworks` bileşeni `LatencySimulation.wrap` olarak çalışma anında takılır (`#if STORE_STEAM`), gecikme simülasyonu Steam üstünde de çalışır | Sahne KCP ile kurulu kalır, Steam'siz build'e Fizzy girmez |
| Lobi sözleşmesi | `ILobby` + `LobbyChanged` (`Game.Platform`, motorsuz). `SteamLobby` (`Game.Steam`): friends-only, 2 kişi; `game=haulhop` lobi verisi, `ready` üye verisi, `server` lobi verisi (sahip `PublishServer`); rich presence `connect = +connect_lobby <id>`. `LocalLobby` (Editor, Steam'siz build): tek oyuncu, `StoreAvailable=false`, Başlat KCP ile host | Aynı menü akışı Editor'da da sürülür |
| Sahip ayrılırsa | Steam lobiyi başka üyeye devreder; `SteamLobby` ilk sahibi hatırlar, sahip değişirse lobiyi kapatır (host çıkınca oyun biter) | İki kişilik oyunda ev sahibi yoksa oyun yok |
| Katılma | Misafir `ServerAddress`'i görünce (host oturumu açınca yayınlar) `CoopSession.Join` + NetLab. Davet: oyun içi arkadaş listesi (`InviteUserToLobby`, overlay yok), `GameLobbyJoinRequested_t` ve `+connect_lobby` komut satırı (`LaunchArgs`). Spacewar herkesle ortak: başka oyunun lobisine girilirse `game` verisi yoksa çıkılır | Overlay doğrudan açılan exe'de yok |
| Ayrılma | Esc (`Gameplay/Pause`) → `CoopExit.ToMenu` (M8 A; eski `NetSession.Leave`): **ağı sahne yüklemeden önce durdur**, lobiden çık, oturumu bitir, Menü'ye dön. Client bağlantısı koparsa (`NetSession.Lost`) aynı yol | Mirror `NetworkManager` yok olunca ağı kendiliğinden durdurmuyor: sahneden çıkınca sunucu açık kalıyordu (Editor'da görüldü). Yöneticisiz kalan `Dispose` statik `Shutdown` çağırır |
| Sahne | NetLab artık build listesinde, lobiden açılır (`Scenes.NetLab`) | Co-op parkuru ayrı bir milestone |

Doğrulama (Editor, 2026-12-07): Menü → Co-op → lobi → Başlat → NetLab host (KCP), `Leave` ile Menü'ye dönüş ve ikinci tur; her turda sunucu kapanıyor, 0 hata. Esc tuşu Editor'da CLI ile sürülemedi (sanal tuş oyuna ulaşmıyor): `NetSession.Leave` reflection ile çağrıldı.

## Steam'li iki kişilik deneme (2026-12-07, arkadaşla, Spacewar 480)
- Çalıştı: arkadaş host, kullanıcı client; lobi, katılma, Fizzy bağlantısı, sürüş. İlk iki build'de client boş sahne gördü:
  **Mirror hazır bir bağlantının sahne nesnelerini yalnız `conn.identity != null` ise gönderiyor** (`SetClientReady`);
  NetLab oyuncu spawn etmediği için host'ta `server ready ... observing 0 objects` yazdı, client'ta `NetRoom.netIdentity`
  hiç dolmadı (`isClient` NRE). Çözüm: her bağlantıya boş `NetPlayer` prefab'ı (`NetLabNetworkManager.playerPrefab`,
  `autoCreatePlayer`). `identity` setter'ı internal, ownership vermek ayrılışta nesneyi yok eder: oyuncu prefab'ı tek temiz yol.
- Host log'unda "Disconnected by server" client tarafında host'un kendi çıkışıdır (sunucu atmaz).
- Sürekli log: `Net: server connect/ready`, `client connected`, taşıma hataları (`NetLabNetworkManager`).
- Kalan cila: sahne açıldıktan P2P yol kurulana (`FindingRoute`) ve spawn gelene kadar client 2-3 sn boş sahne görüyor;
  bağlanırken yükleme ekranı/"bağlanıyor" gösterilmeli. HUD geçici debug metni, Esc'in build'de denenmesi, RTT/titreşim ölçümü
  (MPPM Adım 0) hâlâ açık.

## M8 Faz A — tek kişilik yol gitti, oturum temizliği (2026-12-08)
| Konu | Karar | Gerekçe |
|---|---|---|
| Tek kişilik | Ana menüde "Oyna" yok (buton, `menu.play` anahtarı, `Scenes.Gameplay`, `MainMenuPanel.Loading` silindi); giriş Co-op. `LocalLobby` Editor/Steam'siz build için kaldı, Başlat yine NetLab'e (KCP host) gider. Gameplay sahnesi dosya olarak ve build listesinde duruyor (parkur işi) | Oyun yalnız co-op |
| Oturum modeli | `CoopSession` (`Scripts/Network/`, motorsuz): `Role` (None/Host/Client), `Transport`, `Address`, bir kez alınan istek. `End()` = oturum bitti (her şey sıfır), `Interrupt()` = geçici kopma (istek düşer, rol ve adres kalır; E fazında kullanılacak). Koltuk ve `Partner` alanları ihtiyaç doğunca eklenir (B: koltuk, yeniden bağlanma milestone'u: partner) | Rol lobi üyeliğinden bağımsız |
| Tek çıkış | `CoopExit.ToMenu` (`Game` asmdef, `ICoopNetwork` üzerinden; `NetSession` uygular): sıra **ağ durur → lobi `Leave` → `CoopSession.End` → `Load<MenuState>`**. Menüden lobi paneli kapanınca da `Leave` + `End`. `NetSession.Stop` sonrası Mirror hâlâ aktifse `Log.Error` | Çıkışı kendi başına temizleyen yer, bir parçayı unutan yerdir |
| Davet mid-game | `SteamLobby` `IGameInProgress` (`Game.Platform`, `CoopSession` uygular) doluyken `GameLobbyJoinRequested_t`'yi yok sayar (log). `Game.Steam` `Game`'e referans vermez, bu yüzden arayüz Platform'da | Oyundayken kabul edilen davet lobiyi değiştirip oyuncuyu "lobide misafir, ağda host" bırakıyordu |
| Sızıntı denetimi | Menü açılırken `CoopSession` doluysa (`CoopLeakCheck`) `Log.Error` basar **ve** `End()` çağırır (oyuncu takılı kalmasın; hata yine konsolda görünür) | Başka bir çıkış yolu temizlemeden menüye düştü demektir |
| Kök neden (madde 5) | Client Esc ile çıkınca yalnız kendi lobisini bırakıyordu; host NetLab'de kalıp tek kişilik lobide `server` verisiyle duruyor, oyundayken daveti kabul edince lobi **misafir**, ağ **host** oluyordu. Oturum durumu `NetLaunch` + `NetSession` + lobi + Fizzy statikleri arasında dağınıktı, "bitti" diyen tek yer yoktu. Steam'siz yeniden üretilemedi (LocalLobby davet almaz): `SteamLobby` durum logları eklendi, düzeltmeyi iki hesapla denemek kullanıcıya kalır | |

Doğrulama (Editor, 2026-12-08): Menü → Co-op → Başlat → NetLab (host, sunucu açık) → `CoopExit.ToMenu` → Menü (rol None, sunucu ve client kapalı), iki tur üst üste, 0 error/warning. Testler: `CoopSessionTests` 8, `CoopExitTests` 3, `LocalLobbyTests` 6. Esc tuşu CLI ile sürülemedi (`ToMenu` reflection'sız doğrudan çağrıldı).

## Açık
- Client ölçümleri (RTT, girdi → ekran, yük titremesi) sayısal olarak alınmadı; ölçüt yukarıda.
- Steam: doğrudan açılan exe'de overlay yok, davet overlay'e dayanmamalı: oyun içi arkadaş listesi + `InviteUserToLobby`,
  rich presence ile katılma. Davet edilen oyunu önce kendisi açmalı (480 ile; denenmedi).
- ~~FizzySteamworks lisansı~~ MIT, kullanılıyor (yukarıda). Steam üzerinden gerçek bağlantı iki hesapla denenmedi.
- ~~Steam'li iki kişilik deneme~~ yapıldı (yukarıda); davet overlay'siz akışı ve host çıkınca menüye dönüş işledi.
- ~~NetLab'de menüye dönüş~~ Esc ile var. Duraklatma menüsü yok.
- **Yeniden bağlanma ve host save'i (M8'den sonra, ayrı milestone; 2026-12-08):** oturum tamamen düştükten sonra client'ın aynı koltuğa dönmesi ya da host'un oyunu sonradan açması host'un kaydını ister. Anlık fizik durumu (konumlar, asılı yük, mıknatıs eklemi) kaydedilmez: eklem ve yük titremesi yüzünden aynı sahne birebir kurulamaz. Durak (checkpoint) bazlı: host bir durağı geçince ilerleme (durak, taşınan yükler, araç seçimleri) `Savable<TData>` ile yazılır, yüklemede araçlar son durağın başlangıcına konur. M8 yalnız zemini hazırlar (koltuk ve rol lobiden bağımsız, geçici kopma ile oturum sonu ayrı).

## M8 Faz B — lobide araç seçimi (2026-12-08)
- Araç `LobbyVehicle {None, Truck, Buggy}` üye verisi (`vehicle`, `ready` gibi). `VehiclePickRules`: aynı araç iki kişide olmaz; çakışmada lobi sahibi kazanır, misafir bırakır (`GuestMustYield`) ve hazırlığını geri çeker.
- `LobbyRules.CanStart`: sahibin aracı seçili, iki üyede farklı araç. Misafir araçsız hazır olamaz (hazırı geri alabilir).
- Host'un koltuğu lobiden gelir: `LobbyPanel` → `CoopSession.Host(transport, SeatRules.Of(vehicle))` → `NetSession.HostSeat` → `NetHostDrive`. NetLab'de Tab ile araç takası yok (oyunda araç takası mekaniği yok; ileride gelirse farklı bir mekanik olarak eklenir). `SwitchVehicle` action'ı VehicleLab/CourseDrive için kalır.

## M8 Faz C (kısmi) — birlikte başlama (2026-12-08)
- `RoomPhase {Waiting, Running}` (`NetRoom` SyncVar, host yayınlar). `RoomPhaseRule.Of(clientSeated, clientReady)`: Running yalnız ikinci oyuncu bağlı **ve** dünyası geldiğini söylemişse (client `NetRoom` hazır olunca bağlantı başına bir kez reliable `CmdReady`).
- `Waiting`'de host dahil iki araç ve vinç park (`NetHostDrive.Tick`); kamera (`Look`) serbest, yani host etrafa bakabilir ama hareket edemez. Client düşerse ready silinir, Waiting'e döner.
- UI: `WaitingNotice` (ControlHints belgesinde) "Diğer oyuncu bekleniyor" + 1-2-3 nokta animasyonu (`WaitingDots`), üst ortada tek plaka.
- Açık: gerçek yükleme perdesi/aşamaları (client'ın boş sahne görmesi) bu fazın kalanı.
- **Yükleme perdesi (Faz C):** `ILoadingCurtain` (`LoadingScreen` uygular): `Hold()` handle'ı canlıyken loader'ın `Hide`'ı perdeyi kaldırmaz (son handle bırakılınca kalkar), `SetStage(textKey, progress)` yükleme ekranında satır + çubuk. `NetLoadingStages` (NetLab scope entry point) client'ta **kurucuda** hold alır (loader Hide'dan önce); `ClientStageRule`: Connecting (bağlanılıyor) → World (dünya alınıyor) → Starting (başlıyor) → Done (`RoomPhase.Running`, perde kalkar). Scene kapanınca/Dispose'ta hold bırakılır. Host perdede beklemez, kendi dünyasını ve bekleme yazısını görür.
- Eksik: Steam `FindingRoute` aşaması (Steam testi ertelendi), bağlanma zaman aşımı (Faz E), iki pencerede client perde akışının elle doğrulaması.

## M8 Faz D (D1+D2) — pause oyuncuya özel bir game state (2026-12-08)
- **Dünya durmaz.** Co-op'ta `IPauseService`/`timeScale 0` kullanılmaz (host'ta fizik karşı oyuncuyu da dondurur); Steam overlay'in otomatik pause'u kapalı (`PauseOnOverlay = false`), overlay açılınca `OverlayPauseRoute` yalnız oyuncunun kendi pause'unu açar (kapanınca devam ettirmez). Template'in pause kuralı yerel pause'lar için geçerli; CLAUDE.md'ye dokunulmadı.
- **`PausedState`** oyunun state'i (`GameRootScope`'ta kayıtlı, `InputModes`: `ForState<PausedState>(Paused)`). `ICoopPause` (`CoopPause`): `Open` yalnız `PlayingState` + geçiş yokken, `Close` geri; `Changed(bool)`. `NetLabDrive` Drive modunu yalnız pause kapalıyken ister (istek state modunu ezerdi). Yükleme perdesi arkasındaki client'ta Esc eskisi gibi menüye çıkar.
- **Kural: paused = kendi koltuğu durur.** `SeatControlRule`: running ve paused değilken girdi geçer, değilse `Parked`/`Idle` (el freni açık, vinç sabit; mıknatıstaki yük tutulur). Host pause'u → host koltuğu, client pause'u → client koltuğu; ötekinin dünyası akar. Duran araç korumasız (itilir, vinçle kaldırılır).
- **Ağ:** pause bir olay değil durum; `SeatCommand.Held`'e `PausedFlag` (4), client her komutta taşır (kayıp paketi sonraki düzeltir, eski paket sıra kontrolüyle atılır). `CommandInbox.Paused` en yeni komuta bakar; **sessizlik pause sayılmaz** (o Faz E'nin bağlantı kopma yolu). Görünürlük: `NetRoom` `_hostPaused/_clientPaused` SyncVar'ları; `PartnerPausedNotice` "Arkadaşın duraklattı".
- Geçici: pause paneli (D3) gelene kadar pause'u `UI/Cancel` kapatır (`NetLabDrive`).
- **Pause menüsü (D3, 2026-12-08):** `UI/Pause/Pause.uxml` kendi `UIDocument`'i (sort order 10) ve kendi `UiStack`'i (`InputModes.Paused`); `PauseInstaller.Register` (Game asmdef) stack, host, prompt bar, `SettingsPresenter` ve `PausePresenter`'ı bağlar (hepsi `WithParameter(pauseDoc)`; NetLab'in HUD belgesine karışmaz). `PausePanel` yığının tabanı: Back (Esc/B) = devam; `Ayarlar` ve `Ana menü` (evet/hayır onayı) üstüne biner; pause kapanınca yığın boşalır. Ana menüye dönüş `CoopExit.ToMenu`. Ayarlar ekranı `UI/Settings/Settings.uxml` template'i (menü ve pause aynı); `TemplateContainer` USS'te tam ekran + `picking-mode="Ignore"`. Eski "geçici UI/Cancel" yolu kalktı.
- Eksik: gamepad Start ile pause (şimdilik yalnız Esc açar, B/Esc kapatır), pause'dayken kontrol ipucu/debug HUD gizleme, iki pencerede doğrulama.

## M8 Faz E — anlık kopma ve bağlantı koptu (2026-12-08)
| Konu | Karar | Gerekçe |
|---|---|---|
| Kural | Saf `LinkWatch` (`Scripts/Network/`): `Ok / Stalled / Lost / Failed`. Sessizlik `StallSeconds` (1 sn) aşınca `Stalled` (geri dönebilir); transport düşünce `Lost` (daha önce bağlanmıştı) ya da `Failed` (hiç bağlanmadı). `Lost`/`Failed` kalıcı: yeni bağlantı yeni oturumdur | Sessizlik yalnız bant açar, bitişe transport zaman aşımı karar verir; modal titremesin |
| Kaynak | Sessizlik = Mirror'ın `NetworkConnection.lastMessageTime`'ı (`Time.time` ile aynı saat). Client `NetworkClient.connection`, host `NetLabNetworkManager.RemoteConnection`. `NetLabDrive` (`ILinkSource`) her kare günceller. Host'un linki hiç `Lost` olmaz: bağlantı yok = bekleme odası (`RoomPhase.Waiting`), düşen client = koltuk boşalır (E öncesi de böyleydi) | NT her aralıkta mesaj yolladığı için sessizlik güvenilir sinyal |
| Süreler | `NetLabConfig`: `_stallSeconds` 1, `_connectionTimeout` 20 (KCP `Timeout`), `_connectTimeout` 25 (Fizzy `Timeout`). KCP ayarı `Awake`'te okunduğundan `NetSession.UseTransport` değeri yazıp `Awake`'i `SendMessage` ile yeniden çalıştırır (bağlantı yokken). Steam'in bağlıyken zaman aşımı (`TimeoutConnected`, global, yeni bağlantılara) `ITransportRoute.SetDropTimeout` ile (aşağıda) | Varsayılanlar (KCP 10 sn) kısa bir kopmayı oyun sonu sayıyordu |
| Park | Yeni bayrak yok: `CommandInbox` 0,5 sn sessizlikte koltuğu park eder (bant 1 sn'de açılır) | D'deki yol yeterli |
| Otomatik menü | `NetSession.Lost` ve `NetLabDrive`'daki otomatik `ToMenu` kalktı; yerine modal. Perde arkasında Esc yine menüye çıkar | Madde 4 |
| Yapılmadı | `CoopSession.Interrupt()` kullanılmadı, `Partner` alanı eklenmedi: host oturumda kalır, client modal'dan `End` ile çıkar; ikisi yeniden bağlanma milestone'unun | Ölü kod olurdu |

Doğrulama (Editor, 2026-12-08): Menü → `CoopSession.Join(Kcp, 127.0.0.1)` → NetLab, host yok: client hemen düşer, perde kalkar, "Bağlanılamadı" modal'ı, Ana menü düğmesi Menü'ye döner (rol None, 0 error, sızıntı denetimi sessiz). `LinkWatchTests` 7. **Elle denenmedi (iki pencere/Steam):** `Stalled` bandı, `Lost` metni, host'ta client düşünce Waiting, gerçek 20 sn zaman aşımı.

### Steam yol arama aşaması ve zaman aşımı (2026-12-08)
- `ITransportRoute` (`Game.Platform`, motorsuz): `FindingRoute` ve `SetDropTimeout(seconds)`. Game.Mirror Steamworks'ü bilmez; Steam'i `Game.Steam/SteamTransportRoute` bilir (`SteamNetConnectionStatusChangedCallback_t`: bir bağlantı `FindingRoute` durumundayken `FindingRoute` true, bağlanınca ya da ölünce düşer; `TimeoutConnected` Global scope, ms). Steam dışı yollar `NoTransportRoute` (hep false, zaman aşımı yok sayılır); `GameRootScope` her dalda birini kaydeder. Callback'ler Steam backend'in pompası ile işler, bu yüzden sınıf boot'tan sonra başlar.
- `ClientStageRule.Of(..., findingRoute)`: bağlantı kurulana kadar `FindingRoute` ("Yol aranıyor" / "Finding a route", `loading.route`, çubuk 0,65), sonra World. `NetSession.UseTransport` Steam'de `SetDropTimeout(ConnectionTimeout)` çağırır, `NetLoadingStages` `FindingRoute`'u okur.
- **Denenmedi:** Steam'li iki hesapla yol arama satırının görünmesi ve 20 sn'lik zaman aşımının gerçekten uygulanması (yalnız derleme, `ClientStageRuleTests` 5 ve validator).

## N1 — ağ cilası (2026-12-17)
- **Dünya aşaması zaman aşımı:** `ClientStageWatch` (saf, `Scripts/Network/`): bağlantı kurulu ama dünya/başlangıç gelmiyorsa `World` + `Starting` süresi toplanır, `NetLabConfig._worldTimeout` (30 sn) aşınca `NetLoadingStages` `NetLabDrive.GiveUp()` çağırır: ağ durur, `LinkWatch.Abandon()` → `Failed` ("Bağlanılamadı" modal'ı), perde kalkar. Bağlanma aşamaları sayılmaz (kendi transport zaman aşımı var).
- `NetLabNetworkManager.OnServerDisconnect`: `RemoteConnection` olmayan (eski) bağlantının geç düşmesi `ClientLeft` atmaz; geç gelen düşüş yeni oyuncunun koltuğunu silmesin. Bağlantı olayları log'a düşer; `LinkLostPresenter` modal açarken `Log.Info` basar.
- Yapılmadı: host'un bilerek çıkışını client'a ayrı bildiren mesaj (Mirror kapanışında mesaj boşalmayabilir, iki pencereyle denemeden eklenmez); host'ta "Arkadaşın ayrıldı" notu (yeni yerelleştirme anahtarı ister, `unity-translate`). İkisi deneme sonrası.
- Testler: `ClientStageWatchTests` 5, `LinkWatchTests` +2. Elle denenmedi: gerçek zaman aşımı (iki pencere).

## M12 F1 — durak bazlı host save'i (2026-12-20)
- `CoopCampaign : Savable<CoopCampaignData>` (`Scripts/Network/`, root'ta singleton, Global doküman, key `coop.campaign`; alanlar `station`, `elapsed`). `ICoopCampaign` public: `NetHostDrive` (`Game.Mirror`) internal görmez. Yalnız host makinesi okur/yazar. Fizik, kalas/kasa, mekanizma ve kol durumu kaydedilmez; yükleme o durağın girişinden taze başlar.
- Yazma: `NetHostDrive.Tick` `IRespawn.StationsCleared` kayıttan büyükse `Advance(station, Elapsed)` + `Save()` (`SaveGlobal().Forget()`); `Advance` yalnız ileri gider. Bitişte `Reset` + `Save` (bir kez). Çıkışta ayrıca yazılmaz (suspend/quit değişen global'i yazar).
- Yükleme: ilk host tick'inde kayıt varsa `IRespawn.Resume(station)` → `CourseProgress.Restore` (iki aracın `_truck/_buggy`'si o durağın giriş checkpoint'i, geri gitmez), `RunClock.Resume(elapsed)` (yalnız `Elapsed == 0` iken), iki araç `PutBack` ile girişe konur. Client'a ek mesaj yok: konum ve süre `NetRoom`'dan eşlenir. `SpawnRespawn` (NetLab): `StationsCleared` 0, `Resume` no-op.
- Lobi: owner için `Baştan başla` (`lobbyFreshButton`, kayıt varken görünür; `Reset` + `Save`) ve durum satırının altında "Kayıtlı ilerleme: durak N". `Başlat` kayıt varsa devam eder. Görünürlük kuralı `CampaignChoice` (saf, testli). Anahtarlar `lobby.fresh`, `lobby.progress` (UI tablosu, TR/EN).
- Testler: `CoopCampaignTests` 6, `CourseProgressTests` +3, `RunClockTests` +2, `CampaignChoiceTests` 3. `Game.Tests.asmdef`'e `AF.Save`, VContainer ve `Newtonsoft.Json.dll` referansı eklendi.
- Açık: F2 (client'ın "Yeniden bağlan" düğmesi), durak ortasında kayıt, elle deneme. Yukarıdaki "Açık" listesindeki host save'i maddesi bununla kapandı.

## Ping göstergesi ve debug HUD (2026-12-21)
- **Kaynak:** Mirror'ın kendi ölçümü: client `NetworkTime.rtt`, host `NetLabNetworkManager.RemoteConnection.rtt` (0,1 sn'de bir unreliable ping/pong, ~5 sn EMA, transport'tan bağımsız, `LatencySimulation`'ı içerir). Transport ölçümü seçilmedi: KCP'de public RTT yok, Steam'in ölçümü yalnız Steam'de ve `Game.Mirror` Steamworks'ü bilmez. `IPingSource` (`NetLabDrive` uygular): `Linked` + `RttSeconds`.
- **Kural:** saf `PingDisplay.Of(rtt, fairMs, poorMs)`: rtt ≤ 0 örnek yok; bant yuvarlanmış ms'ye göre (< 80 iyi, < 150 orta, üstü kötü). Eşikler ve yenileme süresi (0,5 sn) `NetLabConfig`'te. Testler: `PingDisplayTests` 10. Herkese açık (debug'a bağlı değil).
- **Debug HUD:** `NetLabHud` yalnız Editor ve Development build'de (`DebugDisplay.Enabled`: `UNITY_EDITOR || DEVELOPMENT_BUILD`, yeni define yok); Release/mağaza build'inde entry point kurulmaz ve `_hud` GameObject'i kapatılır. `Enabled` const değil property (const, iki build'de de CS0162 verirdi).
- **Denenmedi:** iki oyunculu Play'de ping değerinin ve renk bandının gerçek görünümü, Development build.

## Host'ta "Arkadaşın ayrıldı" ekranı (2026-12-21)
- **Sorun:** client düşünce host'ta yalnız "Diğer oyuncu bekleniyor" kalıyordu (host'un `LinkWatch`'u bilerek hiç `Lost` olmaz); arkadaşını geri çağırmanın yolu yoktu.
- **Kural:** saf `PartnerWatch` (`Scripts/Network/`): host, partner bir kez bağlandıktan sonra bağlı değilse ve parkur bitmediyse `Gone`; geri gelince biter; hiç bağlanmamış oda ya da client için hep false. `NetLabDrive` `IPartnerPresence`'i uygular. Testler `PartnerWatchTests` 7.
- **Ekran:** `PartnerLeftPresenter` + `PartnerLeftPanel` (`Pause.uxml` `partnerLeftPrompt`, Modal, Back yok sayılır). `LinkLostPresenter` kalıbı: açık pause kapanır, yığın boşalınca tek panel olarak itilir. Düğmeler "Tekrar davet et" (`ILobby.Invite`, durum satırı "Davet gönderildi", tekrar basılabilir) ve "Ana menü" (`CoopExit.ToMenu`, onaysız). Partner geri bağlanınca kendiliğinden kapanır; `WaitingNotice` ekran açıkken gizli.
- **Davet kime:** client lobiden ayrıldığı için (`CoopExit`) partner (id, ad) lobide hâlâ üyeyken hatırlanır. Bilinmiyorsa ya da `LocalLobby`/KCP'de düğme kapalı, odak Ana menü'de.
- **Zaman aşımı yok:** host'u kendiliğinden atmak beklemeyi bitirir, kazandırdığı bir şey yok; ilerleme durak bazlı kayıtlı.
- **Denendi (Editor, sanal client):** ilk beklemede panel yok; düşünce panel açık, bekleme yazısı gizli, input modu `drive → paused`, odak Ana menü; geri gelince kapanır; ikinci düşme yine açar; Ana menü → Menü. **Denenmedi:** iki pencere/Steam'de gerçek düşme, davetin partnere ulaşması, açık pause ile düşme (kod yolu `LinkLostPresenter`'la aynı), client'ın davetle aynı dünyaya oturması.
- N1'deki "host'ta Arkadaşın ayrıldı notu" maddesi bununla kapandı.

## Baştan sona iki kişilik oturum (2026-12-26, Steam, Spacewar 480)
- Arkadaş host, kullanıcı client; parkur bitişe kadar oynandı, kullanıcı sorun bildirmedi. Kaynak: iki tarafın `Player.log`'u.
- **Loglarda görülen:** davetle katılma (`GameLobbyJoinRequested_t`), `FindingRoute` → bağlantı, birden çok pause aç/kapa, host'ta durak kayıtları, iki tarafta sonuç penceresi (`FinishPresenter`), iki tarafta temiz çıkış. Oyun hatası, exception ve beklenmedik kopma yok; tek uyarı Pipeline'ın port dosyası izni.
- **Hâlâ denenmedi:** "Bağlantı zayıf" bandı ve 20 sn zaman aşımı, host'ta "Arkadaşın ayrıldı" ekranı ve yeniden davet, kayıttan devam. Ping ve gecikme sayıları loga yazılmıyor, ölçüm açık.
- **`-nohud`:** `DebugDisplay.Enabled` bu argümanla Development build'de (ve Editor'da) false; kayıt almak için. Steam'li build Development olmak zorunda, HUD başka türlü kapanmıyordu.
- **README klipleri** (`Media/`): Editor'da duraklatılmış Play + `Step`; her adımdan sonra `VehicleBody.Drive` / `TruckCrane.Operate` çağrısı host'un `Parked`'ını ezer, koltuk ya da client taklidi gerekmez. Duraklatılmış `Step`'te kare 0,02 sn'dir (`captureDeltaTime` etkisiz). Kalas klibi iki denemede yuvaya oturmadığı için çekilmedi.
