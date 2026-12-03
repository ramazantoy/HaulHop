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
| Teker tamponu ve pahlı gövde (2026-12-03) | Her süspansiyon üstünde teker yarıçapının 0,9'u kadar küre collider (`BumperShare`); gövde, alt kenarları pahlı (kamyon 0,4 m, buggy 0,3 m; `Chamfer`) konveks mesh (`ShellShape`). İkisi de düşük sürtünmeli (0,1, Minimum). Düz zeminde oturuş değişmedi (teker ışını kendi gövdesinin collider'ını görmez) | WheelCollider yalnız aşağı ışın atar: teker basamak yüzünün içinden geçip üstüne sıçrıyor (glitch), dipte kalıyor, gövde kenara binip tekerler boşa düşüyordu (kullanıcı ekran görüntüsü, 1 m basamakta ölçüldü) |
| Tırmanma sınırı | Ölçülen: kamyon (r 0,6) 0,6 m basamağa çıkar, 1 m'de düz durur (gövde binmez); buggy (r 0,45) 0,3 m'yi hızla geçer, 0,6 m'de önü çıkar arkası kalır, geri çıkabilir. Parkurda buggy'nin sürerek çıkacağı basamak ≤ ~0,4 m, kamyonunki ≤ ~0,6 m; yükseği zıplama/rampa/kol ister (Kasa Basamağı 1,6 m kasa: zıplama) | Gerçekçi: teker yarıçapından yüksek basamak sürerek çıkılmaz |
| Kurulum | `.claude/scripts/VehicleLabSetup.cs` (`ClaudeVehicleLabSetup.Run`): sahneyi baştan kurar; var olan config'lere dokunmaz (ayarlanmış sayılar kalır) | |

## Doğrulama
- Play + Step: iki backend'de de iki araç 2 sn içinde dengede oturuyor (hız < 0,01 m/s), hata yok. Kontrol doğrudan
  verilerek 2 sn tam gaz: WheelCollider buggy 5,8 / kamyon 4,7 m/s; raycast buggy 9,0 m/s. Çekiş kontrolünden sonra buggy
  10,0 m/s.
- Odaksız Editor'da gerçek girdi oyuna ulaşmaz: sürüş hissi, kamera ve kıyas kullanıcıda.
- Testler `Tests/Vehicles/` (31): `Drivetrain`, `Steering`, `AntiRoll`, zıplama/nitro/havada kontrol, `TractionControl`, `ShellShape`. Her dosyanın kaynağı bir kez
  bilerek bozuldu (falloff karesi, dönüş hızı dt'siz, eksen eşleşmesi, nitro başlama eşiği, çekiş kontrolünde geri yön, gövde alt yüzeyinin içeri çekilmesi), her dosyada test kırıldı.

## Açık
- WheelCollider ayar turları: patinaj (çekiş kontrolü) ve basamak kilitlenmesi (tampon + pahlı gövde) çözüldü; yokuşta durma
  kullanıcı denemesinde iyi. Sırada düşük hızda titreme, kamyonun ağırlığıyla friction stiffness.
- `CourseRules` basamak yüksekliğini teker yarıçapına göre denetlemiyor; parkur araçlara bağlanınca eklenmeli. Çekiş kontrolü güç kaydırmasını (gazla kuyruk attırma) da kısar; drift el freniyle.
- `TagManager.asset` Editor'da v2→v3 format yükseltmesiyle diske yazılabiliyor (içerik aynı); commit'e girmesin.
- M4b: aracı izleyen 3D ses için `ISounds`'ta hareketli kaynak yok (`Game.Template.md`).
