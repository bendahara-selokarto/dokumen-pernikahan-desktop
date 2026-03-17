# Aplikasi Dokumen Pernikahan

Aplikasi WinForms (.NET) untuk menyimpan data pernikahan (SQLite) dan menghasilkan dokumen Word (`.docx`) dari template.

## Prasyarat

- Windows
- .NET SDK 10 (`net10.0-windows`)

## Menjalankan

```powershell
dotnet build
dotnet run
```

## Catatan Data

- Database disimpan di `%LocalAppData%\AplikasiDokumenPernikahan\pernikahan.db`.
- Output dokumen disimpan di `Documents\AplikasiDokumenPernikahan\Output`.
