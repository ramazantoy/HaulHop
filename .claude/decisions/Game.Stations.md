# HaulHop — durak mekanizmaları (M10 F1-F2, 2026-12-13)

Kod `Assets/Game/Scripts/Stations/` (`HaulHop.Stations`, motorsuz kurallar + bileşenler), ağ `Assets/Game/Mirror/`, testler `Tests/Stations/`,
config `Assets/Game/Stations/Stations.asset`. Kapsam F1: plaka + kapı, Yüksek Set zinciri (vinç buggy'yi sete koyar → buggy plakada
durdukça kamyonun kapısı açık → kamyon geçer), parkurda co-op. F2 (aşağıda): kol, asansör, durak 1 (Nehir Kapısı).

| Konu | Karar | Gerekçe |
|---|---|---|
| Sahne | `Gameplay.unity` iki oyuncunun sahnesi (`CourseCoopScope : NetLabScope`); lobi Başlat → `Scenes.Gameplay`. NetLab ağ laboratuvarı olarak kaldı. Tek kişilik Tab sürüşü (`CourseDrive`, `GameplayScope`) silindi; `FreeCamera` kodu duruyor, co-op'a bağlanması sonra | Zincir parkurda yaşıyor, showcase parkur |
| Kurulum | `.claude/scripts/GameplaySceneSetup.cs`: net variant araçlar, `Network`/`Net Room` (+ `NetStations`), HUD/ipucu/pause belgeleri, scope, Rebuild. Tekrar koşulabilir; her koşuda `GameplayVolume.asset` kirlenir, geri al | |
| Bağ | `CourseMarker`/`CourseMarkerData.Link`: aynı durak + aynı link = plaka ve kapı bir çift. `MechanismGraph.From(işaretçiler)` sıra = işaretçi sırası, iki makinede aynı; ağda yalnız indeks ve bayt gider. Çalışmayan mekanizma işaretçisi link taşımaz | Kol/asansör yeni tür olarak eklenir, yeni sistem gerekmez |
| Kurallar | `PlateRule` (araç merkezi yarıçap içinde ve plaka üstünden `PlateMinHeight..PlateMaxHeight`; kendi aracı sayar), `SwitchHold` (bırakınca 0,5 sn tutar, zıplayan buggy kapıyı titretmez), `MoverRule` (açılırken engel yok, kapanırken önü dolu ise olduğu yerde bekler). Hepsi saf, testli | Vinç deseni: saf kural → durum → görünüm |
| Host | `StationsDrive.Step` her fizik adımında: plakalar → anahtar bitleri → kapılar. `MechanismDoor` kinematik `Rigidbody.MovePosition`, kapı yukarı kalkar (`GateLift` 4,8 m, kamyon 4,2). Engel: `OverlapBox` ile kapının altındaki boşluk, kinematik olmayan rigidbody sayılır | Kamyonu ezmesin, zamanlama cömert |
| Client | Tek `[SyncVar] byte[]` (`NetStations`, `StationsPacking`: anahtar başına 1 bit, kapı başına 1 bayt oran), değişince gönderilir, `syncInterval` 0. Client kapıyı kendi hesaplamaz: host'un oranına 2× hızla yetişir (engel host'ta bilindiği için oran gönderilir, hedef biti değil). Mekanizma başına `NetworkIdentity` yok: Rebuild çocukları silip kurar, kimlikler kayardı | Rebuild'e dayanıklı, tek paket |
| Set | Yüksek Set'in buggy seti 3 m (`_ledgeHeight`), uçurum 5 m kaldı; set 3→5'e 15 m'lik rampayla (`_ledgeRampZ`) çıkar, plaka z 31. 5 m vinçle erişilmiyordu (`Game.Crane.md`), 3 m erişiliyor; buggy zıplaması ~2,5 m. Kural: `CourseLimits.MaxCraneLift` ≤ set ≤ ... `MinUnjumpable` (ikisi 3 m) | Vinç fiziğine dokunmadan, veri ve rampa |
| Durak ilerlemesi | `CourseProgress` (saf, `CourseCheckpoints` üstünde): araç başına en ileri checkpoint, `StationsCleared` = iki aracın da sonraki durağın girişini geçtiği duraklar. Düşen/reset isteyen araç checkpoint'e döner (`IRespawn`: NetLab `SpawnRespawn`, parkur `CourseRespawn`). Durak sıfırlama yok (plaka/kapı mandalsız). Host save'i yok; ileride bu iki sayı yazılır | Save'e zemin |
| Modeller | Kapı ve plaka Meshy ile (nano-banana konsept + meshy-t2 smart topology + meshy-n1 doku, 2026-12-13) (`Assets/Game/Stations/Art/`), collider greybox kutusu kalır | |

