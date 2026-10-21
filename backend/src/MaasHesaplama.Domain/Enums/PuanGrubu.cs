namespace MaasHesaplama.Domain.Enums;

/// <summary>
/// Özel Hizmet Tazminatı / Ek Ödeme / İş Güçlüğü gibi bileşenlerin puanları, unvanın
/// hizmet sınıfına göre gruplanır (örn. GİH-Yönetici, Teknik Hizmetler, Sağlık Hizmetleri...).
/// Bu proje kapsamında KadroUnvani -> PuanGrubu eşlemesi Infrastructure katmanındaki
/// seed dosyasında tutulur; gerçek puan değerleri ilgili yıla ait Bakanlar Kurulu Kararı
/// eki cetvelden alınıp güncellenmelidir (bkz. README).
/// </summary>
public enum PuanGrubu
{
    UstYonetici = 1,       // Genel Sekreter, Daire Başkanı vb.
    MudurSef = 2,          // Şube Müdürü, Şef, Özel Kalem Müdürü vb.
    UzmanTeknikYuksek = 3, // Mühendis, Mimar, Avukat, Uzman vb. (lisans + üstü uzmanlık)
    Saglik = 4,            // Tabip, Hemşire, Sağlık Memuru vb.
    ZabitaItfaiye = 5,     // Zabıta, İtfaiye grubu
    Memur = 6,             // Memur, Bilgisayar İşletmeni, Tekniker, Teknisyen vb.
    YardimciHizmet = 7     // Hizmetli, Şoför, Gassal vb.
}
