// API tabanı: canlı backend (Render). Yerelde çalışırken http://localhost:5000/api kullanılır.
const API_BASE = "https://kadro-unvan-hesaplama.onrender.com/api";

const $unvan = document.getElementById("unvan");
const $ogrenim = document.getElementById("ogrenim");
const $dereceKademe = document.getElementById("dereceKademe");
const $form = document.getElementById("maasForm");
const $formError = document.getElementById("formError");
const $btn = $form.querySelector(".btn-hesapla");

const $resultEmpty = document.getElementById("resultEmpty");
const $resultFilled = document.getElementById("resultFilled");
const $donemBadge = document.getElementById("donemBadge");

const tl = new Intl.NumberFormat("tr-TR", { style: "currency", currency: "TRY" });

init();

async function init() {
  try {
    const unvanlar = await getJSON(`${API_BASE}/unvanlar`);
    doldurSelect($unvan, unvanlar.map(u => ({ value: u.unvanAdi, label: u.unvanAdi })), "Unvan seçiniz…");
  } catch (err) {
    formHata("Unvan listesi yüklenemedi. Backend çalışıyor mu? (" + err.message + ")");
  }
}

// Unvan değişince -> öğrenim seçeneklerini getir, derece/kademe'yi kilitle
$unvan.addEventListener("change", async () => {
  sifirlaSelect($ogrenim, "Yükleniyor…", true);
  sifirlaSelect($dereceKademe, "Önce mezuniyet seçiniz", true);

  try {
    const secenekler = await getJSON(`${API_BASE}/unvanlar/${encodeURIComponent($unvan.value)}/ogrenim-secenekleri`);
    doldurSelect($ogrenim, secenekler.map(s => ({ value: s.value, label: s.label })), "Mezuniyet durumu seçiniz…");
    $ogrenim.disabled = false;
  } catch (err) {
    formHata("Mezuniyet seçenekleri alınamadı: " + err.message);
  }
});

// Öğrenim değişince -> derece/kademe seçeneklerini getir
$ogrenim.addEventListener("change", async () => {
  sifirlaSelect($dereceKademe, "Yükleniyor…", true);

  try {
    const url = `${API_BASE}/unvanlar/${encodeURIComponent($unvan.value)}/derece-kademe-secenekleri?ogrenim=${encodeURIComponent($ogrenim.value)}`;
    const secenekler = await getJSON(url);
    doldurSelect($dereceKademe, secenekler.map(s => ({ value: s.value, label: s.label })), "Derece/Kademe seçiniz…");
    $dereceKademe.disabled = false;

    // Giriş derece/kademesini varsayılan seçili yap
    const varsayilan = secenekler.find(s => s.varsayilanGiris);
    if (varsayilan) $dereceKademe.value = varsayilan.value;
  } catch (err) {
    formHata("Derece/Kademe seçenekleri alınamadı: " + err.message);
  }
});

// Hesapla
$form.addEventListener("submit", async (e) => {
  e.preventDefault();
  formHata("");

  const payload = {
    adSoyad: document.getElementById("adSoyad").value.trim(),
    unvanAdi: $unvan.value,
    ogrenimDurumu: $ogrenim.value,
    dereceKademe: $dereceKademe.value,
    evli: document.getElementById("evli").checked,
    cocukSayisi: Number(document.getElementById("cocukSayisi").value || 0)
  };

  if (!payload.unvanAdi || !payload.ogrenimDurumu || !payload.dereceKademe) {
    formHata("Lütfen unvan, mezuniyet durumu ve derece/kademe seçiniz.");
    return;
  }

  $btn.disabled = true;
  try {
    const sonuc = await postJSON(`${API_BASE}/hesaplama`, payload);
    sonucGoster(sonuc);
  } catch (err) {
    formHata("Hesaplama başarısız: " + err.message);
  } finally {
    $btn.disabled = false;
  }
});

function sonucGoster(sonuc) {
  document.getElementById("rAdSoyad").textContent = sonuc.adSoyad;
  document.getElementById("rUnvan").textContent = sonuc.unvanAdi;
  document.getElementById("rDereceKademe").textContent = sonuc.dereceKademe;
  document.getElementById("rDonem").textContent = sonuc.donem;
  $donemBadge.textContent = `Dönem: ${sonuc.donem}`;

  const tbody = document.getElementById("ledgerBody");
  tbody.innerHTML = "";
  sonuc.kalemler.forEach(k => {
    const tr = document.createElement("tr");
    tr.innerHTML = `<td>${k.ad}</td><td>${k.formul}</td><td class="num">${tl.format(k.tutar)}</td>`;
    tbody.appendChild(tr);
  });

  document.getElementById("rToplam").textContent = tl.format(sonuc.toplamMaas);

  $resultEmpty.hidden = true;
  $resultFilled.hidden = false;
}

// ---------- yardımcılar ----------
function doldurSelect(select, items, placeholder) {
  select.innerHTML = "";
  const ph = document.createElement("option");
  ph.value = ""; ph.textContent = placeholder; ph.disabled = true; ph.selected = true;
  select.appendChild(ph);
  items.forEach(({ value, label }) => {
    const opt = document.createElement("option");
    opt.value = value; opt.textContent = label;
    select.appendChild(opt);
  });
  select.disabled = false;
}

