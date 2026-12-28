# Haul Hop

[English](README.md)

Windows için, Unity 6.3 (URP) ile yapılmış, iki oyunculu asimetrik bir co-op araç bulmacası. Bir oyuncu mıknatıslı vinci olan
**Vinç Kamyon**'u, öbürü zıplayıp nitro kullanabilen çevik **Buggy**'yi sürer. Kanyon parkurunu hiçbiri tek başına bitiremez:
buggy kamyonun erişemediği anahtarlara ulaşır, kamyon buggy'nin taşıyamadığı şeyleri kaldırır, taşır ve yerine koyar.

Bu bir portfolyo projesidir, hiçbir mağazada yayınlanmaz. Steam yalnız çevrimiçi co-op'u göstermek için kullanılır: lobi,
davet ve Steam üzerinden bağlantı; Valve'in test uygulamasıyla (Spacewar, 480) Development build'de çalışır.

![Vinç Kamyon Buggy'yi sete kaldırıyor](Media/crane-lift.gif)

## Oyun

- **Vinç Kamyon:** altı teker, dönen tabla, kol, halat ve mıknatıs. Buggy'yi set başlarına çıkarır, kalas ve kasa taşır.
- **Buggy:** hafif ve hızlı; zıplama ve nitro var.
- **Parkur:** at nalı biçiminde bir kanyon ve beş durak: Nehir Kapısı, Yüksek Set, Yarık, mancınık ve Maden. Basınç plakası,
  kol, kapı, asansör, taşınabilir kalas ve buggy'yi fırlatan bir tahterevalli kullanılır. İki araç da bitiş plakalarına
  geçince parkur biter; süre tutulur.
- **Co-op akışı:** Steam lobisi, araç seçimi, hazır, birlikte başlama, iki dünya da gelene kadar yükleme perdesi, oyuncuya
  özel pause (dünya durmaz), "partner ayrıldı" penceresi, host'un ilerlemesi durak bazlı kaydedilir ve lobide Devam edilir.
- Klavye ve gamepad ile menü, el çizimi menü stili, İngilizce ve Türkçe.

| Kasa tahterevalliye, Buggy havaya | Boşluğun üstünden nitroyla |
|---|---|
| ![Kamyon kasayı tahterevalliye bırakıp Buggy'yi fırlatıyor](Media/seesaw.gif) | ![Buggy setteki boşluğu atlıyor](Media/buggy-jump.gif) |

| Kanyon | Ana menü |
|---|---|
| ![Kanyon parkuruna yukarıdan bakış](Media/canyon.png) | ![Ana menü](Media/menu.png) |

Klipler Unity Editor'da, oyunun kendi fiziğiyle ve betikli sürüşle çekildi; bir co-op oturumunun kaydı değildir.

## Kontroller

| | Klavye | Gamepad |
|---|---|---|
| Sürüş | W A S D / oklar | sol analog, tetikler |
| El freni | Sol Ctrl | B |
| Buggy zıplama / nitro | Space / Sol Shift | A / X |
| Vinç tablası / kolu | Q E / Z X | D-pad |
| Halat sal / sar | F / R | LB / RB |
| Mıknatıs aç / kapa | Space | A |
| Aracı sıfırla | Backspace | View |
| Pause | Esc | Menu |

## Nasıl yapıldı

- **Fizik:** çekiş kontrolü ve anti-roll'lü `WheelCollider` araçlar, prefab'larda elle çizilmiş primitive collider'lar, yükü
  düz tutan halat ve mıknatıs eklemi.
- **Ağ:** [Mirror](https://github.com/MirrorNetworking/Mirror), sunucu yetkili, Steam lobisiyle
  [FizzySteamworks](https://github.com/Chykary/FizzySteamworks) üzerinden. Parkur durumu (plaka, kapı, asansör, kalas,
  bitiş) eşlenir; kayıt host'ta durur.
- **Mimari:** VContainer scope'ları, MessagePipe, UniTask, PrimeTween, sürümlü JSON kayıt, input modları, hareketli
  kaynaklı havuzlu ses. Ayrıntı ve kodun uyduğu kurallar framework dokümanlarında (aşağıda).
- **Test ve kontrol:** framework ve oyun kuralları için EditMode testleri; her build'den önce sahneleri, scope kayıtlarını
  ve proje kurallarını denetleyen validator (**AF > Validate All**).

## Çalıştırma

1. Windows Build Support (IL2CPP) ile **Unity 6000.3.27f2** (6.3 LTS) kur.
2. Clone'dan önce [Git LFS](https://git-lfs.com) kur: model, doku ve sesler orada durur.
3. Projeyi aç. OpenUPM paketleri için Unity eksik imza diyaloğu açar; kabul et.
4. `Intro` sahnesini açıp Play'e bas ya da **AF > Build > Development** ile build al.
5. Co-op iki kopya ister. Steam için exe'nin yanına `480` yazan `steam_appid.txt` koy ve Steam açık olsun; iki oyuncu da
   Spacewar test uygulamasını kullanır, oyun içi lobiden arkadaşını davet edebilirsin. Steam yoksa lobi yerel host'a düşer.

Debug göstergesini kapatmak için (örneğin kayıt alırken) Development build'i `-nohud` ile başlat.

Development build, Unity Pipeline paketinin kendisine gelen kodu çalıştıran yerel bir HTTP sunucusunu taşır. Kimseye verme.

## Durum

Showcase olarak oynanabilir ve eksiksiz. İki oyuncu, iki ayrı makinede, Steam üzerinden lobi davetinden bitişe kadar bütün
parkuru oynadı. Açık kalanlar: client tarafı gecikme ölçümlerinin sayıyla alınması ve düşen client için "Yeniden bağlan"
düğmesi.

## Dokümantasyon

Oyunun sistemlerinin nasıl çalıştığını anlatan rehberler (İngilizce), [`Assets/Game/Documentation~/`](Assets/Game/Documentation~/) altında:
[Architecture](Assets/Game/Documentation~/Architecture.md) (buradan başla),
[Araçlar ve vinç](Assets/Game/Documentation~/Vehicles.md),
[Parkur ve duraklar](Assets/Game/Documentation~/Course.md),
[Networking](Assets/Game/Documentation~/Networking.md),
[Arayüz ve ses](Assets/Game/Documentation~/UIAndAudio.md).

## Depo haritası

- `Assets/Game/`: oyun (`Game` assembly'si, namespace `HaulHop`).
- `Assets/Framework/`: yeniden kullanılabilir framework (`AF.*`); dokümanlar
  [`Assets/Framework/Documentation~/`](Assets/Framework/Documentation~/) altında. Framework kendi Unity şablonumdan geldi;
  genel bakışı [Framework.tr.md](Assets/Framework/Documentation~/Framework.tr.md).
- `.claude/decisions/`: karar günlüğü, konu başına bir dosya; giriş `Game.md`.

## Yapım

Oyun tasarımı, mimari, kararlar ve review Ramazan Toy'a ait. Kodun büyük kısmı bu yönlendirmeyle Claude Code ile yazıldı;
o commit'lerde Co-Authored-By satırı var. `CLAUDE.md` ve `.claude/` işin uyduğu kuralları ve karar günlüğünü tutar.

## Lisans ve krediler

Kaynak kod ve bu proje için üretilen görseller (modeller, sprite'lar, arka planlar, intro videosu) MIT ([LICENSE](LICENSE)).
Üçüncü taraf kod, font, ses ve dokular kendi lisansında kalır. Kaynaklar ve modellerin üretildiği Meshy gibi araçlar
[Assets/Game/Credits.txt](Assets/Game/Credits.txt) dosyasında listelidir; oyunun kredi ekranı da bu dosyadır.
