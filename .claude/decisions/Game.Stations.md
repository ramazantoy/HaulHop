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
