# Aplikasi Dokumen Pernikahan

Aplikasi desktop .NET untuk menyimpan data pernikahan (SQLite) dan menghasilkan dokumen Word (`.docx`) dari template.

## Prasyarat

- Windows
- .NET SDK 10 (`net10.0-windows`)

## Menjalankan (WPF)

```powershell
dotnet build
dotnet run --project .\src\AplikasiDokumenPernikahan.Wpf\AplikasiDokumenPernikahan.Wpf.csproj
```

## Testing

Unit test fokus di layer `Application` (tanpa WinForms/SQLite/OpenXML):

```powershell
dotnet test .\tests\PernikahanApp.Application.Tests\PernikahanApp.Application.Tests.csproj
```

## Referensi Domain

Simpan bahan referensi dunia nyata (format administrasi Word/Excel/PDF) di `referensi/`. Template runtime yang dipakai aplikasi tetap di `Templates/`.

## Catatan Data

- Database disimpan di `%LocalAppData%\AplikasiDokumenPernikahan\pernikahan.db`.
- Output dokumen disimpan di `Documents\AplikasiDokumenPernikahan\Output`.