## F2: kol, asansör, Nehir Kapısı
| Konu | Karar | Gerekçe |
|---|---|---|
| Kol | Buggy kol diskine girince kol bir kez yön değiştirir (`LeverRule`, toggle); tekrar çevirmek için çıkıp girmek gerekir, `HoldSeconds` içindeki sekme tek sayılır. `SwitchSpec.Latching` | Mandal tek yönlü olsa asansör/kapı kilitlenirdi, durak sıfırlama gerekirdi. Toggle'da buggy kolu yeniden çeker |
| Hareketli | Kapı ve asansör tek bileşen `MechanismLift` (`MoverSpec.Elevator`): dikey kalkan kinematik gövde. Asansörde smoothstep, süre `ElevatorTravelSeconds` 5; altı boş mu kontrolü yalnız yan/alt, üstündeki araç engel sayılmaz (araç üstündeyken de iner) | Aynı mantık, fark veride |
| Nehir Kapısı | `GateTunnelSettings._working` (varsayılan açık): kapı 1 m'lik yaprak (duvar 6 m, ortada), kolu arkada, link 0. Kapalıysa eski hal | Blok kapı değil ince yaprak |
| Yüksek Set | `Working`: kamyon rampası yok, asansör (5 m, link 1) + tepede kol; plaka + kapı link 0. Kapalı + Solved: iki stand-in rampa | |
| Ağ | Paket aynı (kol biti = durum). Asansör platformu client'ta `NetworkTransformUnreliable` ile araçlarla aynı tamponda çizilir: `Net Room`'da asansör başına bir NT, `NetStations.Bind` hedefi çalışırken bağlar (Rebuild platformu yeniden kurar). Sayı tutmazsa `Log.Error`. Kurulum `GameplaySceneSetup.PlatformSyncs` | Platform ve üstündeki kamyon farklı zamandan çizilirse kamyon gömülür |
| Modeller | Meshy: asansör platformu ve kol tabanı (arm greybox silindir, bir pivot etrafında döner); `StationArtSetup.cs` | |

Host ölçümü (Play + Step, 2026-12-13): kol → kapı 0 → 1,00, çıkınca açık kalıyor, tekrar girince 0,00. Asansör: kamyon platformda (doğrudan konmuş, basamaktan sürülmemiş), kol çekilince platform 13,15 → 17,85 m, kamyon platforma göre 0,96–1,01 (±3 cm), yana kayma 0; kol tekrar çekilince 0'a iniyor. HUD'da `truck over the platform` satırı bunu client'ta da gösterir.

## Doğrulama (2026-12-13)
- Testler: `Tests/Stations/` 32 + `CourseProgressTests` 7 + HighLedge testleri; her dosyada kod bir kez bozulup test kırıldı.
- Editor, yalnız host, Play + Step: buggy plakaya konunca kapı 0 → 1,00 (2,5 sn), plaka 4 cm iner; buggy gidince 0,5 sn sonra kapanır;
  kapının altındaki kamyon kapanmayı tutar (1,00), kamyon gidince 0,00. `ClaudeValidate.All` 0/0.
- **Vinç ölçülmedi:** 3 m setin erişilebilirliği M5 ölçümüne (`Game.Crane.md`) dayanır, buggy zıplamasının 2,5 m'si hesapla. Yeniden ölçüm gerekirse `CourseLimits`'ten değişir.

