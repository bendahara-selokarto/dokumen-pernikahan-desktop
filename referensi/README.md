# Referensi Domain

Folder ini untuk menyimpan *referensi dunia nyata* terkait domain pernikahan dan format administrasi (contoh: format surat, format excel, pedoman, scan contoh, dan lain-lain).

Perbedaan penting:

- `Templates/`: file template yang dipakai aplikasi saat runtime (akan dicopy ke output aplikasi).
- `referensi/`: bahan referensi untuk analisis domain dan penyelarasan format, tidak wajib dipakai aplikasi saat runtime.

## Struktur

- `referensi/format-administrasi/word/`: format surat/berkas `.docx` yang menjadi acuan.
- `referensi/format-administrasi/excel/`: format administrasi `.xlsx` yang menjadi acuan.
- `referensi/format-administrasi/lainnya/`: PDF/gambar/berkas lain yang relevan.

## Aturan

- Hindari menyimpan data pribadi asli (PII). Pakai contoh yang sudah dianonimkan.
- Jika file besar, pertimbangkan Git LFS sebelum commit.
- Gunakan penamaan yang semantik: `YYYYMMDD_nama-format_sumber.ext` (contoh: `20260317_format-n1_desa-selokarto.docx`).

