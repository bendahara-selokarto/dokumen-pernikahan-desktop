using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
using System.Diagnostics;

namespace AplikasiDokumenPernikahan.Services
{
    public class WordTemplateService
    {
        public static string GenerateSurat(
            string namaSuami,
            string namaIstri,
            string tanggalNikah,
            string tempatNikah
        )
        {
            string templatePath = Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory,
                "Templates",
                "TemplatePernikahan.docx"
            );

            var values = new Dictionary<string, string>
            {
                { "{{NamaSuami}}", namaSuami },
                { "{{NamaIstri}}", namaIstri },
                { "{{TanggalNikah}}", tanggalNikah },
                { "{{TempatNikah}}", tempatNikah },
            };

            var outputFileName = $"SuratPernikahan_{DateTime.Now:yyyyMMddHHmmss}.docx";
            return new WordTemplateService().GenerateFromTemplate(templatePath, values, outputFileName);
        }

        public static void Preview(string filePath)
        {
            Process.Start(new ProcessStartInfo
            {
                FileName = filePath,
                UseShellExecute = true
            });
        }

        internal string GenerateFromTemplate(
            string templatePath,
            IReadOnlyDictionary<string, string> values,
            string? outputFileName = null)
        {
            if (!File.Exists(templatePath))
                throw new FileNotFoundException("Template Word tidak ditemukan", templatePath);

            string outputDir = GetOutputDirectory();
            string fileName = string.IsNullOrWhiteSpace(outputFileName)
                ? $"{Path.GetFileNameWithoutExtension(templatePath)}_{DateTime.Now:yyyyMMddHHmmss}.docx"
                : outputFileName;

            string outputPath = Path.Combine(outputDir, fileName);
            File.Copy(templatePath, outputPath, true);

            using var doc = WordprocessingDocument.Open(outputPath, true);
            ReplaceInDocument(doc, values);

            return outputPath;
        }

        private static string GetOutputDirectory()
        {
            string outputDir = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
                "AplikasiDokumenPernikahan",
                "Output"
            );

            Directory.CreateDirectory(outputDir);
            return outputDir;
        }

        private static void ReplaceInDocument(
            WordprocessingDocument doc,
            IReadOnlyDictionary<string, string> values)
        {
            var main = doc.MainDocumentPart ?? throw new InvalidDataException("Dokumen Word tidak valid (MainDocumentPart kosong).");
            var document = main.Document ?? throw new InvalidDataException("Dokumen Word tidak valid (Document kosong).");

            ReplaceInElement(document.Body, values);

            foreach (var header in main.HeaderParts)
                ReplaceInElement(header.RootElement, values);

            foreach (var footer in main.FooterParts)
                ReplaceInElement(footer.RootElement, values);

            document.Save();
        }

        private static void ReplaceInElement(OpenXmlElement? element, IReadOnlyDictionary<string, string> values)
        {
            if (element == null)
                return;

            foreach (var text in element.Descendants<Text>())
            {
                var current = text.Text;
                if (string.IsNullOrEmpty(current))
                    continue;

                foreach (var kvp in values)
                {
                    current = current.Replace(kvp.Key, kvp.Value ?? "");
                }

                text.Text = current;
            }
        }
    }
}