## Açık (kullanıcı, iki pencere)
- F2: kamyon platforma 0,3 m'lik basamaktan kendi biner mi, tepede platformdan uçuruma geçerken 0,2 m'lik boşluk sorun mu. Client'ta HUD "truck over the platform" aralığı (host ~±3 cm). Kol hissi (toggle anlaşılıyor mu).
- Nehir Kapısı: buggy tünelden geçip kolu çekebiliyor mu, kapı kamyonu geçiriyor mu.
- Zincir uçtan uca, iki yönde (host kamyon / host buggy): vinç buggy'yi sete koyar, plaka, kapı, kamyon geçer. Setteki buggy plakada titriyor mu, 3 m sete vinç yetiyor mu.
- Kapı gecikmesi: HUD'daki "plate seen to gate moving" satırı (client'ta), 0 / 60 / 120 ms RTT'de. Beklenen 60 ms RTT'de ≤ ~250 ms.
- Client'ta kapı akıcı kalkıyor mu, kamyon geçerken içinden geçiyormuş gibi görünüyor mu.
- Asansör ve kol (F2): hareketli kinematik zeminde WheelCollider davranışı ilk ölçüm.

## M11 F1: ağda taşınabilir yük (kalas), 2026-12-14
Kod `Scripts/Cargo/` (`HaulHop.Cargo`; vinç de kullanır), ağ `Mirror/NetCargo*.cs`, testler `Tests/Cargo/`, config `Stations/Cargo.asset`.

| Konu | Karar | Gerekçe |
|---|---|---|
| Kimlik | Kalas `Gameplay.unity`'de Course dışında `Cargo` kökü altında sahne nesnesi, her biri kendi `NetworkIdentity`'si | `NetCrane` yükü kimlikle gönderir; Course çocukları Rebuild'de yeniden kurulur |
| Yer | Course yalnız yeri söyler: her kalas için bir `MarkerKind.Plank` (yığın, alttan üste); i'inci kalas i'inci işaretçiye. Sayı tutmazsa `Log.Error`. Köprünün yeri `PlankSeat` | Rebuild kimliğe dokunmaz |
| Kurulum | `ClaudeGameplaySceneSetup.Cargo` (`Run` de çağırır); kalas sayısı değişince koşulur. Kalas ölçüsü ya da sayısı `RavineSettings`'te; ölçü değişirse `Plank.prefab` silinip yeniden koşulur | |
| Ağ | `PlankNet` variant: `NetworkTransformUnreliable`, araçlar ve mıknatısla aynı ayar; client'ta `CargoBody.BecomeProxy` | Asılı kalas mıknatısla aynı andan çizilsin |
| Geri dönüş | Host'ta `CargoYard`: evinin `FallDepth` (8 m) altına inen kalas evine konur; `Placed` olayı vince bıraktırır | |
| Kütle | 250 kg (mıknatıs 150 kg) | Ölçümde sorun yok |

Host ölçümü (Play + kare kare, yalnız host, vinç kodla): yığın durağan (hız 0, eğim 0°); mıknatıs üstteki kalası aldı,
2,7 m kaldırdı, tablayla karşı yana 8 m taşıdı (yük düşmedi); kamyonun en büyük yatması 1,5°; kalasın en büyük eğimi 32°;
mıknatısın çerçevesinde kare adımı 4,1 mm (HUD'daki "load shake" aynı sayı; kalasın mıknatısa göre dünya uzayındaki adımı
39,6 mm, dönmeden); bırakınca 12 cm'den düz oturdu; 20 m aşağı konunca vinç bıraktı, kalas evine döndü.
**Ölçülmedi:** client'ta titreme (iki pencere), sürerken taşıma.

### Mancınık denemesi (F4 için, 2026-12-14; yalnız Play'de kurulan geçici düzenek, VehicleLab)
10 m tahta (200 kg, `HingeJoint`), buggy (900 kg) alçak uçta, 5 m uçurum; beşer farklı başlangıç.

| Yol | Tepe | Sonuç |
|---|---|---|
| A: 1 t kasa 3 m'den tahtaya | 1,5–1,8 m | 0/5 yukarı; buggy tahtada kalıyor, eğim 48°'ye kadar |
| A: 2 t kasa | 1,9–3,0 m | 0/5 yukarı; iniş eğimi 46–52° |
| B: host buggy'ye balistik hız verir (15,3 m/s) | 6,1 m | 5/5 yukarıda, ilk temas z 18,2 (yayılma yok), dik (eğim ≤ 13°), durduğu yer z 22,7–23,4 |

