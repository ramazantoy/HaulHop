# HaulHop — araçlar (M4a, 2026-12-02)

Araç fiziği parkurdan, ağdan, modelden ve sesten bağımsız, izole bir laboratuvar sahnesinde oturtulur. Kod
`Assets/Game/Scripts/Vehicles/` (`HaulHop.Vehicles`), laboratuvar `Scripts/VehicleLab/` (`HaulHop.VehicleLab`), asset
`Assets/Game/Vehicles/`, sahne `Scenes/VehicleLab.unity` (build listesinde değil).

| Konu | Karar | Gerekçe |
|---|---|---|
| Bölme | M4a hareket (bu dosya), M4b ses, vinç M5. Gerçek model ve parkura bağlama sonraki fazlar | Kullanıcı kararı (2026-12-02) |
| Yaklaşım | İki teker yaklaşımı aynı sahnede denendi: kendi raycast süspansiyonumuz ve WheelCollider. Seçilen WheelCollider; raycast kodu silindi (aşağıda) | Kullanıcı: "ikisini de izole scene'de deneyelim" |
| Yapı | `VehicleBody` (Rigidbody, girdi → `Drivetrain`/`Steering` → `WheelColliderWheels`, telemetri), `BuggyAbilities` (zıplama/nitro/havada kontrol), `ChaseCamera`, `VehicleInputReader` (`IVehicleInput`) | |
| ~~Raycast backend~~ | ~~Teker başına sphere cast, yay-sönüm + bump stop, hızı bir adımda sıfırlayan tutunma~~ Silindi (2026-12-02, kullanıcı onayı). Bulgu: süspansiyon kuvveti gövde yönünde uygulanınca öne yatmış gövde düz zeminde kendini itiyordu (zemin normali boyunca uygulanmalı) | Kıyası kaybetti |
| WheelCollider | Collider merkezi = süspansiyon üstü, `Travel` = suspensionDistance; yay/sönüm/targetPosition ve iki friction eğrisi config'te; el freni arka yan stiffness'ı `HandbrakeSideGrip` ile çarpar. Anti-roll kendi formülümüz (`AntiRoll`). Substep 5 m/s altında 12, üstünde 15 | |
| Config | `Truck.asset`, `Buggy.asset` (`VehicleConfig`), `BuggyAbilities.asset`, `ChaseCamera.asset`. Kamyon 6 t, 6 teker (ön dönen, dört arka çeker), 16 m/s; buggy 900 kg, 4 teker (arka çeker), 26 m/s, nitro +8 m/s. Ölçüler `VehicleSizes` ile aynı (3,44×3,3×6,3 / 2,52×1,9×3) | Başlangıç değeri; sürülerek ayarlanır |
| Input | Gameplay map'ine Throttle, Steer, Handbrake, Jump, Nitro, SwitchVehicle, ResetVehicle. `InputModes.Drive` (imleç kilitli). Tuş ipuçları laboratuvarda yok | Laboratuvar dev aracı |
| Laboratuvar | Tümsek sırası, 10/20/30° rampa, 0,3/0,6/1 m basamak, 12° rampayla 8 m (parkurun yarığı) ve 12 m boşluk, 4 m ve 3 m koridor, slalom, 15° yan eğim. Tab araç, Backspace başa; -30 m altı kendiliğinden başa. Sol üstte dev göstergesi (UI Toolkit, sayılar; yerelleştirilmez) | |
| **Seçim (2026-12-02)** | **WheelCollider.** Kullanıcı ikisini sürdü: raycast "yapmacık", WheelCollider doğal | Raycast'in tutunması yan hızı bir adımda sıfırlıyor (kayma açısı ilerlemesi yok, "raydaymış" his); WheelCollider'ın kayma eğrisi bunu doğal veriyor. Aynısını raycast'te yazmak WheelCollider'ı yeniden yazmak olurdu |
| Çekiş kontrolü (2026-12-03) | Çekişli teker başına `TractionControl`: ileri kayma hedefi (0,3) aşınca motor payı aşım × 20/sn kısılır, tutunca 2/sn geri gelir; geride ters işaretli kayma sayılır. Ayarlar `VehicleConfig`'te, `TractionCut` 0 kapatır | Buggy'nin arka tekerine 3150 N istenirken yük ~2080 N: teker kayma 0,98'e çıkıp eğrinin asymptote'una (0,5) düşüyordu, 2 sn'de 5,8 m/s. Kontrolle kayma 0,30'da, 2 sn'de 10,0 m/s. Kamyon (kayma 0,11) etkilenmez |
| Patinaj eşiği (2026-12-05) | Kayma yalnız teker yüzeyi zeminden `TractionMinOverrun` (1 m/s) hızlıysa patinaj sayılır | Düşük hızda `forwardSlip` oranı gürültü (-1,1…+0,7, gerçek fark < 0,5 m/s): yalnız artı tepeler kısıyor, geri verme yavaş olduğu için pay dibe oturuyor, iki araç da ≥ 0,15 eğimde kalkamıyordu. Sonrası (5 sn yokuş kalkışı): kamyon 0,15'te 4,7, 0,20'de 2,6 m/s; buggy 17,6 / 16,1; 0,30'da ikisi de kalkamıyor. Düzde 2 sn: buggy 10,3, kamyon 4,7 |
| ~~Teker tamponu ve pahlı gövde (2026-12-03)~~ | ~~Her süspansiyon üstünde teker yarıçapının 0,9'u kadar küre collider (`BumperShare`); gövde, alt kenarları pahlı (kamyon 0,4 m, buggy 0,3 m; `Chamfer`) konveks mesh (`ShellShape`). İkisi de düşük sürtünmeli (0,1, Minimum). Düz zeminde oturuş değişmedi (teker ışını kendi gövdesinin collider'ını görmez)~~ Yerine el çizimi primitive collider (M13, aşağıda). Gerekçe (teker ışını duvarın içinden geçer, basamakta takılma) geçerli; bulgu kaldı | WheelCollider yalnız aşağı ışın atar: teker basamak yüzünün içinden geçip üstüne sıçrıyor (glitch), dipte kalıyor, gövde kenara binip tekerler boşa düşüyordu (kullanıcı ekran görüntüsü, 1 m basamakta ölçüldü) |
| Tırmanma sınırı | Ölçülen: kamyon (r 0,6) 0,6 m basamağa çıkar, 1 m'de düz durur (gövde binmez); buggy (r 0,45) 0,3 m'yi hızla geçer, 0,6 m'de önü çıkar arkası kalır, geri çıkabilir. Parkurda buggy'nin sürerek çıkacağı basamak ≤ ~0,4 m, kamyonunki ≤ ~0,6 m; yükseği zıplama/rampa/kol ister (Kasa Basamağı 1,6 m kasa: zıplama) | Gerçekçi: teker yarıçapından yüksek basamak sürerek çıkılmaz |
| Kurulum | `.claude/scripts/VehicleLabSetup.cs` (`ClaudeVehicleLabSetup.Run`): sahneyi baştan kurar; var olan config'lere dokunmaz (ayarlanmış sayılar kalır) | |

