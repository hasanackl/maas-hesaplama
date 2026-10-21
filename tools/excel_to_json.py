"""
Kadro_Unvanlari_Derece_Tablosu.xlsx -> kadro_unvanlari_seed.json

Excel yeniden düzenlendiğinde bu script'i çalıştırıp çıktıyı
backend/src/MaasHesaplama.Infrastructure/SeedData/kadro_unvanlari_seed.json
üzerine kopyalayın.

Kullanım:
    pip install openpyxl
    python excel_to_json.py Kadro_Unvanlari_Derece_Tablosu.xlsx kadro_unvanlari_seed.json
"""
import sys
import json
import openpyxl

OGRENIM_SEVIYELERI = ['İlkokul', 'Ortaokul', 'Lise', 'Ön Lisans', 'Lisans', 'Yüksek Lisans', 'Doktora']
DERECE_BANTLARI = ['1D', '2D', '3D', '4D', '5D', '6D', '7D', '8D']
EK_GOSTERGE_BASLANGIC_KOLONU = 11  # K sütunu


def main(xlsx_yolu: str, json_yolu: str) -> None:
    wb = openpyxl.load_workbook(xlsx_yolu, data_only=True)
    ws = wb['Derece Tablosu']

    kayitlar = []
    for satir in range(5, ws.max_row + 1):
        unvan = ws.cell(row=satir, column=2).value
        if not unvan or not isinstance(unvan, str):
            continue

        giris = {}
        for i, seviye in enumerate(OGRENIM_SEVIYELERI):
            deger = ws.cell(row=satir, column=4 + i).value
            giris[seviye] = None if deger in (None, '—') else deger

        ek_gosterge = {}
        kolon = EK_GOSTERGE_BASLANGIC_KOLONU
        for seviye in OGRENIM_SEVIYELERI:
            bant_degerleri = {}
            for bant in DERECE_BANTLARI:
                deger = ws.cell(row=satir, column=kolon).value
                bant_degerleri[bant] = None if deger in (None, '—') else deger
                kolon += 1
            ek_gosterge[seviye] = bant_degerleri

        kayitlar.append({
            "sira": ws.cell(row=satir, column=1).value,
            "unvan": unvan,
            "asgariOgrenim": ws.cell(row=satir, column=3).value,
            "girisDereceKademe": giris,
            "ekGostergeTablosu": ek_gosterge
        })

    with open(json_yolu, 'w', encoding='utf-8') as f:
        json.dump(kayitlar, f, ensure_ascii=False, indent=2)

    print(f"{len(kayitlar)} kadro unvanı '{json_yolu}' dosyasına yazıldı.")


if __name__ == "__main__":
    if len(sys.argv) != 3:
        print(__doc__)
        sys.exit(1)
    main(sys.argv[1], sys.argv[2])
