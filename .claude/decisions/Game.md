# HaulHop (oyun kararları — indeks)

Bu dosya yalnız indekstir; ayrıntı konu dosyalarında. Bir iş için yalnız ilgili dosyayı oku. Karar değişirse satır silinmez;
üstü çizilir, yenisi tarihle eklenir. Yeni alt sistem kendi `Game.<Konu>.md` dosyasını açar ve buraya bir satır ekler.
Framework kararları diğer dosyalarda (`README.md` indeksi); `Game*.md` template'te yok, cherry-pick'le çakışmaz.

| Dosya | Konu |
|---|---|
| `Game.Rules.md` | Çalışma kuralları: dil, kaynaklar, template, milestone, test, arayüz ve lisans kuralları |
| `Game.Identity.md` | Amaç, oyun, platform, kimlik (company/product/identifier), lisans, namespace, template tabanı |
| `Game.Platform.md` | Mağazalar (yayın yok, Spacewar 480), Steamworks.NET sürümü, oyuncu profili, Epic |
| `Game.UI.md` | UI Toolkit, menü yapısı, UI stack, gamepad ve tuş ipuçları, yükleme ekranı, font |
| `Game.Intro.md` | Intro videosu ve akışı |
| `Game.Audio.md` | Menü müziği, arayüz sesleri, ses dosyaları |
| `Game.Settings.md` | Kalite seviyeleri, FPS sınırı, varsayılanlar |
| `Game.Graphics.md` | Grafik hedefi (DX12, URP Lit, Forward+) |
| `Game.Network.md` | Mirror ve template kurallarıyla çakışmaları |
| `Game.Environment.md` | Kanyon ortamı: parkur verisi, durak listesi, terrain + kutu geometri, görünüm, serbest kamera |
| `Game.Vehicles.md` | Araç fiziği: WheelCollider seçimi, config, laboratuvar sahnesi, M4a/M4b/M5 bölmesi |
| `Game.Crane.md` | Vinç ve mıknatıs: eklemler, halat görseli, ağa hazırlık, tuşlar, erişim ölçümü, yön kararı (co-op sırası) |
| `Game.Stations.md` | Durak mekanizmaları: plaka, kapı, link grafiği, host/client eşlemesi, set yüksekliği, durak ilerlemesi |
| `Game.Template.md` | Template'e gidenler |

## Milestone'lar
| # | İçerik | Bitti |
|---|---|---|
| M0 | Kimlik, ana menü (UI Toolkit), ayarlar, krediler, Steam profil adı | 2026-12-01 |
| M1 | Intro videosu, menü müziği ve arayüz sesleri, yükleme ekranı, kalite seviyeleri ve FPS sınırı (build denemesi atlandı) | 2026-12-01 |
| M1b | Menü ekranlarının el çizimi stili (Krita sprite hattı), sekmeli ayarlar, kayan krediler, Steam avatarı (`Game.UI.md`) | 2026-12-01 |
| M2 | UI stack (panel push/pop, odak geri yükleme), input modları (Menu/Paused/Gameplay), gamepad ile menü, tuş ipuçları (Xbox/PS4/PS5/klavye, Kenney CC0), ayarlarda Genel sekmesi başa | 2026-12-02 |
| M3 | Kanyon ortamı: dokuz duraklı parkur (SO veri, kurallar, Rebuild), terrain + greybox, minimal stilize görünüm, serbest kamera (`Game.Environment.md`) | 2026-12-02 |
| M4a | Araç fiziği laboratuvarı: iki araç (WheelCollider, raycast'e karşı seçildi), takip kamerası, buggy yetenekleri (`Game.Vehicles.md`) | 2026-12-05 |
| M4c | Araç modelleri: Vinç Kamyon ve Buggy (Meshy), ayrı teker ve vinç parçaları, prefab'lar, `VehicleSizes` modellerden (`Game.Vehicles.md` "Model") | 2026-12-05 |
| M5 | Çalışan vinç ve mıknatıs: tabla, kol, halat, yük eklemde, kendi halat görseli, renkli bırakma halkası (`Game.Crane.md`) | 2026-12-05 |
| M6 | Mirror denemesi: `NetLab` sahnesi, sunucu yetkili iki oyuncu, asılı buggy client'ta (`Game.Network.md`) | client doğrulaması bekliyor |
| M7 | Steam lobisi + kendi Steam transport'u: Co-op menüsü, lobi (hazır, davet, katıl), NetLab'e host/client, Esc ile çıkış (`Game.Network.md`, `Game.UI.md`) | bitti (Steam'li iki kişilik deneme çalıştı); bağlanırken yükleme ekranı ve ölçümler açık |
| M8 | Co-op akışı: tek kişilik yol gitti, oturum modeli ve tek çıkış, lobide araç seçimi, birlikte başlama + gerçek yükleme perdesi, oyuncuya özel pause menüsü (dünya durmaz), anlık kopma bandı ve "Bağlantı koptu" modal'ı (`Game.Network.md` Faz A-E) | kod bitti (2026-12-08); Steam `FindingRoute` aşaması, iki pencere/Steam denemeleri açık |
| M9 | Araç ve vinç sesi, parçacık efektleri: hareketli ses kaynağı (framework `ISoundEmitters`), `VehicleFeel` sözleşmesi, katmanlı motor + ton, kayma, iniş/çarpma, nitro, toz, vinç/mıknatıs sesi, ağda `_feel` (`Game.Vehicles.md`, `Audio.md` "Emitter'lar") | kod bitti (2026-12-09); kulakla/gözle ve iki pencere denemeleri açık |
| M10 | Durak mekanizmaları F1-F2 (F2: kol, asansör, Nehir Kapısı): plaka + kapı, kol + asansör, Yüksek Set ve Nehir Kapısı zincirleri parkurda co-op (`Gameplay` sahnesi iki oyuncunun), set alçaltma, `CourseProgress` (`Game.Stations.md`) | kod bitti (2026-12-13); iki pencere denemesi açık |
| M11 | Parkurun eksikleri: F1 ağda taşınabilir kalas, F2 Yarık (kalas deposu, kol, köprü), F3 bitiş + süre (iki plaka, `RoomPhase.Finished`, HUD süresi, sonuç penceresi) (`Game.Stations.md`) | F1-F3 kod bitti (2026-12-17); F4 mancınık kod bitti (2026-12-18, host'ta ölçüldü, vinçle bırakma elle denenmedi); F5 Maden zinciri kod bitti (2026-12-20, host'ta ölçüldü; vinç ve mıknatıs adımları M14'te host'ta ölçüldü) |
| M12 | Host save'i: durak bazlı kayıt, lobide Devam / Baştan başla (`Game.Network.md` M12 F1) | F1 kodu bitti, Play doğrulaması ve elle deneme açık; F2 yeniden bağlanma sırada |
| M13 | Araç collider'ları: prefab'ta elle çizilmiş primitive'ler (şasi, kabin/kafes, tekerlere teğet tamponlar), runtime kurulum ve `ShellShape` gitti, atalet config'te kilitli (`Game.Vehicles.md` "Collider (M13)") | kod bitti (2026-12-20); Play'de ölçüldü, elle sürüş ve ağ denemesi açık |
| M14 | Parkuru bitirilebilir yapmak: Maden zinciri uçtan uca host'ta bitti; asılı kalasın eğilip dönmesi düzeltildi (`LoadLevel`, `Game.Crane.md`); kalan ölçümler `Game.Stations.md` "M14" | kod bitti (2026-12-21); client, Yüksek Set/Yarık vinç adımları ve gerçek sürüş açık |