Öneri F4 için B. A yalnız bu kaba düzenekle denendi (ayarlanmadı). B'de istenen tepe 7,5 m, ölçülen 6,1 m: hız hesabı
buggy'nin gerçek düşüşüne göre düzeltilmeli (F4'te ölçülür). Tahtanın dönüşü B'de denenmedi.

## M11 F2: Yarık'ta kalas deposu, kol ve köprü, 2026-12-14
`RavineSettings._working` (kapalıyken eski stand-in). Buggy atlar, kolu çeker (kol + kapı, link 0), kamyon depodan iki
kalası alıp yuvalara bırakır.

| Konu | Karar | Gerekçe |
|---|---|---|
| Yerleştirme | Yakalama alanında bırakılan kalas yuvaya kayar ve kalıcı kilitlenir (`PlankSeatRule`, `CargoYard`, `Magnetic.CanHold`) | Vinç erişimi ~5,1 m, kalas yarısı 5,5 m: elle indirilemiyor |
| Yakalama | Boyuna 5 m, enine 1,5 m, yön 30° (180° simetrik), yuvanın 0,5 m altına kadar; üstten sınır yok (`CargoConfig`) | İskelede öne bakan kamyonda kalasın merkezi yuvadan 3,3–5 m geride |
| Depo | Çatısız, 8 m duvar, 10 × 14 m, önde 8 × 6,2 m kapı; `_stackX` 19 | Kamyon yığının solunda (x≈15) kalası alıp düz geri çıkar |
| Kalası taşıma | Depodan yanda taşınır, dışarıda öne çevrilir | 11 m'lik kalas 14 m'lik depoda öne çevrilince duvara takıldı |
| Görünüm | `PlankSeatView` çerçevesi; boş / yakalar / dolu (gizli). İki makine kalasın pozundan hesaplar, ağa veri eklenmedi | |

Host denemesi (yalnız host, kare kare, vinç ve kamyon oyuncu kontrolleriyle): kol kapıyı açtı; depoda kalas tutuldu,
kaldırıldı, düz geri çıkıldı (yük durdu), dışarıda öne çevrildi (kamyon eğimi 0,7°). **Denenmedi (Play):** iskeleye sürüp
bırakma, kayıp kilitlenme, oturan kalasın tutulmaması, karşıya geçiş; iki pencere. Deneme düşük bellek yüzünden yarıda kesildi.
Dikkat: vinç 40° üstündeyken kalas merkezi 5 m sınırının dışında kalabilir; iskelede bom indirilirken kalasın kabine
binmediği görülmeli.

**Nitro (ölçüm, parkur değiştirilmedi):** giriş çizgisinden duran buggy nitrosuz düşüyor (18 m boşlukta 11,5 m, zıplayarak
16,3 m), nitroyla geçiyor. Hız alarak (zıplayarak ≥13 m/s, zıplamadan ≥~20 m/s) nitrosuz da geçiliyor; azami hız 26 m/s,
boşluk en çok 18 m olduğundan nitro genişlikle zorunlu yapılamaz.

## M11 F3: bitiş ve süre, 2026-12-17
| Konu | Karar | Gerekçe |
|---|---|---|
| Bitiş | Maden'in sondaki iki plakası `MarkerKind.FinishTruck/FinishBuggy` (link yok, mekanizma grafiğine girmez). `FinishRule` (saf): ikisi de basılıyken `StationsConfig.FinishHoldSeconds` (1 sn) dolunca biter, biri inerse sayaç sıfırlanır, bitiş kalıcı. Basılı mı: `PlateRule.Pressed` | Zıplayan buggy ya da sıyırıp geçen araç oyunu bitirmesin |
| Faz | `RoomPhase.Finished` (host `NetHostDrive._finished`, client düşse de kalır). `running` yalnız `Running` olduğundan araçlar ve vinç kendiliğinden park eder. Bitmiş odaya katılan client perdede beklemez (`ClientStageRule`) | Yeni kural yok, mevcut park yolu |
| Süre | `RunClock` (saf): yalnız `Running`'de sayar (iki oyuncu bağlanınca başlar, biri düşünce ve bitişte durur). `NetRoom` SyncVar `_elapsed` + `_finishPlates` (plaka ışıkları). `IFinishLine`: parkurda `CourseFinishLine`, NetLab'de `NoFinishLine` | Süre host'ta, client yalnız okur |
| Arayüz | HUD: sağ üstte `runTimer` plakası (`RunTimerNotice`, `m:ss.f`, `RunTimeFormat`), Waiting'de gizli. Sonuç: `Pause.uxml` `finishPrompt` + `FinishPresenter` (LinkLost deseni, açık pause'u kapatır), tek düğme Ana menü (`CoopExit`). Bitişte Esc pause açmaz. Anahtarlar `finish.title`, `finish.time` (TR/EN) | |
| Yapılmadı | Tekrar oyna, skor/rekor, bitiş sesi ve efekti | Kapsam dışı |

