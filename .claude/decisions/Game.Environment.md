# HaulHop — kanyon ortamı (M3, 2026-12-02)

Parkur, araçlar gelmeden önce greybox + minimal stilize görünümle durur. Kod `Assets/Game/Scripts/Course/` (`HaulHop.Course`),
serbest kamera `Scripts/Fly/`, editor kodu `Assets/Game/Editor/` (`Game.Editor`), asset `Assets/Game/Environment/`.

| Konu | Karar | Gerekçe |
|---|---|---|
| Kapsam | Demo (three.js) yalnız referans: 370 m ve altı durak kısa/dummy bulundu. **Uzunluk yerine durak sayısı arttı**: GDD'nin altısı + aynı mekaniklerin üç yeni birleşimi, dokuz durak, ~1 km | Kullanıcı kararı |
| Duraklar (2026-12-05) | Eski dokuz durak silindi (F4c). Parkur `CourseSpec.Horseshoe()`: meydan + beş durak (`GateTunnel`, `HighLedge`, `Ravine`, `Seesaw`, `Mine`), finiş Maden'de. Atlanan boşluğun ötesinde ≥ 20 m iniş (Yarık ve Maden); Maden atlayışı nitrosuz. Tam karar metni F5'te | Level yeniden tasarımı |
| ~~Duraklar~~ (eski) | Isınma (`Bumps`), Maden Kapısı (`GateTunnel`), Yüksek Kaya (`CliffLift`), Yarık (`Chasm`), **Kasa Basamağı** (`CrateStep`: kasalarla basamak, kol rampayı indirir), **Ağırlık Kapısı** (`WeightGate`: ağır+hafif plaka, geniş+dar kapı), Mancınık (`Catapult`), **Nehir Geçidi** (`RiverCrossing`: vinç buggy'yi taşır, kol salı getirir), Zirve (`Finish`). Sıra ve sayı `CourseConfig`'te; durak eklemek veri işi | Kullanıcı: "daha fazla durak" |
| Ölçek | Metre, demo Rapier de SI: 1:1. Demoda +X sürücünün solu, Unity'de sağ: tünel/plaka yerleri x işareti çevrilerek alındı. Araç ölçüleri `VehicleSizes` SO'sunda (kamyon 3,44×3,3×6,3; buggy 2,52×1,9×3: demo `shared/vehicles.js`'ten, yer tutucu). Yol yarı genişliği 13 m | Tünel/kapı/asansör/plaka bu ölçülerden |
| Veri | `CourseSpec` (yol, duvar yüksekliği, seed, `[SerializeReference]` durak listesi) `CourseConfig` SO'sunda. Her durak ayarı durağa göreli (x sağ, z ileri, y giriş zemininden); bir durak uzarsa sonrası rijit kayar. Durak arası `ConnectorSettings` (uzunluk, dönüş, tırmanış): parkur düz koridor değil | Araç fiziği oturunca "kamyon bu yarığı geçemiyor" tek yerden düzelir |
| Hesap | `CourseLayout.Compute(spec)` saf: parça (`CoursePiece`), işaretçi, kesit (yarık/nehir), yol örnekleri, hash. Durak şekilleri `*Shape` sınıfları (`StationShapes` dağıtır), `StationBuilder` yerel çerçeveyi dünyaya çevirir. Basamaklı zeminlerde (`Rise`) yol örneği keskin basamak + öncesinde terrain'i derin tutar: kaba terrain ızgarası zemini delmesin | |
| Karma yapı | Bulmaca geometrisi (zemin, duvar, rampa, tünel, platform, sınır) kutu collider. **Terrain** yalnız kanyon duvarı, dış arazi ve durak arası yol zemini: `CanyonHeightField` (saf: yol koridoru düz, durak zemininin altı `StationCarve` derin, yol kenarında zemine oturur; duvar terasları, yarık kesitleri). Terrain 513², paint 512², paralel örnekleme (~6 sn). Yol kenarında yan duvar yok: 40 m'lik görünmez `Bound` kutuları | Ölçü kesin olan yer kutu, doğal görünen yer terrain; kullanıcı: "terrain ihtiyaca göre" |
| Kurulum | `CourseRoot` (sahnede `Course`) + inspector **Rebuild** (`CourseEditorTools.Rebuild`; Play'de de çalışır). Çocuklar atılıp yeniden kurulur: altına elle bir şey konmaz. Bayatlık: kök, kurulduğu layout hash'ini tutar; `CourseValidator` bayat/kurulmamış/kural ihlalini hata sayar. `TerrainData` asset'i (`CanyonTerrain.asset`, ~2 MB, LFS) Rebuild'de yazılır | M4'te SO'yu değiştir → Rebuild |
| Mekanizmalar | Kapı, asansör, kalas, kasa, mancınık, köprü, sal, kol yerleri **çapa işaretçisi** (`CourseMarker`, yalnız gizmo, ölçüsü config'de). Checkpoint (durak başına kamyon + buggy) ve plakalar görünür disk, mantıksız | Mantık araç/co-op milestone'larında |
| Kurallar | `CourseRules.Validate(spec, truck, buggy)`: tünel kamyonu durdurup buggy'yi geçirir, kapı/asansör kamyona yeter, plakalar aracı alır ve yolun içinde, açıklıklar çakışmaz, durak içeriği uzunluğa sığar, bağlantı sınırları, yol kendine katlanmaz, checkpoint'ler yol boyunca sıralı, tek Finish ve son | Araç ölçüsü değişince neyin sığmadığını söyler |
| ~~Görünüm~~ (2026-12-04: "Görsel" bölümü) | URP Lit düz renk (palet arayüzün kahve/kum/teal tonu): zemin kum `#C9A26B`, kaya katmanları `#D08A55`/`#B5532B`/`#5A3A28`, su teal, checkpoint sarı. Terrain katmanı küçük gürültülü düz renk doku (`CourseSetup.cs` üretir). Alçak sıcak yön ışığı + yumuşak gölge, Trilight ambient, `Skybox/Procedural` (`SkyCanyon.mat`), exp² sis, Global Volume (ACES, hafif renk, düşük bloom, vinyet), kamerada SMAA. Asset yok: `Credits.txt` değişmedi | "Demodan iyi ama asset beklemeyen" |
| Serbest kamera | Kalıcı dev aracı: `GameplayScope` `FreeCamera`'yı yalnız `Debug.isDebugBuild`'de entry point yapar (alanlar hep kayıtlı: audit). `InputModes.Fly` (Gameplay map'i, imleç Locked). Move bakış yönünde dikey dahil, Look fare (derece/piksel) ve stick (derece/sn) ayrı hız, `FreeCameraConfig` SO. Pause şimdilik menüye döner (pause menüsü gelene kadar). Release'de kamera ilk noktada sabit; M4 araç kamerası getirir | Parkur ayarı, ekran görüntüsü, menü kadrajı için lazım |
| Menü arka planı | M3'e girmedi: görünüm önce oyunda onaylanmalı, menü düz kahve zemine göre tasarlı. Sonra ucuz: Menu sahnesinde aynı config'le `Course` + sabit kamera | Kapsam |
| Asset işi | CC0 kaynaklar (Kenney kits, Quaternius low poly, Poly Haven doku) ayrı milestone: araç ve mekanizma modelleri, kaya/bitki çeşitliliği | `Game.Rules.md` |

## Görsel (2026-12-04, M6; A+B)
Kullanıcı kararı: **stilize PBR** (gerçek PBR dokular, renkler palete çekilmiş). Collider ve terrain fiziği aynı; giydirme yalnız görsel.

| Konu | Karar | Gerekçe |
|---|---|---|
| Dokular | Poly Haven CC0, 2K: `FetchPbr.py` indirir ve URP mask'e paketler (R metal, G AO, A smoothness). Zemin dokuları (Sand, Road, RockLight) düşük frekansı alınarak düzleştirilir | Dokudaki geniş açık/koyu leke her 5 m'de tekrar edip yolda bant yapıyordu |
| Kutular | `HaulHop/Course Triplanar`: dünya uzaylı üç yönlü PBR, kaya bloklarının üstüne kum katmanı, büyük ölçekte parlaklık oynaması | Parkur ölçeklenmiş küp: UV gerer; komşu kutularda doku dikişsiz akar |
| Terrain | `HaulHop/Course Terrain`: beş katman (yeni `Road`) triplanar; iki açık kaya tonu kontrol haritasından değil dünya yüksekliğinden yatay tabaka olarak; dik yüzde koyu lekenin çoğu tabakaya döner. Materyal şablonu palette, builder terrain'e kopyasını verip kontrol haritalarını bağlar; terrain instancing kapalı | URP TerrainLit dik duvarda dikey geriyordu; üstten boyanan katman geçişleri de dikey şerit oluyordu |
| Renk | `CourseSetup.cs` dokunun ortalamasını palet tonuna %60 çeker (materyal `_BaseColor`, terrain `_Tint`) | Taranmış doku ile oyunun paleti |
| Su | `HaulHop/Course Water`: kayan iki normal, derinliğe göre renk/saydamlık (depth texture), fresnel | |
| Gök ve ışık | `goegap` HDRI cubemap; güneş yönü gökteki en parlak noktadan (`GameplaySceneSetup.FindSun`), yaw 140°. Ambient ve yansıma skybox'tan, bake ile (lightmap yok: `CourseEditorTools` artık `ContributeGI` vermez). ACES, sis exp² | Terrain/kutular GI'a girince bake ~140 MB lightmap üretiyordu |
| Dekor | `CourseScatter` (saf, seed'li) + `DecorSet` SO (tip başına mesh, materyal, `DecorRule`) + `CourseDecorBuilder`; collider yok. Ayak izindeki en alçak zemine oturur. Kayalar şimdilik `CourseSetup.cs`'in ürettiği prosedürel mesh'ler (`Environment/Art/Rocks/`), Meshy modelleri aynı `DecorSet`'e girer | Duvara merkez yüksekliğinden koymak kayaları havada asılı bırakıyordu |
| Yol sürekliliği | Zemin plakaları terrain'in yol izini kendi uzayında çizer (`_TRACK`); bu yüzden `BatchingStatic` yok (SRP Batcher). Tümsekler Sand yüzey. Durak giriş/çıkışında terrain çukurlaşması 0,04 m (`SeamCarve`) | Girişte terrain plakadan önce 0,6 m çukurlaşıyordu: araçlar için basamaktı |
| Duvar biçimi (2026-12-04) | `CanyonWall` (saf): taban gürültüyle 6 m'ye kadar geri çekilir, yukarıda iki kademe (4,5 m'ye kadar set), her üst kademenin pürüzü ayrı. Enine duvar, blok ve yarık yanında yol kenarına kapanır. Terrain shader projeksiyonu üçgenin kendi eğiminden | Tek yüzey perde gibi duruyordu; ortak pürüz tabandan tepeye oluk açıyordu |
| Meshy kayaları (2026-12-04) | `Boulder01` kullanımda (Foot boulders, Scree). Tek yüzlü duvar kayalığı denendi, kaldırıldı: yeni kaya istekleri her yönden dolu kütle olmalı | Kutu gibi model duvarda direk gibi duruyordu |
| Dekor çeşitleri (2026-12-04) | Meshy `meshy-t2.5`: payanda, kaya öbeği, sivri kaya, moloz (dokusuz, triplanar); çalı, kuru ağaç, ardıç (dokulu, URP Lit çift yüz). Kuru ot `CourseSetup.cs`'te üretilen mesh. İşaretçi çevresi boş; `DecorRule.Upright` ve `MaxClimb` (büyük kütle sete tünemez); küçük dekor `LODGroup` ile ekranda küçülünce elenir; modellerde Mesh LOD açık. Oturma: pivot ortada, `Seated(yükseklik, gömülen)` | Kullanıcı: portfolyo vitrini, görsel kalite öncelikli |
| Sırada | C bitki ve Meshy kaya modelleri, D maden dekoru, E mekanizma modelleri, F performans. Her Meshy partisinden önce bakiye ve maliyet onayı | |

## Araçlar ve doğrulama
- `.claude/scripts/CourseSetup.cs` (`ClaudeCourseSetup.Assets`): materyal, terrain katmanı, palet, config, VehicleSizes, TerrainData üretir. `GameplaySceneSetup.cs` (`ClaudeGameplaySceneSetup.Run`): sahneyi kurar, Rebuild eder, kaydeder; tekrar koşulabilir.
- Testler `Tests/Course/` (61): layout, kurallar, `CanyonHeightField`, `FlyLook`, `CourseValidator`. Her dosyada kod bir kez bilerek bozuldu, testler kırıldı.
- Görüntü: `capture game_view --source camera --save_path <yol>` yolu `Assets/` altına yazar (`Assets/Library/...`): bakıp sil, commit'e girmesin.
- Odaksız Editor'da Play'de girdi oyuna ulaşmaz (Input System Game view odağı bekler; fare, klavye ve sanal pad hep 0): serbest kamerayı gerçek girdiyle kullanıcı dener. Play'de scope kurulumu hatasız, imleç Locked (fly modu) doğrulandı.
- Yeni `Game.Editor` asmdef'i ve içindeki .cs'ler Editor odaksızken yazılınca derlenmedi ("no scripts associated", `.csproj`ta 0 Compile): Editor'u kapatıp açmak çözdü.

## Açık
- Terrain duvarı kaba/yumuşak görünüyor (düşük poligon değil, terrain ızgarası); stilize kaya mesh'leri asset milestone'unda.
- Gerçek fare/pad ile gezinti, kare hızı (terrain + ~600 kutu) ve görünüm onayı kullanıcıda.
- Gölge mesafesi 50 m (`PC_RPAsset`) dokunulmadı; uzak gölge istenirse proje ayarı ister.
