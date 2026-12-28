# HaulHop — kimlik ve kaynaklar

| Konu | Karar | Gerekçe |
|---|---|---|
| Amaç | Portfolyo oyunu; hiçbir mağazada yayınlanmaz, sonunda repo açık kaynak. Steam entegrasyonu gösterim için | Kullanıcı kararı (2026-12-01) |
| Oyun | İki oyunculu asimetrik co-op araç bulmacası: Vinç Kamyon (mıknatıslı vinç, ağır plaka) + Buggy (zıplama, nitro). Tek kanyon parkuru, ~~altı~~ beş durak (2026-12-05) | Kullanıcının three.js demosu ve GDD'si (`Design/`) |
| Kaynaklar | Demo mekanik ve sayı referansı (araç ölçüleri, ayar değerleri, parkur verisi); kodu port edilmez | Demo sunucu yetkili JS + Rapier; burada Unity fiziği ve Mirror |
| Platform | Windows (Standalone), yatay | PC co-op |
| Template'in sahada denenmesi | Framework burada yamanmaz. Sorun "Template'e gidenler"e yazılır, template'te düzeltilir, `git cherry-pick -x` ile alınır | İki kopya ayrışırsa düzeltme geri taşınamaz |
| Başlangıç noktası | Template `07c9b07` ile `Assets/` ağacı aynı (ilk commit, geçmiş ayrı); `template` remote'unda | Cherry-pick'in temeli |
| Tasarım kaynakları | `Design/` gitignored | Taslak tasarım public repoda koddan farklı şey söyler |
| Kimlik | Company `RamazanToy`, Product `Haul Hop` (görünen ad boşluklu; repo, namespace ve identifier bilerek birleşik `HaulHop`), sürüm 0.1.0; identifier `com.ramazantoy.haulhop` (override açık, küçük harf) | persistentDataPath bu adlardan türer |
| Lisans | MIT, kökte `LICENSE`; kod ve proje için üretilen görseller (2026-12-28, `Game.Rules.md`) | Açık kaynak portfolyo |
| Namespace | `HaulHop`; özellik başına `HaulHop.<Özellik>`. Asmdef adı `Game` kalır | Araçlar asmdef'i sabit adla bulur |
