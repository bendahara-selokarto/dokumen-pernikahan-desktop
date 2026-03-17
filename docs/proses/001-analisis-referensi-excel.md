# Proses: Analisis Referensi Excel (Format Administrasi)

## Tujuan

Menganalisis berkas referensi Excel pada `referensi/format-administrasi/excel/` sebagai dasar penyusunan rencana TODO pengembangan domain dan fitur aplikasi, agar selaras dengan kebutuhan administrasi dunia nyata.

## Referensi Yang Dianalisis

- `referensi/format-administrasi/excel/FormPendaftaranPernikahanUntukMempelaiLakiLaki.xlsx`
- `referensi/format-administrasi/excel/FormPendaftaranPernikahanUntukMempelaiPerempuan.xlsx`

Catatan:
- Keduanya memiliki sheet bernama `form`.
- Isi tampak berupa template administrasi yang sudah terisi contoh data (perlu dipastikan anonimisasi bila akan dibagikan).

## Ringkasan Struktur Dokumen (Dari Konten Teks)

Berikut bagian dokumen yang terlihat dari teks di dalam file (bukan urutan final dokumen):

- **Model N1 (Pengantar Nikah)**: identitas calon mempelai, status, domisili, dan identitas orang tua.
- **Model N4 (Persetujuan Calon Pengantin)**: pernyataan persetujuan calon suami/istri.
- **Model N2 (Permohonan Kehendak Nikah)**: (terlihat pada file mempelai perempuan) pengajuan kehendak nikah ke KUA, jadwal, lokasi akad, dan daftar lampiran/berkas.
- Metadata wilayah dan pejabat:
  - Desa/Kelurahan, Kecamatan, Kabupaten/Kota
  - Tanggal surat, nomor surat, nama pejabat penandatangan (contoh: kepala desa)

## Inventaris Data Domain (Konsep Yang Muncul)

Konsep domain yang muncul dari referensi ini (istilah Indonesia dipakai sebagai SSOT domain):

- **Calon Mempelai**: identitas (nama, NIK, jenis kelamin, TTL), kewarganegaraan, agama, pekerjaan, alamat, status pernikahan.
- **Orang Tua**: data ayah dan ibu (nama, NIK, TTL, kewarganegaraan, agama, pekerjaan, alamat).
- **Wilayah Administratif**: desa/kelurahan, kecamatan, kabupaten/kota.
- **Dokumen Administrasi Nikah**:
  - N1 Pengantar Nikah
  - N4 Persetujuan Calon Pengantin
  - N2 Permohonan Kehendak Nikah
- **Rencana Akad / Pencatatan**:
  - hari/tanggal/jam
  - tempat akad nikah
  - tujuan KUA kecamatan
- **Lampiran / Persyaratan**:
  - fotokopi KTP, akta kelahiran, KK, pas foto, dan daftar lain sesuai format

## Gap Dengan Implementasi Aplikasi Saat Ini

Aplikasi saat ini masih minimal (contoh: entity `Pernikahan` berisi nama suami/istri, tanggal nikah, alamat) sehingga belum mencakup:

- Struktur lengkap identitas calon mempelai (NIK, TTL, agama, pekerjaan, status, dsb.)
- Data orang tua dan relasi keluarga
- Data wilayah administratif dan metadata surat (nomor surat, tanggal surat, pejabat)
- Dokumen N1/N2/N4 secara terpisah dengan aturan field masing-masing
- Daftar lampiran dan status kelengkapan berkas

## Rencana TODO (Berdasarkan Referensi Excel)

### 1) Pemodelan Domain (SSOT)

- Definisikan entity/value object domain:
  - `CalonMempelai` (identitas lengkap)
  - `OrangTua` (ayah/ibu)
  - `WilayahAdministratif` (desa/kecamatan/kabupaten)
  - `RencanaAkadNikah` (jadwal + tempat)
  - `DokumenAdministrasiNikah` (tipe: N1/N2/N4) beserta field wajib per tipe
- Tetapkan kamus domain (glossary) dan mapping istilah:
  - contoh: “Tempat dan tanggal lahir” -> `TempatLahir` + `TanggalLahir`
- Tentukan aturan validasi domain:
  - NIK format/length
  - field wajib per dokumen
  - konsistensi jenis kelamin vs dokumen

### 2) Use Case / Application Service

- Tambah use case per dokumen:
  - Generate N1 dari data calon + orang tua + wilayah + metadata surat
  - Generate N4 dari data calon suami/istri
  - Generate N2 dari data rencana akad + tujuan KUA + daftar lampiran
- Tambah use case “cek kelengkapan berkas” berdasarkan daftar lampiran.

### 3) Repository & Persistensi

- Rancang skema SQLite yang memisahkan:
  - tabel calon mempelai
  - tabel orang tua
  - tabel dokumen (N1/N2/N4) dan metadata surat
  - tabel lampiran (jenis lampiran, status, catatan)
- Tambahkan migrasi/upgrade path (minimal: create table if not exists + versioning).

### 4) UI WPF (Controller/ViewModel)

- Pecah layar input mengikuti dokumen:
  - Tab/step untuk data calon mempelai
  - Tab/step untuk data orang tua
  - Tab/step untuk rencana akad + tujuan KUA
  - Tab/step untuk lampiran/persyaratan
- Pastikan ViewModel hanya orkestrasi dan memanggil Application Service (tanpa query DB langsung).

### 5) Template Dokumen (Word)

- Standarkan placeholder untuk N1/N2/N4:
  - tentukan daftar placeholder resmi per dokumen
  - dokumentasikan template di `Templates/`
- Pastikan template referensi yang masih Excel digunakan hanya sebagai acuan layout/field, bukan runtime template.

### 6) Data Hygiene (Referensi Dunia Nyata)

- Buat versi “kosong” atau “anonim” dari referensi Excel untuk menghindari PII.
- Tentukan aturan penyimpanan referensi di repo (mis. penamaan file, sumber, tanggal).

## Output Yang Diharapkan Dari Tahap Ini

- Dokumen daftar field final untuk N1/N2/N4 (berbasis referensi Excel).
- Checklist validasi field wajib.
- Rencana implementasi bertahap (domain -> use case -> repository -> UI -> template).

