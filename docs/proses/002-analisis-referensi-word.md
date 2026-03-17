# Proses: Analisis Referensi Word (Format Administrasi Terbaru)

## Tujuan

Menganalisis berkas referensi Word pada `referensi/format-administrasi/word/` sebagai dasar penyusunan rencana TODO pengembangan domain dan fitur aplikasi.

Keluaran yang diharapkan:

- Inventaris dokumen dan struktur field (berbasis dokumen Word terbaru).
- Rencana TODO berurutan (Domain -> UseCase -> Repository -> UI -> Template runtime).
- Spesifikasi placeholder template Word runtime dengan gaya yang konsisten dengan modul contoh yang sudah ada (format `{{...}}`).

## Referensi Yang Dianalisis

Folder: `referensi/format-administrasi/word/`

- `ModelN1.docx` (Model N1, Pengantar Nikah)
- `ModelN2.docx` (Model N2, Permohonan Kehendak Nikah)
- `ModelN4.docx` (Model N4, Persetujuan Calon Pengantin)
- `ModelN5.docx` (Model N5, Surat Izin Orang Tua)
- `ModelN6.docx` (Model N6, Surat Keterangan Kematian)
- `SuratKeteranganWaliNikah.docx`
- `SuratKeteranganWaliHakim.docx` (termasuk bagian “Berita Acara Wali Hakim”)
- `SuratPernyataanStatus.docx`
- `MOdelN3.doc` (format `.doc` lama)

Catatan penting:

- Beberapa berkas terlihat sudah terisi contoh data. Untuk repo GitHub publik, sebaiknya gunakan versi anonim (tanpa PII seperti NIK/nama asli).
- `MOdelN3.doc` adalah format biner `.doc` lama, sehingga analisis otomatis seperti `.docx` tidak setara. TODO: konversi ke `.docx` (atau ekspor PDF) terlebih dulu.

## Ringkasan Dokumen & Peran Dalam Proses Administrasi

Urutan proses yang tersirat dari kumpulan referensi:

1. **N1 Pengantar Nikah** dari Desa/Kelurahan untuk masing-masing calon mempelai.
2. **N4 Persetujuan Calon Pengantin** (pernyataan setuju dari calon suami/istri).
3. **N5 Izin Orang Tua** (untuk calon yang membutuhkan izin orang tua/wali/pengampu).
4. **N2 Permohonan Kehendak Nikah** ke KUA (melampirkan N1/N4 dan lampiran lain).
5. Dokumen khusus kondisi:
   - **Surat Pernyataan Status** (mis. duda/janda, cerai hidup, dsb).
   - **Surat Keterangan Wali Nikah** / **Wali Hakim** (jika wali nasab tidak ada/dll).
   - **N6 Surat Keterangan Kematian** (jika dibutuhkan sebagai syarat/status).

## Inventaris Field (SSOT Domain Bahasa Indonesia)

Kamus berikut adalah SSOT istilah domain (Indonesia). Implementasi non-domain (Application/Repository/Infrastructure/Presentation) tetap memakai istilah teknis Inggris.

### A) Data Inti

- **Identitas Penduduk**
  - `NamaLengkap`
  - `NIK`
  - `JenisKelamin`
  - `TempatLahir`, `TanggalLahir`
  - `Kewarganegaraan`
  - `Agama`
  - `Pekerjaan`
  - `Alamat`
  - Opsional: `HP`, `Email`, `PendidikanTerakhir`
- **Status Perkawinan**
  - `StatusSebelumMenikah` (Jejaka/Perawan/Duda/Janda + detail cerai hidup/mati bila ada)
  - Opsional: `BeristriKe` (untuk kondisi tertentu)
- **Orang Tua / Wali**
  - `Ayah`, `Ibu` (Identitas Penduduk ringkas)
  - `Wali` (Nasab/Hakim) + `HubunganWali`/`Sebab`
- **Wilayah Administratif**
  - `DesaAtauKelurahan`
  - `Kecamatan`
  - `KabupatenAtauKota`
- **Metadata Surat**
  - `NomorSurat`
  - `TanggalSurat`
  - `JabatanPenandatangan` (contoh: Kepala Desa)
  - `NamaPenandatangan`

### B) Dokumen Spesifik

#### 1) Model N1: Pengantar Nikah (`ModelN1.docx`)

Tujuan: surat pengantar dari desa/kelurahan untuk calon mempelai.

