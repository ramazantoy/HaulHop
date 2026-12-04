# HaulHop — grafik

| Konu | Karar | Gerekçe |
|---|---|---|
| Hedef | DX12 + URP Lit (PBR), Linear renk uzayı, Forward+. Mevcut proje ayarları bunu karşılıyor | Kullanıcı kararı (2026-12-01) |
| Zamanlama | PBR asset'leri, ışık işi ve kalite seviyelerinin ince ayarı görsel milestone'da | M1 kapsamı dışı |

| Gölge (2026-12-04) | High: 150 m, 4096, depth/normal bias 1,5; Medium: 80 m; Low: 50 m. SSAO üçünde de `PC_Renderer`'dan (zaten vardı) | Kanyon duvarı 50 m'de gölgesiz kalıyordu |
| Gök (2026-12-04) | HDRI cubemap + skybox ambient/yansıma (`Game.Environment.md`) | |

Kalite seviyelerinin bugünkü farkı: `Game.Settings.md`.