## Model (2026-12-05)
| Konu | Karar | Gerekçe |
|---|---|---|
| Kaynak | Konsept görseller kullanıcıdan (Gemini), parça görselleri ve modeller Meshy: kamyon gövdesi, tekeri, vinç tablası, kolu, mıknatıs, buggy gövdesi ve tekeri. Meshy topluluk galerisi kullanılmadı | Ücretsiz plan üretimleri CC BY 4.0 (repo kuralı CC0 ya da kendi iş) ve tek parça: teker ve kol ayrı dönmeli |
| Asset | `Vehicles/Art/{Truck,Buggy}/` (FBX + BaseColor, Normal, Mask), `Vehicles/Materials/` (URP Lit), `Vehicles/Prefabs/{Truck,Buggy}.prefab` | |
| Kurulum | `.claude/scripts/VehicleArtSetup.cs`: `Assets` (import, mask paketleme, materyal), `Prefabs`; sonra `VehicleLabSetup.Run` (prefab yeniden yazılınca sahne de yeniden kurulur). Ölçek ve yerleşim sayıları betikte | Model fiziğe oturtulur, `VehicleConfig` değişmedi |
| Teker | "Wheel i" boş transform'u `GetWorldPose` sürer; altında "Mesh" (yön) > "Fit" (ölçek). Arka akslar modelde ~0,4 m önde ama uzun çamurluk config noktalarını örtüyor | |
| Vinç | ~~Yalnız görsel (`Cable` silindiri)~~ Çalışan vinç (2026-12-05): `Game.Crane.md` | |
| Jantlar | İki aracın tekerlerinde Meshy'nin metal maskesi kullanılmaz (boya). Jantın ön yüzü modelde +Z | Kum rengi jant kanyon göğü altında koyu aynaya dönüyordu |
| Buggy göbekleri | Gövde modelindeki süspansiyon ucu göbek diskleri (ayrık mesh adaları) `Prefabs` adımında kesilip tekerlerin altına alınır (aks boyunca yarıya basık, jantın arkasında): `BuggyBodyTrimmed.asset`, `BuggyHub0-3.asset` | Kullanıcı: gövdedeki sabit göbek, süspansiyonla inip çıkan ve dönen tekerden ayrı kalıyordu |
| `VehicleSizes` | Kamyon 3,45 × 4,2 × 6,4; buggy 2,45 × 2,1 × 3,5. Kamyon boyu yere basan kısım: kol burnu ~1,1 m taşar (yerden ~3 m yukarıda) | Kol boya katılınca (7,45) asansör ve iki ağır plaka küçük kalıyordu |
| Level (kullanıcı, 2026-12-05) | Parkur ayrı bir bağlamda araçlara göre yeniden tasarlanacak: mevcut hali fazla dar ve düz; daha geniş, tırmanan bir parkur. Araç ölçüleri laboratuvarda onaylandı, parkur için küçültülmez | |