Field yang muncul:

- Wilayah administratif (Desa/Kelurahan, Kecamatan, Kab/Kota)
- Metadata surat: Nomor surat, tanggal surat
- Data calon mempelai (Identitas Penduduk lengkap)
- Status pernikahan (jejaka/duda/perawan/janda; opsi cerai hidup)
- Data orang tua (ayah dan ibu): identitas ringkas
- Penandatangan: jabatan + nama (contoh: Kepala Desa)

#### 2) Model N2: Permohonan Kehendak Nikah (`ModelN2.docx`)

Tujuan: permohonan pencatatan/pernikahan kepada KUA.

Field yang muncul:

- Tempat & tanggal surat (desa/tanggal)
- Tujuan surat: Kepala KUA Kecamatan {Kecamatan}
- Data calon suami dan calon istri (nama minimal, bisa diperluas)
- Rencana akad:
  - `Hari` (termasuk penamaan hari pasaran, jika dipakai)
  - `Tanggal`
  - `Jam`
  - `TempatAkadNikah`
- Daftar persyaratan/lampiran (checklist):
  - Surat pengantar nikah (N1)
  - Persetujuan calon mempelai (N4)
  - Fotokopi KTP, akta kelahiran, KK, pas foto, dll
- Area penerimaan KUA: `DiterimaTanggal`, `YangMenerima`, `KepalaKUA`

#### 3) Model N4: Persetujuan Calon Pengantin (`ModelN4.docx`)

Tujuan: pernyataan persetujuan calon suami/istri.

Field yang muncul:

- Data calon suami (Identitas Penduduk + kontak)
- Data calon istri (Identitas Penduduk + kontak)
- Pernyataan setuju (teks baku)
- Tanggal & tempat, tanda tangan kedua pihak

#### 4) Model N5: Surat Izin Orang Tua (`ModelN5.docx`)

Tujuan: izin dari orang tua/wali/pengampu kepada anak untuk menikah.

Field yang muncul:

- Data ayah (Identitas Penduduk)
- Data ibu (Identitas Penduduk)
- Data anak (Identitas Penduduk)
- Data pasangan yang akan dinikahi (Identitas Penduduk ringkas)
- Pernyataan izin (teks baku)
- Tanggal & tempat, tanda tangan ayah dan ibu/wali

#### 5) Model N6: Surat Keterangan Kematian (`ModelN6.docx`)

Tujuan: keterangan kematian (jika diperlukan sebagai syarat/status).

Field yang muncul:

- Wilayah administratif (Desa/Kelurahan, Kecamatan, Kab/Kota)
- Metadata surat: Nomor surat, tanggal surat
- Data almarhum/almarhumah (Identitas Penduduk)
- `TanggalMeninggal`, `TempatMeninggal` (mis. rumah sakit + kabupaten)
- Relasi: “yang bersangkutan adalah (istri/suami) dari” + data pasangan
- Penandatangan: jabatan + nama

#### 6) Surat Keterangan Wali Nikah (`SuratKeteranganWaliNikah.docx`)

Tujuan: menerangkan status wali (nasab/hakim) dan data calon (terutama calon istri).

Field yang muncul:

- Data wali (Identitas Penduduk) + `StatusWali` + `HubunganWali/Sebab`
- Data calon istri (Identitas Penduduk lengkap)
- `PendidikanTerakhir`
- `StatusSebelumMenikah`
- Orang tua calon istri (ayah/ibu)
- Penandatangan: Kepala Desa + “Wali Nikah”

#### 7) Surat Keterangan Wali Hakim (`SuratKeteranganWaliHakim.docx`)

Dokumen ini berisi 2 bagian:

1. Surat keterangan permohonan wali hakim
2. Berita acara wali hakim (dengan jadwal dan saksi)

Field yang muncul:

- Wilayah administratif + kepala desa
- Data calon istri (Identitas Penduduk, status sebelum menikah)
- Data calon suami (Identitas Penduduk, status sebelum menikah)
- Alasan wali hakim: contoh “Wali Nasab tidak ada” (perlu dimodelkan sebagai sebab)
- Rencana akad (hari/tanggal/tempat)
- Berita acara:
  - Pernyataan tanggung jawab
  - Dua saksi (nama + identitas/RT)
  - Tanda tangan pihak terkait + mengetahui kepala desa

#### 8) Surat Pernyataan Status (`SuratPernyataanStatus.docx`)