Doğrulama (Editor, yalnız host, Play + Step, 2026-12-17): `Gameplay`, iki araç kodla bitiş plakalarına, host'ta client hazır bayrağı reflection'la: `Waiting` → `Running` (süre 0:00.5, HUD süresi görünür) → 1 sn sonra `Finished`, süre 0:01.0'da donuk, sonuç penceresi "Süre: 0:01.0"; `CoopExit.ToMenu` Menü'ye döndü (0 error). Testler: tam EditMode 1113/1113 (`FinishRuleTests` 4, `RunClockTests` 4, `ClientStageRuleTests`/marker testleri güncellendi). **Elle denenmedi:** iki pencerede client'ta pencerenin ve plaka ışıklarının görünmesi, gerçek sürüşle bitiş, Maden zincirinin kendisi (F5'te bağlanacak: şimdilik bitiş plakalarına ulaşmak için zincir bağlı değil).

## M11 F4: mancınık, 2026-12-18
Kod `Scripts/Stations/` (`SeesawRule`, `SeesawZones`, `LaunchRule`, `LaunchLog`, `MechanismSeesaw`, `CatapultDrive`), kasa `Scripts/Cargo/`
(`CargoKind`), şekil `SeesawShape`/`SeesawSettings._working`. Zincir: kamyon kasayı tahtanın yüksek ucuna bırakır → buggy tepeye
fırlar → kolu çeker → asansör kamyonu çıkarır. Kullanıcı kararı: "kasa tepedeki plakaya" adımı çıktı (plaka işaretçisi kalktı,
plakanın açacağı bir şey yoktu).

