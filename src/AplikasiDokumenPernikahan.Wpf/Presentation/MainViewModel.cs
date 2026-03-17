using PernikahanApp.Application.Services;
using PernikahanApp.Domain.Entities;
using System.Diagnostics;

namespace AplikasiDokumenPernikahan.Wpf.Presentation
{
    public sealed class MainViewModel : ViewModelBase
    {
        private readonly PernikahanApplicationService appService;
        private readonly string templatePath;

        private string namaSuami = "";
        private string namaIstri = "";
        private DateTime? tanggalNikah = DateTime.Today;
        private string alamat = "";
        private string tempatNikah = "";
        private string? statusMessage;

        public MainViewModel(PernikahanApplicationService appService, string templatePath)
        {
            this.appService = appService;
            this.templatePath = templatePath;

            SaveCommand = new RelayCommand(Save, CanSaveOrPrint);
            PrintCommand = new RelayCommand(Print, CanSaveOrPrint);
            PrintLastCommand = new RelayCommand(PrintLast);
        }

        public string NamaSuami
        {
            get => namaSuami;
            set
            {
                if (SetProperty(ref namaSuami, value))
                    RaiseCommandState();
            }
        }

        public string NamaIstri
        {
            get => namaIstri;
            set
            {
                if (SetProperty(ref namaIstri, value))
                    RaiseCommandState();
            }
        }

        public DateTime? TanggalNikah
        {
            get => tanggalNikah;
            set => SetProperty(ref tanggalNikah, value);
        }

        public string Alamat
        {
            get => alamat;
            set => SetProperty(ref alamat, value);
        }

        public string TempatNikah
        {
            get => tempatNikah;
            set => SetProperty(ref tempatNikah, value);
        }

        public string? StatusMessage
        {
            get => statusMessage;
            private set => SetProperty(ref statusMessage, value);
        }

        public RelayCommand SaveCommand { get; }
        public RelayCommand PrintCommand { get; }
        public RelayCommand PrintLastCommand { get; }

        private bool CanSaveOrPrint()
        {
            return !string.IsNullOrWhiteSpace(NamaSuami)
                && !string.IsNullOrWhiteSpace(NamaIstri);
        }

        private void Save()
        {
            try
            {
                appService.Save(new Pernikahan
                {
                    NamaSuami = NamaSuami,
                    NamaIstri = NamaIstri,
                    TanggalNikah = TanggalNikah ?? DateTime.Today,
                    Alamat = Alamat,
                });

                StatusMessage = "Data pernikahan berhasil disimpan.";
            }
            catch (Exception ex)
            {
                StatusMessage = ex.Message;
            }
        }

        private void Print()
        {
            try
            {
                var data = new Pernikahan
                {
                    NamaSuami = NamaSuami,
                    NamaIstri = NamaIstri,
                    TanggalNikah = TanggalNikah ?? DateTime.Today,
                    Alamat = Alamat,
                };

                string output = appService.GenerateSurat(
                    templatePath,
                    data,
                    tempatNikah: TempatNikah,
                    outputFileName: $"SuratPernikahan_{DateTime.Now:yyyyMMddHHmmss}.docx"
                );

                Preview(output);
                StatusMessage = "Dokumen berhasil dibuat.";
            }
            catch (Exception ex)
            {
                StatusMessage = ex.Message;
            }
        }

        private void PrintLast()
        {
            try
            {
                var last = appService.GetLast();
                if (last == null)
                {
                    StatusMessage = "Data tidak ditemukan.";
                    return;
                }

                string output = appService.GenerateSurat(
                    templatePath,
                    last,
                    tempatNikah: TempatNikah
                );

                Preview(output);
                StatusMessage = "Dokumen dari data terakhir berhasil dibuat.";
            }
            catch (Exception ex)
            {
                StatusMessage = ex.Message;
            }
        }

        private static void Preview(string filePath)
        {
            Process.Start(new ProcessStartInfo
            {
                FileName = filePath,
                UseShellExecute = true
            });
        }

        private void RaiseCommandState()
        {
            SaveCommand.RaiseCanExecuteChanged();
            PrintCommand.RaiseCanExecuteChanged();
        }
    }
}