Tujuan: pernyataan status perkawinan dari salah satu pihak, plus identitas pasangan yang akan dinikahi.

Field yang muncul:

- Data pihak yang menyatakan (Identitas Penduduk)
- Orang tua (ayah/ibu)
- `StatusSebelumMenikah` (duda/janda, cerai hidup, dsb)
- Data pasangan (Identitas Penduduk)
- Tanggal & tempat, materai, mengetahui kepala desa, tanda tangan

## Rencana TODO (Berdasarkan Referensi Word Terbaru)

### 1) Domain (Entity/Value Object)

- Tambahkan entity/value object domain (SSOT Indonesia):
  - `CalonMempelai`, `OrangTua`, `Wali`, `WilayahAdministratif`
  - `MetadataSurat` (Nomor, tanggal, penandatangan)
  - Dokumen:
    - `DokumenN1PengantarNikah`
    - `DokumenN2PermohonanKehendakNikah`
    - `DokumenN4PersetujuanCalonPengantin`
    - `DokumenN5IzinOrangTua`
    - `DokumenN6KeteranganKematian`
    - `DokumenKeteranganWaliNikah`
    - `DokumenKeteranganWaliHakim` + `BeritaAcaraWaliHakim`
    - `DokumenPernyataanStatus`
- Definisikan aturan validasi domain:
  - validasi `NIK` (format/length)
  - field wajib per jenis dokumen
  - konsistensi status sebelum menikah

### 2) Application (Use Case/Application Service)

- Use case per dokumen:
  - Create/Update data dokumen (input form)
  - Generate dokumen Word dari template runtime (berbasis placeholder)
  - Preview/Export output
- Use case checklist persyaratan (lampiran N2) dan status kelengkapan.

### 3) Repository (Data Access Only)

- Rancang skema SQLite terpisah untuk:
  - data calon mempelai
  - data orang tua/wali
  - metadata surat
  - dokumen per jenis (N1/N2/N4/N5/N6 + lainnya)
  - lampiran + status
- Tambahkan versioning skema agar aman untuk perubahan bertahap.

### 4) Template Word Runtime (Pertahankan Format Referensi)

Prinsip:

- Referensi di `referensi/format-administrasi/word/` adalah **acuan format**.
- Template runtime aplikasi harus berada di `Templates/`.
- Untuk menjaga format Word seperti modul contoh, template runtime dibuat dengan:
  - menyalin dokumen acuan,
  - mengganti bagian “nilai” menjadi placeholder `{{...}}`,
  - tidak mengubah layout (margin, tabel, heading) kecuali perlu.

#### Konvensi Placeholder

- Gaya placeholder: `{{NamaField}}` (konsisten dengan template yang sudah ada).
- Nama placeholder memakai istilah domain Indonesia, dipisah dengan `_` untuk konteks.

Contoh:

- `{{CalonSuami_NamaLengkap}}`
- `{{CalonSuami_NIK}}`
- `{{CalonIstri_TempatLahir}}`, `{{CalonIstri_TanggalLahir}}`
- `{{Ayah_NamaLengkap}}`, `{{Ibu_NamaLengkap}}`
- `{{Wilayah_DesaAtauKelurahan}}`, `{{Wilayah_Kecamatan}}`, `{{Wilayah_KabupatenAtauKota}}`
- `{{Surat_Nomor}}`, `{{Surat_Tanggal}}`
- `{{RencanaAkad_Hari}}`, `{{RencanaAkad_Tanggal}}`, `{{RencanaAkad_Jam}}`, `{{RencanaAkad_Tempat}}`

TODO lanjutan: buat daftar placeholder final per dokumen (N1/N2/N4/N5/N6 dan surat khusus) dan simpan di `docs/proses/` sebagai kontrak template.

### 5) UI WPF (Controller/ViewModel)

- Pecah input menjadi langkah/tab sesuai dokumen:
  - Identitas calon suami
  - Identitas calon istri
  - Orang tua/wali
  - Metadata wilayah + surat
  - Rencana akad + lampiran (untuk N2)
- ViewModel hanya mengorkestrasi input/output, semua rule di `Application`.

## Catatan Teknis: Berkas `.doc` (Model N3)

TODO:

- Konversi `MOdelN3.doc` -> `ModelN3.docx` (atau PDF) agar:
  - bisa diinventaris field-nya
  - bisa dijadikan template runtime yang konsisten