| Konu | Karar | Gerekçe |
|---|---|---|
| Tahta | Kinematik kutu (`MechanismSeesaw`, `CourseBuilder.AddSeesaw`), menteşe/joint yok. Dikme boyu eğimden çıkar (alçak uç zemine değer); işaretçi `Radius` = yatış açısı (15°), `Size` = genişlik/kalınlık/boy. Dinlenirken alçak uç girişe bakar, buggy oraya sürüp durur. Hareketi smoothstep | Kalkışta tahta buggy'ye konuma göre değişen ek itme ve dönme veriyordu |
| Kural | `SeesawRule`: kasa yüksek uçta `CrateSettleSeconds` (0,4) durunca devrilir (`FlipSeconds` 0,35); kasa gidince `SeesawHoldSeconds` (1,5) sonra `SeesawReturnSeconds` (2,5)'de döner. Fırlatma = dinlenmedeki tahtanın devrilmeye başladığı adım; yarı yoldan dönen tahta fırlatmadan yeniden devrilir. `SeesawZones` (saf): tahta çerçevesinde alçak uç (buggy) ve yüksek uç (kasa) | Zıplayan kasa tetiklemesin; denenebilir |
| Fırlatma | Host buggy'ye `LaunchRule.Velocity` hızını verir (PhysX adım integrasyonunu taklit eder: önce hız, sonra konum; tepe ikiye bölmeyle). Tepe hedefin `LaunchApex` (1,5 m) üstü, iniş `LaunchTarget` işaretçisi. Sonra `LaunchGuideSeconds` (0,3 sn) buggy hesaplanan yörüngede tutulur (hız = v0 + g·t, açısal hız 0) | Tek atımlık hız tepeyi %14 kısa bırakıyordu (tahta teması, süspansiyon) ve ucu yakın duruşta buggy tahtadan açısal hız kapıp ~75° devriliyordu |
| Kasa | Kalasla aynı kargo yolu: `CargoBody._kind` (`Crate`, 300 kg), `ICargo.IsPlank` (yuvaya yalnız kalas girer), `CargoHomes.Markers` kalas işaretçileri + bağlı kasa işaretçisi (sıra işaretçi sırası: kalaslar 0-1, kasa 2). `CrateNet` prefab'ı `GameplaySceneSetup` kurar | İkinci ağ yolu yazılmadı |
| Ağ | Tahtanın transformu asansör platformlarıyla aynı `NetworkTransformUnreliable` tamponunda gider (`NetStations.Bind(lifts, boards)`, `Net Room`'da asansör + tahta sayısı kadar NT). `CatapultDrive` `NetStationsDrive.FixedTick`'te host'ta koşar; paket (`StationsPacking`) değişmedi. Client fırlatmayı host'un hızıyla görür | Tahta ve üstündeki buggy aynı andan çizilir |
| Ayar | `StationsConfig`'te `Seesaw` başlığı; `SeesawSettings`: `_working`, `_restAngle`, `_crateX`; `_buggyX` -18 → -16 (vinç yan erişimi); `_plateZ/_plateRadius` kalktı. Kural: yüksek uç ≤ `MaxCraneLift` (10·sin15°+0,4 = 2,99 m) | Vinç erişimi |

Host ölçümü (Editor, yalnız host, Play + Step, buggy ve kasa koda yerleştirilerek, 2026-12-18): beş duruş (tahta ortasından -3 m ± 0,5, yaw ±10°):
tepe istenenden ≤ 0,02 m sapma (6,3-6,6 m), ilk tekerlek teması hedefe 0,9-1,2 m, hepsinde buggy tepede dik durdu (yalnız ilk hızla, tutma penceresiz: dört duruşta tepe ~0,9 m, iniş ~2,7 m kısa;
beşincisi uçuşta ~75° dönüp devrildi). Tahta: yüksek uca bırakılan kasa 0,4 sn sonra devriliyor, kasa alınınca 4 sn'de dinlenmeye dönüyor, ikinci fırlatma
çalışıyor. Kol (`Lever` durak 4, link 0) çekilince 5. hareketli (asansör) 5 sn'de %100 açılıyor; grafik 5 anahtar / 5 hareketli. `ClaudeValidate.All` 0/0.
Testler: `SeesawRuleTests` 9, `LaunchRuleTests` 5, `SeesawZonesTests` 4, `LaunchLogTests` 4, kargo ve şekil testleri güncellendi (Stations 67, Cargo 16,
Course 227 geçti); her dosyada kod bir kez bozulup test kırıldı (kasa yuvası testi ilk seferde zayıf çıktı, güçlendirildi).

**Elle denenmedi (iki pencere / gerçek girdi):** vinçle kasayı evinden alıp tahtanın yüksek ucuna bırakmak (yüksek uç 2,99 m, kamyon tahtadan ~0,9 m açıklıkta,
vinç 30°'de yanal erişim 4,7 m); gerçek sürüşle alçak uca çıkıp durmak (15° yamaçta el freni); client'ta tahtanın ve fırlayan buggy'nin akıcılığı;
fırlatma sırasında kamera; Tahta ya da kasa düşünce kasanın eve dönüşü iki pencerede. Kasa evi (x -6, z 17) ve tahta sayıları ilk ayar, oynanışla ayarlanır.

## M11 F5: Maden zinciri, 2026-12-20
Kod `Scripts/Course/` (`MineShape`, `MineSettings._working`), kural `StationRules.Mine`, testler `Tests/Course/MineShapeTests.cs`. Kalıp F2/F4'teki gibi:
kapalıyken eski stand-in'ler, işaretçilere link verilince mekanizma bağlanır, `MechanismGraph` sırası işaretçi sırası; ağ koduna dokunulmadı.
Zincir: vinç buggy'yi 3 m sete koyar → buggy boşluğu atlar, plakada durdukça kamyonun kapısı açık → kamyon yığından iki kalası alıp hendeğin yuvalarına
bırakır, geçer → buggy sette uçuruma tırmanıp kolu çeker → asansör kamyonu 5 m çıkarır → iki araç bitiş plakalarında.

| Konu | Karar | Gerekçe |
|---|---|---|
| Taslaktan fark | Buggy seti 5 → 3 m (`_ledgeHeight`), setin 3 → 5 m tırmanışı `_ledgeRampZ` 70'ten uçuruma (`LedgeClimb`). Buggy kalasa ihtiyaç duymaz: kalaslar kamyonun yolundaki hendekte | 5 m set vinçle erişilmiyor (`MaxCraneLift` 3). Eski ikinci boşluk (8 m) buggy'nin zıplamasıyla kalassız geçiliyordu, kalas yuvası da 5 m'de vincin dışındaydı |
| Hendek | Yolu enlemesine kesen 8 m (`_trenchZ` 34, `_trenchWidth`, `_trenchDepth` 14), pier yok; sol set üstünde katı kalır (altı `Fill`). İki kalas yan yana (`_seatX` 8), yuva işaretçisi link 2 (Yarık'la aynı yakalama) | Yarık'ın kalas/yuva sistemi olduğu gibi çalışır; derinlik 14 > `CargoConfig.FallDepth` 8 ve araç 6: düşen kalas eve, araç checkpoint'e döner |
| Kalas yığını | `_stackX` 19, `_stackZ` 26, depo yok (kapı kamyonu buggy'ye zaten bağlıyor). Kalas işaretçisi `_working`'den bağımsız (sahnedeki kargo sayısı bayrakla değişmez); yuva yalnız çalışırken | Kargo sırası: Yarık 0-1, kasa 2, Maden 3-4 (son durak, öncekiler kaymaz) |
| Kapı duvarı | `_ledgeZ` 22 → 15: set duvarın bittiği yerde başlar, sol şeritten dolaşılmaz. Sıralama kuralı `GateBack <= LedgeZ` | Yüksek Set'te hâlâ 9 m'lik aralık var, dokunulmadı (elle denenir) |
| Kurallar | `StationRules.Mine`: set 3 m (vinç/zıplama sınırı), iniş `CliffZ - LandingZ` ≥ 20 (tırmanış sürülebilir), `Bridged(TrenchWidth, PlankSize.z)`, sıralama, yığın/yuva yolda. `CourseRules.CheckPlanks` (`PlanksDiffer`): tek `Plank.prefab` olduğundan bütün kalas işaretçileri aynı ölçüde | Kurulum betiği yalnız ilk kalasın ölçüsünü kontrol ediyordu |
| Sayılar | Grafik 7 anahtar / 7 hareketli (Maden: plaka + kapı, kol + asansör), kargo evi 5, yuva 4, asansör NT 4 (üç asansör + tahta) | `ClaudeGameplaySceneSetup.Cargo` + `PlatformSyncs` koşuldu |

Host ölçümü (Editor, yalnız host, Play + Step, araçlar ve kalaslar koda yerleştirilerek, 2026-12-20): buggy plakada → kapı 0 → 1,00 (2,5 sn), gidince 0,00;
yuvalardan 0,3 m yanda, 1 m ileride, 10° dönük ve 0,6 m yukarıda bırakılan iki kalas da yuvaya kayıp kilitlendi (üst yüz zeminin +0,02'si); kamyon asansör
platformunda, kol (buggy diskte) → platform 4,7 m çıktı, kamyon platformla birlikte (zeminden ~0,85 m); iki araç bitiş plakalarına → `Running` → 1 sn sonra
`Finished` (süre 1,02'de donuk). Testler: `MineShapeTests` 38 (kod bozulunca 5 kırıldı), Course 243, Cargo 16, Stations 67, Drive 20, Network 90, Crane 36,
Vehicles 76 geçti; `ClaudeValidate.All` 0/0.

**Ölçülmedi / elle denenmedi:** vincin buggy'yi 3 m sete bırakması (Yüksek Set'le aynı geometri, kamyon sete yanaşıp tabla 40-45°'de; Yüksek Set'in vinç erişimi de hâlâ
Play'de ölçülmedi); buggy'nin set başından atlayışı ve inişi (nitroyla iniş seti aşıp tırmanışa çıkabilir); kalasları mıknatısla yığından alıp hendeğe taşıma
(kamyon yığının solunda x≈15, kalas iki yuvada yan yana, hendeğin kenarında bom indirilirken kabine binmesi); gerçek sürüşle zincir, iki pencerede client'ta
kapı/kalas/asansör/bitiş; kapı duvarının sol şeritten dolaşılamadığı (testle geometriye bakıldı, kamyonla denenmedi).

## M14: parkuru bitirmek, 2026-12-21
Kod okuması: beş durağın `_working` bayrağı açık, bütün linkler eşleşiyor, `ClaudeValidate.All` 0/0, bitiş `StationsCleared`'a bağlı değil. Ölçüm host'ta, Play + Step, araçlar ve vinç koda sürülerek.

| Adım | Sonuç |
|---|---|
| Maden: vinç buggy'yi 3 m sete koyar | Çalışıyor (buggy dik, kenardan 1,8 m içeride, kamyon yatması ≤ 6°) |
| Buggy 10 m boşluğu nitrosuz atlar, tırmanır, kolu çeker | Çalışıyor (15 m/s); asansör 0 → 1,00 |
| Buggy plakada → kapı, kamyon geçer | Çalışıyor |
| Kalas yığından alınır, kabin üstünden öne çevrilir, yuvaya bırakılır | **Düzeltildi:** asılı kalas 15-69° eğilip yaw 100°'ye kadar dönüyordu; `LoadLevel` (`Game.Crane.md`) sonrası yuvaya 3/4 oturdu |
| Asansörle çıkış, kliften 0,2 m boşluk, iki bitiş plakası | Çalışıyor: kamyon pürüzsüz geçti, `Phase: Finished`, süre dondu (14,56 sn) |
| Mancınık: kasa vinçle yüksek uca bırakılır | Çalışıyor (kamyon tahtadan ~0,9 m yanda, tahta `Tip` 1,00'a devrildi) |
| Hendeğe düşen kamyon | Orta noktaya döndü, kalas eve gitti |

**Ölçülmedi:** kalasın yığından hendeğe sürerek taşınması (gerçek sürüş), Yüksek Set ve Yarık'ın vinç adımları (Maden'le aynı yöntem ve geometri), kasanın evinden alınıp tahtaya taşınması, client tarafı, kayıtlı durak 5'ten `Resume` ile bitiş. Hendek kenarında koruma yok: kamyon düşebilir (kayıp yalnız zaman). Model/asset işi ayrı: mancınık tahtası, kalas, kasa, yuva çerçevesi, checkpoint görünümü hâlâ placeholder.

## M15: placeholder'ların Meshy modelleriyle değişmesi, 2026-12-21
Hat kapı/plakadakiyle aynı: nano-banana konsept → `meshy-t2` smart topology (2500-3000 üçgen) → `meshy-n1` doku, `Assets/Game/Stations/Art/<Parça>/`. Collider'lar ve kütleler değişmez; model yalnız görünüm.
| Faz | Karar |
|---|---|
| F1 kargo | Kalas ve kasa: `.claude/scripts/CargoArtSetup.cs` `Plank.prefab`/`Crate.prefab`'in `Look` çocuğunu model ve dokuyla değiştirir (kalasın modeli X ekseninde uzun, 90° döndürülür; collider kutusuna esnetilir). `PlankNet`/`CrateNet` kalıtır |
| F2 mancınık | Tahta (modelin uzun ekseni Z) ve mesnet (taş kaide + ahşap A çatı, yükseklik pivot kadar, genişlik tahtanın %60'ı): `CoursePalette._seesawBoard/_seesawPost` + `CourseBuilder.DressBoard/DressPost`; `StationArtSetup.cs` dosyalar varsa palete bağlar. Collider tahtada kalır |
| F3 yuva + bayrak | Yuva çerçevesi dört kenarda aynı soluk kiriş modeli (`_seatRail`, uzun eksen X, kenar uzunluğuna esnetilir; `PlankSeatView`'in tint'i dokuyla çarpılır, o yüzden açık renk). Checkpoint direği bayraklı direk+kaide (`_flag`, 4 m boyunda, oran korunur); zemindeki sarı disk işlevsel yarıçap göstergesi olarak kaldı |
Doğrulama: render ve sahne görüntüsü, `ClaudeValidate.All` 0/0, Course 243 / Stations 67 / Cargo 16 geçti; kasa tahtayı devirdi (`Tip` 1,00), kalas yuvaya oturdu. M15 bitti (F3: Course 243 / Stations 67 / Cargo 16, validator 0/0).

