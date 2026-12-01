# HaulHop — ağ

| Konu | Karar | Gerekçe |
|---|---|---|
| Ağ | Mirror, kendi milestone'unda. Steam transport'u Steamworks.NET tabanlı (FizzySteamworks): tek Steam SDK. Mirror'ın kendi sahne yükleme ve `Instantiate` yolu template kurallarıyla çakışır (`ISceneLoader`, `IObjectResolver`); `Assets/` altındaki kodu tarayan validator'lar Mirror'ın kaynağını da görür. İkisi ağ milestone'unda çözülür | Kullanıcı kararı; 2 kişilik host-client'a uygun, olgun |
