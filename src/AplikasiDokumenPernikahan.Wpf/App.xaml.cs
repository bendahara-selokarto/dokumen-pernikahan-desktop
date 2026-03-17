using AplikasiDokumenPernikahan.Wpf.Presentation;
using PernikahanApp.Application.Services;
using PernikahanApp.Infrastructure.Documents;
using PernikahanApp.Infrastructure.Persistence;
using System.IO;
using System.Windows;

namespace AplikasiDokumenPernikahan.Wpf
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            string baseDir = AppDomain.CurrentDomain.BaseDirectory;

            string dbPath = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "AplikasiDokumenPernikahan",
                "pernikahan.db"
            );

            string legacyDbPath = Path.Combine(baseDir, "pernikahan.db");

            var database = new SqliteDatabase(dbPath, legacyDbPath);
            var repository = new SqlitePernikahanRepository(database);

            string outputDir = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
                "AplikasiDokumenPernikahan",
                "Output"
            );

            var wordService = new OpenXmlWordTemplateService(outputDir);
            var appService = new PernikahanApplicationService(repository, wordService);

            string templatePath = Path.Combine(baseDir, "Templates", "TemplatePernikahan.docx");

            var viewModel = new MainViewModel(appService, templatePath);
            var window = new MainWindow(viewModel)
            {
                Title = "Aplikasi Dokumen Pernikahan",
                Width = 900,
                Height = 620,
                WindowStartupLocation = WindowStartupLocation.CenterScreen
            };

            MainWindow = window;
            window.Show();
        }
    }
}
