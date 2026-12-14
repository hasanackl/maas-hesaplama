# Kadro Unvanına Göre Maaş Hesaplama

.NET 8 (Onion Architecture) backend + vanilla HTML/CSS/JS frontend ile hazırlanmış
bir memur maaşı hesaplama uygulaması. Panelde ad-soyad girilir, kadro unvanı seçilir;
unvana göre mezuniyet durumu ve derece/kademe seçenekleri otomatik daralır; "Hesapla"
butonu bileşen bazında dökümü ve toplam maaşı gösterir. Ayrıca hizmet ve askerlik
dönemlerine göre derece/kademe ilerlemesi ve bir sonraki terfi tarihi hesaplanır.

## Canlı Demo

- Uygulama: https://kadro-unvan-hesaplama-web.onrender.com
- API (Swagger): https://kadro-unvan-hesaplama.onrender.com/swagger

Backend Render'ın ücretsiz katmanında Docker ile çalışır; 15 dakika istek gelmezse uyku
moduna geçer, ilk istek 30-60 saniye sürebilir. Frontend Render Static Site olarak yayında.

## Klasör Yapısı

```
backend/
  Dockerfile                       <- Render için çok aşamalı (SDK -> ASP.NET runtime) imaj
  MaasHesaplama.sln
  src/
    MaasHesaplama.Domain/          <- Entity'ler, enum'lar, value object'ler (bağımlılığı YOK)
    MaasHesaplama.Application/     <- DTO'lar, interface'ler (port), MaasHesaplamaService (iş kuralları)
    MaasHesaplama.Infrastructure/  <- Repository implementasyonları + JSON seed verisi
    MaasHesaplama.API/             <- Controller'lar, Program.cs (composition root), Swagger
frontend/
  index.html
  css/style.css
  js/app.js
tools/
  excel_to_json.py                 <- Excel'i seed JSON'a dönüştüren script
```

### Onion Architecture akışı
`API -> Application -> Domain` yönünde bağımlılık; `Infrastructure`, `Application`'daki
arayüzleri (IKadroUnvaniRepository, IKatsayilarRepository, IPuanRepository) implemente
eder ve `API`'nin `Program.cs`'inde DI ile bağlanır. Domain hiçbir katmana bağımlı değildir.
JSON seed yerine gerçek bir veritabanına (EF Core) geçişte sadece `Infrastructure`
katmanı değişir — `Application` ve `API` aynı kalır.

## Çalıştırma

```bash
cd backend/src/MaasHesaplama.API
dotnet run
```

Swagger arayüzü: `https://localhost:5001/swagger`

Frontend için `frontend/index.html` dosyası tarayıcıda ya da `Live Server` gibi bir statik
sunucuyla açılır. Yerelde çalışırken `frontend/js/app.js` içindeki `API_BASE` değeri
`http://localhost:5000/api` yapılır. CORS, `Program.cs`'de tüm origin'lere açıktır
(demo amaçlı; gerçek kullanımda sadece frontend adresine kısıtlanmalıdır).

### Docker ile

```bash
cd backend
docker build -t maas-hesaplama .
docker run -p 10000:10000 maas-hesaplama
```

## Veri Kaynakları

1. **`kadro_unvanlari_seed.json`** — Excel tablosundan (`Kadro Unvanlarına Göre
   Öğrenim Durumu / Giriş Derece-Kademe Tablosu`) `tools/excel_to_json.py` ile birebir
   üretildi: 67 kadro unvanı, her biri için 7 öğrenim seviyesinde giriş derece/kademesi
   ve derece bazlı ek gösterge puanları. **Gerçek veridir.**

2. **`katsayilar_seed.json`** — "2026 Yılı Memur Bileşen Hesaplama Tablosu"ndaki "2026 Temmuz" Maaş/Taban
   Aylığı/Yan Ödeme katsayıları. **Gerçek veridir.**

3. **`puan_tablosu_seed.json`** — Özel Hizmet Tazminatı, Ek Ödeme, İş Güçlüğü ve Temel
   Maaş gösterge puanları. Hesaplama tablosunda bu hücreler "Puan" olarak
   placeholder bırakılmış (unvan/derece bazlı resmi cetvelden gelir, Excel'de yoktu).
   Bu proje bu puanları **7 hizmet grubuna** (Üst Yönetici, Müdür/Şef, Uzman/Teknik,
   Sağlık, Zabıta/İtfaiye, Memur, Yardımcı Hizmet) göre **temsili** değerlerle
   doldurmuştur — **gerçek kullanımda ilgili yılın resmi Ek Ödeme Kararnamesi
   cetveliyle güncellenmelidir.** Yemek Parası (2100), Taban Aylık Puanı (1000), İlave
   Ödeme Puanı (15965), Aile Yardımı Puanı (2273) ve Çocuk Parası Puanı (250)
   tablodan alınan sabit/gerçek değerlerdir.

4. **`unvan_puan_grubu_seed.json`** — 67 unvanın yukarıdaki 7 gruptan hangisine
   dahil olduğunu eşler (anahtar kelime bazlı otomatik sınıflandırıldı).

## Hesaplama Mantığı

Her bileşen resmi hesaplama tablosundaki düzene birebir uyar:

| Bileşen | Formül |
|---|---|
| Temel Maaş | Gösterge Puanı × Maaş Katsayısı |
| Taban Aylık | 1000 × Taban Aylığı Katsayısı |
| Ek Gösterge | Ek Gösterge Puanı (derece bazlı, Excel) × Maaş Katsayısı |
| Özel Hizmet Tazminatı | 9500 × Maaş Katsayısı / 100 × Puan |
| Ek Ödeme | 9500 × Maaş Katsayısı / 100 × Puan |
| İş Güçlüğü | Puan × Yan Ödeme Katsayısı |
| İlave Ödeme | 15965 × Maaş Katsayısı |
| Yemek Parası | 2100 × Maaş Katsayısı |
| Aile Yardımı (evliyse) | 2273 × Taban Aylığı Katsayısı |
| Çocuk Parası (varsa) | 250 × Maaş Katsayısı × çocuk sayısı |
| Makam Tazminatı (varsa) | Puan × Maaş Katsayısı |

`Toplam Maaş` = yukarıdaki kalemlerin toplamı. Bu, brüt gösterge bazlı bir tutardır;
gerçek **net maaş** için SGK/Emekli Sandığı kesintisi, gelir vergisi ve damga vergisi
gibi kesintilerin ayrıca uygulanması gerekir (bu proje kapsamı dışında bırakılmıştır,
`MaasHesaplamaService`'e yeni bir adım olarak eklenebilir).

## Genişletme Fikirleri
- EF Core + SQL Server/PostgreSQL'e geçiş (yalnızca Infrastructure değişir)
- Net maaş hesabı (SGK/vergi kesintileri)
- Tabip için "Günlük İş Yeri Hekimi Ek Ödemesi" gibi unvana özel ekstra bileşenler
- Kullanıcı girişi + geçmiş hesaplamaların kaydedilmesi
- xUnit ile `MaasHesaplamaService` için formül testleri
