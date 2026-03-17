using PernikahanApp.Application.Abstractions;
using PernikahanApp.Application.Services;
using PernikahanApp.Domain.Entities;

namespace PernikahanApp.Application.Tests
{
    public sealed class PernikahanApplicationServiceTests
    {
        [Fact]
        public void Save_CallsRepositoryInsert()
        {
            var repo = new FakeRepo();
            var word = new CapturingWordService();
            var svc = new PernikahanApplicationService(repo, word);

            var data = new Pernikahan
            {
                NamaSuami = "A",
                NamaIstri = "B",
                TanggalNikah = new DateTime(2026, 3, 17),
                Alamat = "Alamat"
            };

            svc.Save(data);

            Assert.Single(repo.Inserted);
            Assert.Equal("A", repo.Inserted[0].NamaSuami);
        }

        [Fact]
        public void GenerateSurat_BuildsTemplateValuesAndDelegatesToWordService()
        {
            var repo = new FakeRepo();
            var word = new CapturingWordService();
            var svc = new PernikahanApplicationService(repo, word);

            var data = new Pernikahan
            {
                NamaSuami = "Budi",
                NamaIstri = "Ani",
                TanggalNikah = new DateTime(2026, 1, 29),
                Alamat = "Desa Makmur"
            };

            string result = svc.GenerateSurat(
                templatePath: "C:\\template.docx",
                data: data,
                tempatNikah: "Jakarta",
                outputFileName: "out.docx"
            );

            Assert.Equal("generated.docx", result);
            Assert.Equal("C:\\template.docx", word.TemplatePath);
            Assert.Equal("out.docx", word.OutputFileName);
            Assert.Equal("Budi", word.Values["{{NamaSuami}}"]);
            Assert.Equal("Ani", word.Values["{{NamaIstri}}"]);
            Assert.Equal("Desa Makmur", word.Values["{{Alamat}}"]);
            Assert.Equal("Jakarta", word.Values["{{TempatNikah}}"]);
            Assert.False(string.IsNullOrWhiteSpace(word.Values["{{TanggalNikah}}"]));
        }

        private sealed class FakeRepo : IPernikahanRepository
        {
            public List<Pernikahan> Inserted { get; } = new();
            public Pernikahan? Last { get; set; }

            public void Insert(Pernikahan data) => Inserted.Add(data);
            public Pernikahan? GetLast() => Last;
        }

        private sealed class CapturingWordService : IWordTemplateService
        {
            public string TemplatePath { get; private set; } = "";
            public IReadOnlyDictionary<string, string> Values { get; private set; } = new Dictionary<string, string>();
            public string? OutputFileName { get; private set; }

            public string GenerateFromTemplate(
                string templatePath,
                IReadOnlyDictionary<string, string> values,
                string? outputFileName = null)
            {
                TemplatePath = templatePath;
                Values = values;
                OutputFileName = outputFileName;
                return "generated.docx";
            }
        }
    }
}