function sifirlaSelect(select, placeholder, disabled) {
  select.innerHTML = "";
  const ph = document.createElement("option");
  ph.value = ""; ph.textContent = placeholder; ph.disabled = true; ph.selected = true;
  select.appendChild(ph);
  select.disabled = disabled;
}

function formHata(mesaj) { $formError.textContent = mesaj || ""; }

async function getJSON(url) {
  const res = await fetch(url);
  if (!res.ok) throw new Error((await res.json().catch(() => ({}))).message || res.statusText);
  return res.json();
}

async function postJSON(url, body) {
  const res = await fetch(url, {
    method: "POST",
    headers: { "Content-Type": "application/json" },
    body: JSON.stringify(body)
  });
  if (!res.ok) throw new Error((await res.json().catch(() => ({}))).message || res.statusText);
  return res.json();
}

// ==================================================================
// Derece / Kademe İlerleme Hesaplama
// ==================================================================

const $dkForm = document.getElementById("dkForm");
const $dkFormError = document.getElementById("dkFormError");
const $dkHizmetListesi = document.getElementById("dkHizmetListesi");
const $dkAskerlikListesi = document.getElementById("dkAskerlikListesi");
const $donemSatirTemplate = document.getElementById("donemSatirTemplate");
const $dkResultEmpty = document.getElementById("dkResultEmpty");
const $dkResultFilled = document.getElementById("dkResultFilled");

// Başlangıçta her listede bir satır olsun (en az bir hizmet dönemi zorunlu).
dkSatirEkle($dkHizmetListesi);

document.querySelectorAll(".btn-ekle").forEach(btn => {
    btn.addEventListener("click", () => {
        const liste = btn.dataset.target === "hizmet" ? $dkHizmetListesi : $dkAskerlikListesi;
        dkSatirEkle(liste);
    });
});

function dkSatirEkle(liste) {
    const parca = $donemSatirTemplate.content.cloneNode(true);
    const satir = parca.querySelector(".donem-row");
    satir.querySelector(".btn-sil").addEventListener("click", () => {
        // Hizmet listesinde en az bir satır kalmalı; askerlik listesi tamamen boşalabilir.
        if (liste === $dkHizmetListesi && liste.children.length === 1) return;
        satir.remove();
    });
    liste.appendChild(parca);
}

function dkDonemleriOku(liste) {
    return Array.from(liste.querySelectorAll(".donem-row")).map(satir => ({
        baslangic: satir.querySelector(".donem-baslangic").value,
        bitis: satir.querySelector(".donem-bitis").value
    }));
}

$dkForm.addEventListener("submit", async (e) => {
    e.preventDefault();
    dkFormHata("");

    const hizmetDonemleri = dkDonemleriOku($dkHizmetListesi);
    const askerlikDonemleri = dkDonemleriOku($dkAskerlikListesi).filter(d => d.baslangic && d.bitis);

    if (hizmetDonemleri.some(d => !d.baslangic || !d.bitis)) {
        dkFormHata("Lütfen tüm hizmet dönemleri için başlangıç ve bitiş tarihi giriniz.");
        return;
    }

    const payload = {
        mevcutDerece: Number(document.getElementById("dkMevcutDerece").value),
        mevcutKademe: Number(document.getElementById("dkMevcutKademe").value),
        hizmetDonemleri,
        askerlikDonemleri,
        liseHazirlik: document.getElementById("dkLiseHazirlik").checked,
        olumluSicil: document.getElementById("dkOlumluSicil").checked,
        topluSozlesme: document.getElementById("dkTopluSozlesme").checked,
        yuksekLisans: document.getElementById("dkYuksekLisans").checked
    };

    const $btn = $dkForm.querySelector(".btn-hesapla");
    $btn.disabled = true;
    try {
        const sonuc = await postJSON(`${API_BASE}/dereceKademe/hesapla`, payload);
        dkSonucGoster(sonuc);
    } catch (err) {
        dkFormHata("Hesaplama başarısız: " + err.message);
    } finally {
        $btn.disabled = false;
    }
});

function dkSonucGoster(sonuc) {
    document.getElementById("dkMevcutDurum").textContent = sonuc.mevcutDurum;
    document.getElementById("dkYeniDurum").textContent = sonuc.yeniDurum;
    document.getElementById("dkHizmetGunu").textContent = `${sonuc.toplamHizmetGunu} gün`;
    document.getElementById("dkAskerlikGunu").textContent = `${sonuc.toplamAskerlikGunu} gün`;
    document.getElementById("dkNetGun").textContent = `${sonuc.netGun} gün`;
    document.getElementById("dkNetGunFormatli").textContent = sonuc.netGunFormatli;
    document.getElementById("dkKazanilan").textContent = `${sonuc.kazanilanDerece} derece / ${sonuc.kazanilanKademe} kademe`;
    document.getElementById("dkEkstra").textContent = `${sonuc.ekstraDerece} derece / ${sonuc.ekstraKademe} kademe`;
    document.getElementById("dkKalanKidem").textContent = sonuc.kalanKidem;
    document.getElementById("dkTerfiTarihi").textContent = sonuc.terfiTarihi;

    const $uyari = document.getElementById("dkUyari");
    if (sonuc.uyari) {
        $uyari.textContent = sonuc.uyari;
        $uyari.hidden = false;
    } else {
        $uyari.hidden = true;
    }

    $dkResultEmpty.hidden = true;
    $dkResultFilled.hidden = false;
}

function dkFormHata(mesaj) { $dkFormError.textContent = mesaj || ""; }