# HaulHop — vinç ve mıknatıs (M5)

Kod `Assets/Game/Scripts/Crane/` (`HaulHop.Crane`), config `Assets/Game/Vehicles/Crane.asset`, testler `Tests/Crane/`.

| Konu | Karar | Gerekçe |
|---|---|---|
| Sıra (2026-12-05; durum 2026-12-08) | Vinç (M5, bitti) → küçük sahnede Mirror denemesi (M6, bitti) → Steam lobisi (M7, bitti) → co-op akışı (M8, kod bitti) → **sıradaki:** plaka/kol/kapı/asansörle durak 1-2 ve parkurda co-op; yeniden bağlanma + durak bazlı host save'i (`Game.Network.md` "Açık") ayrı milestone. **M11 (durak 3-5 + bitiş):** F1 ağda kalas bitti, F2 Yarık kodu yazıldı, Play'de uçtan uca denemesi eksik, F3 bitiş + süre bitti (2026-12-17) (`Game.Stations.md`); F4 mancınık bitti (2026-12-18), F5 Maden zinciri bitti (2026-12-20, host'ta ölçüldü, vinç/mıknatıs adımları elle denenmedi) | Kullanıcı: showcase, amaç Steam co-op'u göstermek |
| Yükü düz tutma (M14, 2026-12-21) | Mıknatıs kargoyu (kalas, kasa; araç değil) tutarken `LoadLevel` açısal ivme verir: yukarısını dünya yukarısına çeker (`_loadLevelStiffness` 80), dönüşünü sönümler (`_loadLevelDamping` 12), kalasın uzun ekseni kamyonun yönüne ya da tersine hizalanır (`_plankHeadingStiffness` 36; kasa hizalanmaz). `ForceMode.Acceleration`: kütleden bağımsız. Yalnız host'ta (`TruckCrane.LevelLoad`) | Merkezden uzak tutulan 11 m'lik kalas sarkaç gibi 40-70° eğilip yaw'dan kayıyor, yuvaya (yaw ±30°) oturmuyordu. Ölçüm: eğim 15-69° → 1-18°; yuvaya 3/4 oturdu (başarısız: 2 m kayık tutuşta kalas kabine binmişti) |
| Yük | Mıknatıs ayrı Rigidbody; kamyona yalnız mesafe sınırlayan `ConfigurableJoint` (halat boyu), yüke `FixedJoint`. Halat eklemi `TruckCrane.Awake`'te eklenir | Gevşeyebilir, uzayamaz; sallanma bedava |
| Halat görseli | Kendi kodumuz, LineRenderer: `RopeShape` (gevşekte parabol), `RopeSway` (ortanın gecikmeli sallanması). Fiziğe dokunmaz; tam halat simülasyonu, çarpışma, paket yok | Kullanıcı kararı (2026-12-05) |
| Salınım sönümü | Gergin asılı mıknatıs ve yükün kol ucuna göre yatay hızı `SwingDamping` ile alınır (0 kapatır) | Hassas bırakma; dünya sönümü sürüşte yükü geride sürüklerdi |
| Ağa hazırlık | `CraneControls` (komut) → `CraneRules.Step` → `CraneState` (eşlenecek durum). `TruckCrane`'de simülasyon (eklem, tutma) ve görünüm (tabla/kol) ayrı | Mirror'da sunucu yetkili |
| Taşınan buggy | `VehicleBody.Carried`: zıplama, nitro, havada kontrol kapalı. Buggy ya da kamyon ışınlanınca (`VehicleBody.Placed`) yük hemen bırakılır (`DestroyImmediate`) | Ertelenen yok etmede eklem bir fizik adımı yaşayıp kamyonu savurdu (ölçüldü) |
| Tuşlar | Q/E tabla, Z/X kol, F/R halat sal/sar, Space mıknatıs; gamepad D-pad tabla ve kol, LB/RB halat, A mıknatıs | Space buggy'nin zıplamasıyla aynı: her araç kendi action'ını okur |
| Halka (2026-12-05) | Mıknatısın altındaki halka: beyaz kapalı, sarı açık, yeşil yük tutuyor (renkler config'te, MaterialPropertyBlock). Yalnız halat salınmışken ya da mıknatıs açıkken görünür. Tutma menzili 0,6 m kaldı | Kullanıcı Space'e bastı, mıknatıs 0,75 m yukarıdaydı ve ekranda hiçbir şey söylemiyordu; menzili büyütmek yükü boşlukla astırırdı |
| Laboratuvar | "Crane Yard": 3 m ve 5 m set, 300 kg manyetik kasa (başlangıcın sağında) | |

## Ölçüm (2026-12-05, laboratuvar, fizik elle adımlandı)
| Kol açısı | Uç yüksekliği (m) | Yan erişim, kamyon ortasından (m) | Taşınan buggy'nin teker altı, yaklaşık (m) |
|---|---|---|---|
| 14° | 3,6 | 5,1 | 0,4 (ölçülen) |
| 30° | 5,0 | 4,7 | 2,2 |
| 45° | 6,2 | 3,9 | 3,3 |
| 60° (en yüksek) | 7,1 | 2,8 | 4,1 (ölçülen) |

- Buggy yüküyle halat uzaması 0,00 m, kamyonun en büyük yatması 3,4°, titreme görülmedi (eklem kütle ölçekleri 1).
- **5 m set (Yüksek Set) erişilemiyor.** 3 m erişilir. 60°'de buggy kamyonun yanına değecek kadar yakın (gereken ~2,95).
- 60°'de yükle dönüşten 4 sn sonra salınım sürüyor (mıknatıs 0,5 m/s): `SwingDamping` sürülerek ayarlanır.

## Açık
- ~~5 m set~~ Karar (2026-12-13): buggy seti 3 m'ye alçaltıldı, uçurum 5 m (`Game.Stations.md`).
- Katlı duruşta mıknatıs kabinin önünde asılı; sürerken sallanıp kamyonun içinden geçebilir (çarpışma kapalı).
- Kullanıcı sürdü: "fena değil" (2026-12-05). Gevşek halatın görünümü ayrıca doğrulanmadı.
- Tuş ipucu/HUD, üstten bırakma kamerası. Ses ve tutma kıvılcımı M9 Faz 3'te (`Game.Vehicles.md`).
- Kullanıcı fikri (2026-12-05): tutma/bırakma için mıknatıs VFX'i. Planlanmadı.