Üçgen (tam detay): kamyon ~43.800, buggy ~26.000.

## Collider (M13, 2026-12-20)
| Konu | Karar | Gerekçe |
|---|---|---|
| Şekil | Araç prefab'ında `Colliders` çocuğu altında elle düzenlenebilir Box/Capsule/Sphere; runtime'da collider kurulmaz (`ShellShape`, config'teki `ColliderSize/Center/Chamfer/ShellFriction/BumperShare` silindi). Şasi: üst kutu + alt kutu + dört alt kenarda pah yarıçaplı kapsül; kamyon kabini iki kademe kutu, buggy roll kafesi kutu; her tekere süspansiyon üstünde küre tampon (yarıçap teker r × 0,9) | Eski kutu teker izini ve tamponlar tekerin dışını aşıyordu (yanlarda buggy +0,37/+0,18 m, kamyon +0,25/+0,27 m), kafes hiç kapsanmıyordu, kasa üstünde 1,3 m boş kutu vardı. Convex MeshCollider kabin-kasa ve gövde-teker arasını doldurur, 255 poligona kırpılır, gizmo'yla düzenlenemez |
| Tampon | Küre yarıçapı aynı, merkezi yana çekildi: dış ucu tekerin dış yüzüne teğet (buggy x ±0,82, kamyon ±1,185) | Önceki tampon tekerden 0,18-0,27 m taşıyordu |
| Alt yüz | Şasi altı eskisi gibi yerde (buggy y 0,20, kamyon 0,35), modelin altına (−0,36/−0,49) indirilmedi | İndirmek yerden yüksekliği ~0,5 m azaltır, ölçülmüş tırmanma sınırları (kamyon 0,6, buggy 0,3 m) bozulur |
| Atalet | `VehicleConfig._inertiaTensor/_inertiaRotation`, `Awake` `automaticInertiaTensor = false` ile verir. Değerler eski collider'larla Play'de ölçüldü (buggy 1139/1258/915, kamyon 29396/27583/14471) | Küçülen collider otomatik ataleti değiştirip yatma/dönmeyi oynak yapardı; collider elle oynansa da sürüş değişmez |
| Malzeme | `Vehicles/VehicleShell.asset` (sürtünme 0,1, Minimum); tüm katı collider'lar kullanır. Uzantı `.asset`: Unity `.physicsMaterial` için `CreateAsset`'i reddediyor | |
| Kapsam dışı | Vinç kolu ve tablası collider almaz (bugün de yok); mıknatıs kutusu kendi prefab ayarında | |
| Kurulum | `.claude/scripts/VehicleColliderSetup.cs`: `Colliders` varsa dokunmaz (elle ayar kaynak). `VehicleArtSetup.Prefabs` prefab'ı baştan yazarken mevcut `Colliders`'ı taşır | |
| Test | `VehicleColliderFitTests` (6): şasi/kabin gövde mesh'inin içinde, tampon tekerin dış yüzünde, katı collider'lar primitive + `VehicleShell`. Her kural prefab bilerek bozularak denendi (tampon, genişlik, materyal), test kırıldı | |

Ölçüm (VehicleLab, Play + Step, öncesi → sonrası): ±x erişim buggy 1,405 → 1,225, kamyon 1,990 → 1,725; buggy arka 1,555 → 1,900 (model burada uzun), üst 1,18 → 1,45, kamyon üst 2,40 → 2,22; atalet, dinlenme yüksekliği (buggy 0,674, kamyon 0,840), 2 sn tam gaz hızı (buggy 10,27, kamyon 4,60) ve teker merkezi yüksekliği aynı. Mıknatıs buggy'nin kafesini 0,2 ve 0,5 m aralıktan tuttu. Gameplay'de iki araç aynı yükseklikte oturuyor (4 ve 6 teker yerde).
- **Denenmedi:** engele/kalas/kasaya/mancınığa temas elle, kasayı kamyon kasasına bırakma, iki pencere ağ denemesi, Scene view gizmo'ları ve sürüş hissi.

## Doğrulama
- Model (2026-12-05): Play'de iki araç oturuyor (hız 0), teker merkezi y buggy -0,23 / kamyon -0,25; `ClaudeValidate.All`
  0/0, `Game.Tests` 226/226.
- Play + Step: iki backend'de de iki araç 2 sn içinde dengede oturuyor (hız < 0,01 m/s), hata yok. Kontrol doğrudan
  verilerek 2 sn tam gaz: WheelCollider buggy 5,8 / kamyon 4,7 m/s; raycast buggy 9,0 m/s. Çekiş kontrolünden sonra buggy
  10,0 m/s.
- Odaksız Editor'da gerçek girdi oyuna ulaşmaz: sürüş hissi, kamera ve kıyas kullanıcıda.
- Testler `Tests/Vehicles/` (31): `Drivetrain`, `Steering`, `AntiRoll`, zıplama/nitro/havada kontrol, `TractionControl`, ~~`ShellShape`~~ (silindi, M13). Her dosyanın kaynağı bir kez
  bilerek bozuldu (falloff karesi, dönüş hızı dt'siz, eksen eşleşmesi, nitro başlama eşiği, çekiş kontrolünde geri yön, gövde alt yüzeyinin içeri çekilmesi), her dosyada test kırıldı.

## Açık
- WheelCollider ayar turları: patinaj (çekiş kontrolü) ve basamak kilitlenmesi (tampon + pahlı gövde) çözüldü; yokuşta durma
  kullanıcı denemesinde iyi. Sırada düşük hızda titreme, kamyonun ağırlığıyla friction stiffness.
- `CourseRules` basamak yüksekliğini teker yarıçapına göre denetlemiyor; parkur araçlara bağlanınca eklenmeli. Çekiş kontrolü güç kaydırmasını (gazla kuyruk attırma) da kısar; drift el freniyle.
- `TagManager.asset` Editor'da v2→v3 format yükseltmesiyle diske yazılabiliyor (içerik aynı); commit'e girmesin.
- M4b: aracı izleyen 3D ses için `ISounds`'ta hareketli kaynak yok (`Game.Template.md`).

## Araç sesi ve efekti (M9 Faz 2, 2026-12-09)
- Tek sözleşme `VehicleFeel` (saf struct, `Scripts/Vehicles/Feel/`); ses ve efekt yalnız `VehicleBody.Feel`'i okur. Host/VehicleLab'de
  fizikten; vekil (client) için şimdilik sıfır, `_feel` SyncVar Faz 4'te. Olaylar 3 bitlik sayaç (`FeelCounter`): iniş, çarpma, zıplama.
- Kurallar saf ve testli: `EngineVoice` (rpm/gaz → rölanti + yük katmanı hacim ve ton), `SkidRule`, `DustRule`, `HitRule`, `Smoothing`
  (yukarı/aşağı ayrı hız). Ton ana araç: her döngünün tonu config eğrisinden, yumuşatılarak.
- Döngüler `ISoundEmitters` ile araca bağlı (menzil dışında voice yok). Tek seferlikler `ISounds.PlayAt`, iniş tozu `ParticleBurst` havuzu.
- Config `Vehicles/{Truck,Buggy}.Fx.asset` (`VehicleFxConfig`); prefab kurulumu `.claude/scripts/VehicleFxSetup.cs`
  (`VehicleArtSetup.Prefabs`'tan sonra çalıştırılır). Sesler kendi üretimimiz (`.claude/scripts/SynthVehicleFx.py`).
- Play'de sayıyla doğrulandı (VehicleLab): gazla ton ve hacim yükselir, bırakınca rölantiye iner, kayma/toz hızla artar, iniş
  sayacı ve toz patlaması doğar. Kulakla/gözle denenmedi (açık).
- Açık: client vekili (Faz 4), vinç sesi (Faz 3), zıplama sayacı yalnız birim testle doğrulandı (Play'de sanal tuş zıplatmadı).

## Vinç ve mıknatıs sesi (M9 Faz 3, 2026-12-09)
- `CraneFeelTracker` (saf, `Scripts/Crane/Feel/`) ardışık `CraneState`'ten hız (tabla/kol ve halat, tam hıza oranla 0-1, tabla ±180 geçişi küçük sayılır)
  ve tek seferlik olay (mıknatıs açıldı/kapandı, yük tuttu/bıraktı) çıkarır; ilk adım yalnız başlangıcı öğrenir. Durum iki tarafta aynı olduğu için ağ eklemesi yok.
- `CraneFx` (giriş noktası, `TruckCrane.Fx`'ten config alır; yoksa uyarı, sessiz): hidrolik döngüsü tablada, vinç döngüsü kol ucunda, mıknatıs uğultusu
  mıknatısta emitter. Ton: hidrolik hızla yükselir, yükle ×0,85; halat sarılırken ×1,12; uğultu yük tutarken 0,9. Tık, clank ve bırakma `ISounds.PlayAt`
  ile mıknatıs yüzünde, yapışmada pooled `SparkBurst`.
- Config `Vehicles/Crane.Fx.asset` (`CraneFxConfig`); kurulum `VehicleFxSetup.cs` (`Assets` her şeyi, `Crane` yalnız kamyon prefab'ına config'i bağlar:
  `Prefabs` prefab'ı baştan yazıp dosya kimliklerini karıştırır, yalnız gerekince çalıştır).
- Play'de sayıyla doğrulandı (VehicleLab): Q tablada hidrolik 0,41 hacim/1,18 ton, F'de halat 0,27/1,02, mıknatıs açınca uğultu 0,22→0,45, yük
  tutunca ton 0,90 ve hidrolik tonu 0,72, 18 kıvılcım doğdu. Kulakla/gözle denenmedi. Sanal tuşla Space (WasPressedThisFrame) yakalanmadı:
  mıknatıs `Operate` ile elle açıldı.

## Araç sesi ve efekti, ağ (M9 Faz 4, 2026-12-09)
- `NetVehicle._feel` (tek `ulong` SyncVar, `FeelPacking`): gaz, kayma, yerdeki tekerler, nitro, boost/park, zıplama/iniş/çarpma sayacı (3 bit) ve iniş/çarpma
  hızı. Hız ve rpm eşlenmez: client hızı gövdenin kare farkından (`ProxySpeed`, yumuşatılmış, 3 m'den büyük sıçrama durdurur), rpm'i `Drivetrain`'den
  hız + gazla kendi hesaplar. Boyut 8 bayt, değiştiği her gönderimde.
- Client'ın kendi aracı: gaz katmanı yerel girdiden (`VehicleBody.ShowLocalThrottle`, host `Parked` derse yok sayılır); kayma, nitro, zıplama host'tan.
  Öbür araç yerel gazı bırakır (`ClearLocalThrottle`).
- `FeelStaleRule`: yalnız vekil araçlarda bağlantı `Ok` değilse araç rölantiye iner (gaz/kayma/nitro 0, park); `Lost/Failed` döngüleri söndürür
  (`VehicleLoops.Tick(audible)`). Bu arada geçen sayaç olayları geç çalınmaz (`VehicleOneShots.Absorb`). Kapalı (aktif olmayan) araç ses vermez.
- `VehicleFx` ve `CraneFx` public, `ILinkSource` ister: `NetLabScope`'ta NetLabDrive'ınki, `VehicleLabScope`/`GameplayScope`'ta `AlwaysOkLink`.
- Doğrulama: 18 yeni test (`FeelPackingTests` 7, `ProxySpeedTests` 5, `FeelStaleRuleTests` 6; hepsi bilerek bozularak denendi), tam koşu 556/556, `ClaudeValidate.All` 0/0.
  Lab'de vekil elle kuruldu (BecomeProxy + ShowFeel + ShowLocalThrottle): Feel doğru okundu, yerel gaz üstüne yazdı. Gameplay ve NetLab Play'de sahne
  kurulumu hatasız (NetLab'de Mirror'ın `NetworkConnection`'ı serialization sırasında `Time.time` istiyor: Mirror'ın kendi uyarısı, bu işten değil).
- **Denenmedi:** iki pencerede host ile client'ın birbirini duyması/görmesi, client'ın kendi motoru, pause'da rölanti, Stalled/Lost davranışı, Doppler (0'da bırakıldı).
