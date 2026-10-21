# Kadro Unvanına Göre Maaş Hesaplama

.NET 8 (Onion Architecture) backend + vanilla HTML/CSS/JS frontend ile hazırlanmış
bir memur maaşı hesaplama uygulaması. Panelde ad-soyad girilir, kadro unvanı seçilir;
unvana göre mezuniyet durumu ve derece/kademe seçenekleri otomatik daralır; "Hesapla"
butonu bileşen bazında dökümü ve toplam maaşı gösterir.

## Klasör Yapısı

```
backend/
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
İleride JSON seed yerine gerçek bir veritabanı (EF Core) kullanmak isterseniz sadece
`Infrastructure` katmanını değiştirmeniz yeterlidir — `Application` ve `API` değişmez.

## Çalıştırma

```bash
cd backend/src/MaasHesaplama.API
dotnet run
```

Swagger arayüzü: `https://localhost:5001/swagger`

`frontend/index.html` dosyasını doğrudan tarayıcıda açabilir veya `Live Server` gibi
bir statik sunucuyla servis edebilirsiniz. `frontend/js/app.js` içindeki `API_BASE`
değişkenini backend portunuzla eşleştirin. CORS, `Program.cs`'de tüm origin'lere açıktır
(geliştirme amaçlıdır; production'da kısıtlayın).

## Veri Kaynakları

1. **`kadro_unvanlari_seed.json`** — yüklediğiniz Excel'den (`Kadro Unvanlarına Göre
   Öğrenim Durumu / Giriş Derece-Kademe Tablosu`) `tools/excel_to_json.py` ile birebir
   üretildi: 67 kadro unvanı, her biri için 7 öğrenim seviyesinde giriş derece/kademesi
   ve derece bazlı ek gösterge puanları. **Gerçek veridir.**

2. **`katsayilar_seed.json`** — gönderdiğiniz fotoğraftaki "2026 Temmuz" Maaş/Taban
   Aylığı/Yan Ödeme katsayıları. **Gerçek veridir.**

3. **`puan_tablosu_seed.json`** — Özel Hizmet Tazminatı, Ek Ödeme, İş Güçlüğü ve Temel
   Maaş gösterge puanları. Fotoğraftaki jenerik tablolarda bu hücreler "Puan" olarak
   placeholder bırakılmış (unvan/derece bazlı resmi cetvelden gelir, Excel'de yoktu).
   Bu proje bu puanları **7 hizmet grubuna** (Üst Yönetici, Müdür/Şef, Uzman/Teknik,
   Sağlık, Zabıta/İtfaiye, Memur, Yardımcı Hizmet) göre **temsili** değerlerle
   doldurmuştur — **canlıya almadan önce ilgili yılın resmi Ek Ödeme Kararnamesi
   cetveliyle güncelleyin.** Yemek Parası (2100), Taban Aylık Puanı (1000), İlave
   Ödeme Puanı (15965), Aile Yardımı Puanı (2273) ve Çocuk Parası Puanı (250)
   fotoğraftan alınan sabit/gerçek değerlerdir.

4. **`unvan_puan_grubu_seed.json`** — 67 unvanın yukarıdaki 7 gruptan hangisine
   dahil olduğunu eşler (anahtar kelime bazlı otomatik sınıflandırıldı, gerekirse
   elle düzeltin).

## Hesaplama Mantığı

Her bileşen fotoğraftaki tablo düzenine birebir uyar:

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
